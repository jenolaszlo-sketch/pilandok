#pragma warning disable xUnit1030
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using FluentAssertions;
using Pilandok.Planning;

namespace Pilandok.Planning.Tests;

/// <summary>
/// PILANDOK-TEST-QUALITY-REMEDIATION-01 (Planning) batch 7: witnesses for the
/// branches opened after batch 3 - the durable catalog index itself (first
/// publish, append ordering, generation accounting, session provenance, the
/// no-op invalidation write, remaining query guards, payload round-trip) and
/// the <see cref="FileSystemArtifactRepository"/> write/read surface (no
/// leftover temporaries, idempotent content-addressed rewrite, latest-scan
/// scope and declared-field mismatches, max-created-at selection, ordinal
/// input-id ordering inside the content hash, dot-segment encoding, trailing
/// separator roots, and the stored file format). Real file system under a
/// unique temp root per test; the internal index is observed through the
/// public repository API as <see cref="JsonElement"/>.
/// </summary>
public sealed class TqR2PlanningCatalogWitnessTests2 : IDisposable
{
    private const string Workflow = "wf-b7";
    private static readonly JsonSerializerOptions WebIndented = CreateOptions();

    private sealed record TqrPayload(string ParentTaskId, IReadOnlyList<string> Paths);

    // Mirror of the repository's private hash-content shape, serialized with
    // the same options, so canonical content hashes can be reproduced.
    private sealed record HashContent<TPayload>(
        string Kind, int SchemaVersion, ArtifactStatus Status,
        IReadOnlyList<string> InputArtifactIds, TPayload Payload);

    private readonly string _root = Path.Combine(
        Path.GetTempPath(), "tqr-planning-b7", Guid.NewGuid().ToString("N"));

    private static JsonSerializerOptions CreateOptions()
    {
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web) { WriteIndented = true };
        options.Converters.Add(new JsonStringEnumConverter());
        return options;
    }

    private static string Encoded(string value) =>
        "encoded-" + Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value))).ToLowerInvariant();

    private static PlanningArtifactKey Key(string kind, string name) => new(kind, name);

    private static PlanningArtifactVersion Ver(string kind, string name, int revision) =>
        new(Key(kind, name), revision);

    private static PublishPlanningArtifactRequest<string> Publish(
        string kind = "contracts", string name = "spec", string payload = "one",
        string producedBy = "test", int schemaVersion = 1,
        PlanningArtifactState state = PlanningArtifactState.Candidate,
        IReadOnlyList<PlanningArtifactVersion>? inputs = null) =>
        new(Workflow, Key(kind, name), schemaVersion, producedBy, payload, inputs, state);

    private static ArtifactWriteRequest<TqrPayload> Write(
        string workflowId = Workflow, string kind = "decomposition", string stage = "T-1",
        ArtifactStatus status = ArtifactStatus.Validated, TqrPayload? payload = null,
        int schemaVersion = 1) =>
        new(workflowId, kind, schemaVersion, stage, status,
            payload ?? new TqrPayload("T-1", ["A.cs"]));

    private FileSystemArtifactRepository NewRepo()
    {
        _repoRoot = Path.Combine(_root, Guid.NewGuid().ToString("N"));
        return new FileSystemArtifactRepository(_repoRoot);
    }

    private string _repoRoot = "";

    private string FilePathFor(ArtifactReference reference) =>
        Path.Combine(_repoRoot, reference.RelativePath.Replace('/', Path.DirectorySeparatorChar));

    /// <summary>Reads the durable catalog index through the public store API.</summary>
    private async Task<ArtifactEnvelope<JsonElement>> ReadIndexAsync(
        FileSystemArtifactRepository repo, CancellationToken ct) =>
        (await repo.ReadLatestAsync<JsonElement>(
            Workflow, PlanningArtifactCatalog.IndexKind, PlanningArtifactCatalog.IndexStageKey, ct))!;

    // ------------------------------------------------------ durable index

    [Fact]
    public async Task TQR_PL90_First_publish_assigns_revision_1_generation_1_and_stamps_the_session()
    {
        var ct = TestContext.Current.CancellationToken;
        var repo = NewRepo();
        var catalog = new PlanningArtifactCatalog(repo);

        var record = await catalog.PublishAsync(
            Publish() with { SessionId = "session-b7" }, ct);

        record.Revision.Should().Be(1);
        record.State.Should().Be(PlanningArtifactState.Candidate);
        record.SessionId.Should().Be("session-b7");
        record.ProducedBy.Should().Be("test");
        record.CreatedAt.Should().BeCloseTo(DateTimeOffset.UtcNow, TimeSpan.FromSeconds(30));

        // The content envelope carries the session too.
        var content = await repo.ReadAsync<JsonElement>(record.Content, ct);
        content!.SessionId.Should().Be("session-b7");

        // The index starts at generation 1 and holds exactly the new record.
        var index = await ReadIndexAsync(repo, ct);
        index.SessionId.Should().Be("session-b7");
        index.Payload.GetProperty("generation").GetInt64().Should().Be(1);
        var records = index.Payload.GetProperty("records").EnumerateArray().ToArray();
        records.Should().ContainSingle();
        records[0].GetProperty("version").GetProperty("revision").GetInt32().Should().Be(1);

        // An unknown revision of a known workflow still resolves to null.
        (await catalog.GetAsync(Workflow, Ver("contracts", "spec", 9), ct)).Should().BeNull();
    }

    [Fact]
    public async Task TQR_PL91_Republish_appends_to_the_index_and_increments_generation_per_write()
    {
        var ct = TestContext.Current.CancellationToken;
        var repo = NewRepo();
        var catalog = new PlanningArtifactCatalog(repo);

        await catalog.PublishAsync(Publish(payload: "1") with { SessionId = "s1" }, ct);
        await catalog.PublishAsync(Publish(payload: "2") with { SessionId = "s2" }, ct);
        await catalog.PublishAsync(Publish(kind: "code", name: "impl", payload: "impl-1"), ct);

        var index = await ReadIndexAsync(repo, ct);
        index.Payload.GetProperty("generation").GetInt64().Should().Be(3);
        var records = index.Payload.GetProperty("records").EnumerateArray().ToArray();
        records.Should().HaveCount(3);
        records[0].GetProperty("version").GetProperty("revision").GetInt32().Should().Be(1);
        records[1].GetProperty("version").GetProperty("revision").GetInt32().Should().Be(2);
        records[2].GetProperty("version").GetProperty("key").GetProperty("kind")
            .GetString().Should().Be("code");
    }

    [Fact]
    public async Task TQR_PL92_Publish_preserves_declared_state_and_producer_identity()
    {
        var ct = TestContext.Current.CancellationToken;
        var catalog = new PlanningArtifactCatalog(NewRepo());

        var record = await catalog.PublishAsync(
            Publish(state: PlanningArtifactState.Valid, producedBy: "stage-runner"), ct);

        record.State.Should().Be(PlanningArtifactState.Valid);
        record.ProducedBy.Should().Be("stage-runner");
        (await catalog.GetAsync(Workflow, record.Version, ct))!.State
            .Should().Be(PlanningArtifactState.Valid);
    }

    [Fact]
    public async Task TQR_PL93_ListCurrent_orders_same_kind_by_name_and_picks_the_max_revision()
    {
        var ct = TestContext.Current.CancellationToken;
        var catalog = new PlanningArtifactCatalog(NewRepo());

        await catalog.PublishAsync(Publish(kind: "code", name: "zeta", payload: "1"), ct);
        await catalog.PublishAsync(Publish(kind: "code", name: "alpha", payload: "1"), ct);
        await catalog.PublishAsync(Publish(kind: "code", name: "alpha", payload: "2"), ct);

        var current = await catalog.ListCurrentAsync(Workflow, ct);
        current.Select(r => r.Version.Value).Should().Equal(
            ["code/alpha@2", "code/zeta@1"], "then-by name is ordinal ascending");
    }

    [Fact]
    public async Task TQR_PL94_Invalidate_with_no_affected_record_writes_no_index()
    {
        var ct = TestContext.Current.CancellationToken;
        var repo = NewRepo();
        var catalog = new PlanningArtifactCatalog(repo);
        var solo = await catalog.PublishAsync(
            Publish(kind: "code", name: "solo", payload: "only"), ct);

        var before = await ReadIndexAsync(repo, ct);
        before.Payload.GetProperty("generation").GetInt64().Should().Be(1);

        var impact = await catalog.InvalidateAsync(Workflow, solo.Version, ct);

        impact.Root.Should().Be(solo.Version);
        impact.Affected.Should().BeEmpty(
            "the only revision stays valid and nothing depends on it");
        (await catalog.GetAsync(Workflow, solo.Version, ct))!.State
            .Should().Be(PlanningArtifactState.Candidate);

        var after = await ReadIndexAsync(repo, ct);
        after.Payload.GetProperty("generation").GetInt64().Should().Be(1,
            "no state changed, so the index was not rewritten");
    }

    [Fact]
    public async Task TQR_PL95_Invalidate_on_unknown_workflow_reports_the_exact_missing_version()
    {
        var ct = TestContext.Current.CancellationToken;
        var catalog = new PlanningArtifactCatalog(NewRepo());
        var ghost = Ver("contracts", "ghost", 3);

        var exception = (await ((Func<Task>)(() => catalog.InvalidateAsync("no-such-workflow", ghost, ct)))
            .Should().ThrowAsync<PlanningArtifactNotFoundException>()).Which;
        exception.Message.Should().Be(
            $"Planning artifact '{ghost.Value}' does not exist in workflow 'no-such-workflow'.");
        exception.WorkflowId.Should().Be("no-such-workflow");
        exception.Version.Should().Be(ghost);
    }

    [Fact]
    public async Task TQR_PL96_Remaining_guards_carry_exact_parameter_names()
    {
        var ct = TestContext.Current.CancellationToken;
        var catalog = new PlanningArtifactCatalog(NewRepo());
        var version = Ver("k", "n", 1);

        (await ((Func<Task>)(() => catalog.GetCurrentAsync(" ", Key("k", "n"), ct)))
            .Should().ThrowAsync<ArgumentException>()).Which.ParamName.Should().Be("workflowId");
        (await ((Func<Task>)(() => catalog.RevalidateAsync(" ", version, ct)))
            .Should().ThrowAsync<ArgumentException>()).Which.ParamName.Should().Be("workflowId");
    }

    [Fact]
    public async Task TQR_PL97_ReadPayload_round_trips_the_stored_payload()
    {
        var ct = TestContext.Current.CancellationToken;
        var catalog = new PlanningArtifactCatalog(NewRepo());
        var record = await catalog.PublishAsync(Publish(payload: "hello world"), ct);

        (await catalog.ReadPayloadAsync<string>(record, ct)).Should().Be("hello world");
        record.Content.Kind.Should().Be("contracts");
        record.Content.SchemaVersion.Should().Be(1);
        record.Content.RelativePath.Should().StartWith("runs/wf-b7/contracts/spec/");
    }

    // ------------------------------------------------------ repository io

    [Fact]
    public async Task TQR_PL100_Write_leaves_no_temporary_files_behind()
    {
        var ct = TestContext.Current.CancellationToken;
        var root = Path.Combine(_root, Guid.NewGuid().ToString("N"));
        var repo = new FileSystemArtifactRepository(root);

        await repo.WriteAsync(Write(), ct);

        Directory.EnumerateFiles(root, "*", SearchOption.AllDirectories)
            .Should().NotContain(f => f.EndsWith(".tmp", StringComparison.Ordinal),
                "the finally block removes the staged temporary file");
    }

    [Fact]
    public async Task TQR_PL101_Identical_rewrite_is_idempotent_and_single_file()
    {
        var ct = TestContext.Current.CancellationToken;
        var repo = NewRepo();

        var first = await repo.WriteAsync(Write(), ct);
        var second = await repo.WriteAsync(Write(), ct);

        second.Reference.Should().Be(first.Reference,
            "the same content address is read back unchanged");
        second.CreatedAt.Should().Be(first.CreatedAt);
        second.Payload.Should().BeEquivalentTo(first.Payload);
        Directory.GetFiles(
            Path.GetDirectoryName(FilePathFor(first.Reference))!, "*.json")
            .Should().ContainSingle();
    }

    [Fact]
    public async Task TQR_PL102_ReadLatest_ignores_non_json_and_subdirectory_files()
    {
        var ct = TestContext.Current.CancellationToken;
        var repo = NewRepo();
        var stored = await repo.WriteAsync(Write(), ct);
        var dir = Path.GetDirectoryName(FilePathFor(stored.Reference))!;

        File.WriteAllText(Path.Combine(dir, "notes.txt"), "not json at all");
        var nested = Path.Combine(dir, "nested");
        Directory.CreateDirectory(nested);
        File.WriteAllText(Path.Combine(nested, "newer.json"),
            JsonSerializer.Serialize(
                stored with { CreatedAt = stored.CreatedAt.AddHours(1) }, WebIndented));

        var latest = await repo.ReadLatestAsync<TqrPayload>(Workflow, "decomposition", "T-1", ct);

        latest!.Reference.Should().Be(stored.Reference,
            "only top-directory *.json files are scanned");
        latest.CreatedAt.Should().Be(stored.CreatedAt);
    }

    [Theory]
    [InlineData("workflow")]
    [InlineData("kind")]
    [InlineData("stage")]
    [InlineData("path")]
    public async Task TQR_PL103_ReadLatest_rejects_each_declared_field_mismatch(string mutate)
    {
        var ct = TestContext.Current.CancellationToken;
        var repo = NewRepo();
        var stored = await repo.WriteAsync(Write(), ct);
        var dir = Path.GetDirectoryName(FilePathFor(stored.Reference))!;

        ArtifactEnvelope<TqrPayload> bad = mutate switch
        {
            "workflow" => stored with { WorkflowId = "other-workflow" },
            "kind" => stored with { Reference = stored.Reference with { Kind = "other-kind" } },
            "stage" => stored with { StageKey = "other-stage" },
            _ => stored with { Reference = stored.Reference with { RelativePath = "runs/elsewhere.json" } },
        };
        File.WriteAllText(Path.Combine(dir, "aaaa.json"), JsonSerializer.Serialize(bad, WebIndented));

        var act = async () => _ = await repo.ReadLatestAsync<TqrPayload>(
            Workflow, "decomposition", "T-1", ct);

        (await act.Should().ThrowAsync<ArtifactIntegrityException>()).WithMessage(
            $"Artifact '{bad.Reference.ArtifactId}' is stored outside its declared workflow, kind, or stage path.");
    }

    [Fact]
    public async Task TQR_PL104_ReadLatest_selects_the_max_created_at()
    {
        var ct = TestContext.Current.CancellationToken;
        var root = Path.Combine(_root, Guid.NewGuid().ToString("N"));
        var repo = new FileSystemArtifactRepository(root);
        var payload = new TqrPayload("T-1", ["A.cs"]);
        var earlier = StoredEnvelope(root, payload, "runs/wf-b7/decomposition/T-1/aaa.json",
            DateTimeOffset.UtcNow.AddHours(-2));
        var later = StoredEnvelope(root, payload, "runs/wf-b7/decomposition/T-1/zzz.json",
            DateTimeOffset.UtcNow);

        var latest = await repo.ReadLatestAsync<TqrPayload>(Workflow, "decomposition", "T-1", ct);

        latest!.Reference.RelativePath.Should().Be(later.Reference.RelativePath);
        latest.CreatedAt.Should().Be(later.CreatedAt);
        latest.Reference.Should().NotBe(earlier.Reference);
    }

    [Fact]
    public async Task TQR_PL105_Input_artifact_ids_are_sorted_ordinal_inside_the_content_hash()
    {
        var ct = TestContext.Current.CancellationToken;
        var repo = NewRepo();
        var payload = new TqrPayload("T-1", ["A.cs"]);
        var zeta = new ArtifactReference("z:hz", "k", 1, "runs/w/k/s/hz.json", "hz");
        var alpha = new ArtifactReference("a:ha", "k", 1, "runs/w/k/s/ha.json", "ha");

        var direct = await repo.WriteAsync(Write() with { Inputs = [zeta, alpha] }, ct);

        var expected = CanonicalJsonContentHash.Compute(JsonSerializer.SerializeToElement(
            new HashContent<TqrPayload>(
                "decomposition", 1, ArtifactStatus.Validated, ["a:ha", "z:hz"], payload),
            WebIndented));
        direct.Reference.ContentHash.Should().Be(expected);

        // The reversed declaration order addresses the same content artifact.
        var reversed = await repo.WriteAsync(Write() with { Inputs = [alpha, zeta] }, ct);
        reversed.Reference.ArtifactId.Should().Be(direct.Reference.ArtifactId);
        Directory.GetFiles(
            Path.GetDirectoryName(FilePathFor(direct.Reference))!, "*.json")
            .Should().ContainSingle();
    }

    [Fact]
    public async Task TQR_PL106_Dot_and_dotdot_stage_keys_are_hash_encoded()
    {
        var ct = TestContext.Current.CancellationToken;
        var repo = NewRepo();

        var dot = await repo.WriteAsync(Write(stage: "."), ct);
        var dotdot = await repo.WriteAsync(Write(stage: ".."), ct);

        dot.Reference.RelativePath.Should().Contain(Encoded("."));
        dotdot.Reference.RelativePath.Should().Contain(Encoded(".."));
        File.Exists(FilePathFor(dot.Reference)).Should().BeTrue();
        File.Exists(FilePathFor(dotdot.Reference)).Should().BeTrue();
        (await repo.ReadAsync<TqrPayload>(dot.Reference, ct)).Should().NotBeNull();
    }

    [Fact]
    public async Task TQR_PL107_Trailing_separator_root_is_accepted()
    {
        var ct = TestContext.Current.CancellationToken;
        var root = Path.Combine(_root, Guid.NewGuid().ToString("N")) + Path.DirectorySeparatorChar;
        var repo = new FileSystemArtifactRepository(root);

        var stored = await repo.WriteAsync(Write(), ct);
        var read = await repo.ReadAsync<TqrPayload>(stored.Reference, ct);

        read!.Reference.Should().Be(stored.Reference);
        read.CreatedAt.Should().Be(stored.CreatedAt);
        stored.Reference.RelativePath.Should().NotContain(Encoded(Workflow));
    }

    [Fact]
    public async Task TQR_PL108_Stored_files_are_indented_camelcase_with_string_enums()
    {
        var ct = TestContext.Current.CancellationToken;
        var repo = NewRepo();

        var stored = await repo.WriteAsync(Write(), ct);

        var text = File.ReadAllText(FilePathFor(stored.Reference));
        text.Should().Contain("\n", "the serializer writes indented JSON");
        text.Should().Contain("\"Validated\"", "enums are serialized as strings");
        text.Should().Contain("\"contentHash\"", "property names use camelCase");
    }

    [Fact]
    public async Task TQR_PL109_Escaping_paths_are_rejected_exactly()
    {
        var ct = TestContext.Current.CancellationToken;
        var repo = NewRepo();
        var escape = new ArtifactReference("x", "k", 1, "../evil.json", "h");

        (await ((Func<Task>)(() => repo.ReadAsync<TqrPayload>(escape, ct)))
            .Should().ThrowAsync<ArtifactIntegrityException>())
            .WithMessage("Artifact path escapes the repository root.");
    }

    public void Dispose()
    {
        try
        {
            if (Directory.Exists(_root))
                Directory.Delete(_root, recursive: true);
        }
        catch (Exception)
        {
            // Best-effort cleanup under a unique temp root.
        }
    }

    private static ArtifactEnvelope<TqrPayload> StoredEnvelope(
        string root, TqrPayload payload, string relativePath, DateTimeOffset createdAt)
    {
        var hash = CanonicalJsonContentHash.Compute(JsonSerializer.SerializeToElement(
            new HashContent<TqrPayload>(
                "decomposition", 1, ArtifactStatus.Validated, [], payload),
            WebIndented));
        var reference = new ArtifactReference(
            $"decomposition:{hash}", "decomposition", 1, relativePath, hash)
        {
            HashVersion = CanonicalJsonContentHash.Version,
        };
        var envelope = new ArtifactEnvelope<TqrPayload>(
            reference, Workflow, "T-1", createdAt, ArtifactStatus.Validated, [], payload);
        var filePath = Path.Combine(root, relativePath.Replace('/', Path.DirectorySeparatorChar));
        Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);
        File.WriteAllText(filePath, JsonSerializer.Serialize(envelope, WebIndented));
        return envelope;
    }
}