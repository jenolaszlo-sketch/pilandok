using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using FluentAssertions;
using Pilandok.Planning;

namespace Pilandok.Planning.Tests;

/// <summary>
/// PILANDOK-TEST-QUALITY-REMEDIATION-01 (Planning) batch 3: branch witnesses
/// for <see cref="FileSystemArtifactRepository"/> (guard parameter names,
/// rooted/whitespace path rejection, path-segment encoding, v1 and unknown
/// hash contracts, reference mismatch, malformed/null JSON, latest-scan
/// integrity and cancellation) and <see cref="PlanningArtifactCatalog"/>
/// (guard parameter names, supersede on republish, provenance inputs,
/// ordering of list operations, transitive invalidation, revalidation).
/// Real file system under a temp root; no mocks except a null-store stub for
/// the missing-payload branch.
/// </summary>
public sealed class TqR2PlanningWitnessTests3 : IDisposable
{
    private readonly string _root = Path.Combine(
        Path.GetTempPath(), "tqr-planning-tests", Guid.NewGuid().ToString("N"));

    private static readonly JsonSerializerOptions WebIndented = CreateOptions();

    private static JsonSerializerOptions CreateOptions()
    {
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web) { WriteIndented = true };
        options.Converters.Add(new JsonStringEnumConverter());
        return options;
    }

    private sealed record TestPayload(string ParentTaskId, IReadOnlyList<string> Paths);

    // Mirror of the repository's private ArtifactHashContent shape: same
    // property names and order, serialized with the same options, so the v1
    // (non-canonical) content hash can be reproduced exactly.
    private sealed record V1HashContent<TPayload>(
        string Kind, int SchemaVersion, ArtifactStatus Status,
        IReadOnlyList<string> InputArtifactIds, TPayload Payload);

    private static string V1Hash<TPayload>(
        string kind, int schemaVersion, ArtifactStatus status,
        IReadOnlyList<string> inputArtifactIds, TPayload payload) =>
        Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(
            new V1HashContent<TPayload>(kind, schemaVersion, status, inputArtifactIds, payload),
            WebIndented))).ToLowerInvariant();

    private static string Encoded(string value) =>
        "encoded-" + Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value))).ToLowerInvariant();

    private FileSystemArtifactRepository NewRepo() => new(_root);

    private static ArtifactWriteRequest<TestPayload> Write(
        string workflowId = "wf-1", string kind = "decomposition", string stage = "T-1",
        ArtifactStatus status = ArtifactStatus.Validated, TestPayload? payload = null,
        int schemaVersion = 1) =>
        new(workflowId, kind, schemaVersion, stage, status,
            payload ?? new TestPayload("T-1", ["A.cs"]));

    // ------------------------------------------------------ repository guards

    [Theory]
    [InlineData(null)]
    [InlineData("  ")]
    public void TQR_PL60_Repository_ctor_rejects_null_or_blank_root(string? root)
    {
        ((Action)(() => _ = new FileSystemArtifactRepository(root!)))
            .Should().Throw<ArgumentException>().Which.ParamName.Should().Be("rootPath");
    }

    [Fact]
    public async Task TQR_PL61_WriteAsync_guards_carry_exact_parameter_names()
    {
        var repo = NewRepo();
        var ct = TestContext.Current.CancellationToken;
        var request = Write();

        (await ((Func<Task>)(() => repo.WriteAsync<TestPayload>(null!, ct)))
            .Should().ThrowAsync<ArgumentNullException>()).Which.ParamName.Should().Be("request");
        (await ((Func<Task>)(() => repo.WriteAsync(
                Write() with { Payload = null! }, ct)))
            .Should().ThrowAsync<ArgumentNullException>()).Which.ParamName.Should().Be("request.Payload");
        (await ((Func<Task>)(() => repo.WriteAsync(Write(workflowId: " "), ct)))
            .Should().ThrowAsync<ArgumentException>()).Which.ParamName.Should().Be("request.WorkflowId");
        (await ((Func<Task>)(() => repo.WriteAsync(Write(kind: ""), ct)))
            .Should().ThrowAsync<ArgumentException>()).Which.ParamName.Should().Be("request.Kind");
        (await ((Func<Task>)(() => repo.WriteAsync(Write(stage: "\t"), ct)))
            .Should().ThrowAsync<ArgumentException>()).Which.ParamName.Should().Be("request.StageKey");
        (await ((Func<Task>)(() => repo.WriteAsync(Write(schemaVersion: 0), ct)))
            .Should().ThrowAsync<ArgumentOutOfRangeException>()).Which.ParamName.Should().Be("SchemaVersion");
    }

    [Fact]
    public async Task TQR_PL62_ReadAsync_guards_and_missing_file()
    {
        var repo = NewRepo();
        var ct = TestContext.Current.CancellationToken;
        (await ((Func<Task>)(() => repo.ReadAsync<TestPayload>(null!, ct)))
            .Should().ThrowAsync<ArgumentNullException>()).Which.ParamName.Should().Be("reference");

        var missing = new ArtifactReference("x", "k", 1, "runs/wf/k/s/none.json", "h");
        (await repo.ReadAsync<TestPayload>(missing, ct)).Should().BeNull();
    }

    [Fact]
    public async Task TQR_PL63_Rooted_and_blank_relative_paths_are_rejected_exactly()
    {
        var repo = NewRepo();
        var ct = TestContext.Current.CancellationToken;
        var rooted = new ArtifactReference("x", "k", 1, Path.Combine(_root, "abs.json"), "h");
        (await ((Func<Task>)(() => repo.ReadAsync<TestPayload>(rooted, ct)))
            .Should().ThrowAsync<ArtifactIntegrityException>())
            .WithMessage("Artifact paths must be relative to the repository root.");

        var blank = new ArtifactReference("x", "k", 1, " ", "h");
        (await ((Func<Task>)(() => repo.ReadAsync<TestPayload>(blank, ct)))
            .Should().ThrowAsync<ArgumentException>()).Which.ParamName.Should().Be("relativePath");
    }

    [Fact]
    public async Task TQR_PL64_Unsafe_segments_are_sha256_encoded()
    {
        var repo = NewRepo();
        var ct = TestContext.Current.CancellationToken;
        var written = await repo.WriteAsync(
            Write(workflowId: "wf/1", kind: "a b", stage: ".."), ct);

        var expectedRelative = $"runs/{Encoded("wf/1")}/{Encoded("a b")}/{Encoded("..")}/{written.Reference.ContentHash}.json";
        written.Reference.RelativePath.Should().Be(expectedRelative);
        File.Exists(Path.Combine(_root, expectedRelative.Replace('/', Path.DirectorySeparatorChar)))
            .Should().BeTrue();
        (await repo.ReadAsync<TestPayload>(written.Reference, ct)).Should().NotBeNull();
    }

    // ------------------------------------------------------ read integrity

    [Fact]
    public async Task TQR_PL65_ReadAsync_rejects_reference_mismatch_exactly()
    {
        var repo = NewRepo();
        var ct = TestContext.Current.CancellationToken;
        var written = await repo.WriteAsync(Write(), ct);
        var wrongId = written.Reference with { ArtifactId = "other" };

        (await ((Func<Task>)(() => repo.ReadAsync<TestPayload>(wrongId, ct)))
            .Should().ThrowAsync<ArtifactIntegrityException>())
            .WithMessage($"Artifact reference '{wrongId.ArtifactId}' does not match its stored envelope.");
    }

    [Fact]
    public async Task TQR_PL66_Malformed_and_null_json_are_classified_exactly()
    {
        var repo = NewRepo();
        var ct = TestContext.Current.CancellationToken;
        var reference = new ArtifactReference("bad-json", "k", 1, "runs/wf/k/s/bad.json", "h");
        var path = Path.Combine(_root, "runs", "wf", "k", "s", "bad.json");
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        await File.WriteAllTextAsync(path, "{ not json", ct);
        (await ((Func<Task>)(() => repo.ReadAsync<TestPayload>(reference, ct)))
            .Should().ThrowAsync<ArtifactIntegrityException>())
            .WithMessage("Artifact 'bad-json' contains invalid JSON.");

        await File.WriteAllTextAsync(path, "null", ct);
        (await ((Func<Task>)(() => repo.ReadAsync<TestPayload>(reference, ct)))
            .Should().ThrowAsync<ArtifactIntegrityException>())
            .WithMessage("Artifact 'bad-json' deserialized to null.");
    }

    [Fact]
    public async Task TQR_PL67_Unknown_hash_contract_is_rejected_exactly()
    {
        var repo = NewRepo();
        var ct = TestContext.Current.CancellationToken;
        var written = await repo.WriteAsync(Write(), ct);
        var path = Path.Combine(_root, written.Reference.RelativePath.Replace('/', Path.DirectorySeparatorChar));
        var node = JsonNode.Parse(await File.ReadAllTextAsync(path, ct))!;
        node["reference"]!["hashVersion"] = "v9";
        await File.WriteAllTextAsync(path, node.ToJsonString(), ct);
        var reference = written.Reference with { HashVersion = "v9" };

        (await ((Func<Task>)(() => repo.ReadAsync<TestPayload>(reference, ct)))
            .Should().ThrowAsync<ArtifactIntegrityException>())
            .WithMessage("Artifact '" + reference.ArtifactId + "' uses unknown hash contract 'v9'.");
    }

    [Fact]
    public async Task TQR_PL68_Legacy_v1_hash_contract_is_still_accepted()
    {
        var repo = NewRepo();
        var ct = TestContext.Current.CancellationToken;
        var payload = new TestPayload("T-V1", ["B.cs"]);
        const string kind = "legacy", stage = "T-9";
        var hash = V1Hash(kind, 1, ArtifactStatus.Validated, [], payload);
        var relativePath = $"runs/wf-v1/{kind}/{stage}/{hash}.json";
        var reference = new ArtifactReference($"{kind}:{hash}", kind, 1, relativePath, hash)
        {
            HashVersion = "v1",
        };
        var envelope = new ArtifactEnvelope<TestPayload>(
            reference, "wf-v1", stage, DateTimeOffset.UtcNow, ArtifactStatus.Validated, [], payload);
        var path = Path.Combine(_root, relativePath.Replace('/', Path.DirectorySeparatorChar));
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        await File.WriteAllTextAsync(path, JsonSerializer.Serialize(envelope, WebIndented), ct);

        var loaded = await repo.ReadAsync<TestPayload>(reference, ct);

        loaded.Should().NotBeNull();
        loaded!.Payload.Should().BeEquivalentTo(payload);
        loaded.Reference.HashVersion.Should().Be("v1");
    }

    // ------------------------------------------------------ ReadLatestAsync

    [Theory]
    [InlineData("workflowId", " ", "k", "s")]
    [InlineData("kind", "w", "", "s")]
    [InlineData("stageKey", "w", "k", "  ")]
    public async Task TQR_PL69_ReadLatest_guards_carry_exact_parameter_names(
        string which, string w, string k, string s)
    {
        var repo = NewRepo();
        var act = () => repo.ReadLatestAsync<TestPayload>(
            w, k, s, TestContext.Current.CancellationToken);
        (await act.Should().ThrowAsync<ArgumentException>()).Which.ParamName.Should().Be(which);
    }

    [Fact]
    public async Task TQR_PL70_ReadLatest_rejects_envelopes_stored_in_the_wrong_location()
    {
        var repo = NewRepo();
        var ct = TestContext.Current.CancellationToken;
        var written = await repo.WriteAsync(Write(workflowId: "wf-a"), ct);
        var source = Path.Combine(_root, written.Reference.RelativePath.Replace('/', Path.DirectorySeparatorChar));
        var wrongDir = Path.Combine(_root, "runs", "wf-b", "decomposition", "T-1");
        Directory.CreateDirectory(wrongDir);
        File.Copy(source, Path.Combine(wrongDir, Path.GetFileName(source)));

        (await ((Func<Task>)(() => repo.ReadLatestAsync<TestPayload>("wf-b", "decomposition", "T-1", ct)))
            .Should().ThrowAsync<ArtifactIntegrityException>())
            .WithMessage("*stored outside its declared workflow, kind, or stage path*");
    }

    [Fact]
    public async Task TQR_PL71_ReadLatest_rejects_a_tampered_hash_and_honours_cancellation()
    {
        var repo = NewRepo();
        var ct = TestContext.Current.CancellationToken;
        var written = await repo.WriteAsync(Write(), ct);
        var path = Path.Combine(_root, written.Reference.RelativePath.Replace('/', Path.DirectorySeparatorChar));
        var node = JsonNode.Parse(await File.ReadAllTextAsync(path, ct))!;
        node["payload"]!["parentTaskId"] = "T-Evil";
        await File.WriteAllTextAsync(path, node.ToJsonString(), ct);

        (await ((Func<Task>)(() => repo.ReadLatestAsync<TestPayload>("wf-1", "decomposition", "T-1", ct)))
            .Should().ThrowAsync<ArtifactIntegrityException>())
            .WithMessage("*failed its content hash check*");

        using var cancelled = CancellationTokenSource.CreateLinkedTokenSource(ct);
        await cancelled.CancelAsync();
        await repo.WriteAsync(Write(stage: "T-2", payload: new TestPayload("T-2", [])), ct);
        _ = await ((Func<Task>)(() => repo.ReadLatestAsync<TestPayload>(
                "wf-1", "decomposition", "T-2", cancelled.Token)))
            .Should().ThrowAsync<OperationCanceledException>();
    }

    // ------------------------------------------------------ catalog

    private static PlanningArtifactKey Key(string kind, string name) => new(kind, name);
    private static PlanningArtifactVersion Ver(string kind, string name, int revision) =>
        new(Key(kind, name), revision);

    private static PublishPlanningArtifactRequest<string> Publish(
        string workflowId = "wf-1", string kind = "contracts", string name = "spec",
        string producedBy = "test", string payload = "v",
        PlanningArtifactVersion[]? inputs = null, int schemaVersion = 1,
        PlanningArtifactState state = PlanningArtifactState.Candidate) =>
        new(workflowId, Key(kind, name), schemaVersion, producedBy, payload, inputs, state);

    [Fact]
    public void TQR_PL80_Catalog_ctor_rejects_null_store()
    {
        ((Action)(() => _ = new PlanningArtifactCatalog(null!)))
            .Should().Throw<ArgumentNullException>().Which.ParamName.Should().Be("contentStore");
    }

    [Fact]
    public async Task TQR_PL81_Publish_guards_carry_exact_parameter_names()
    {
        var catalog = new PlanningArtifactCatalog(NewRepo());
        var ct = TestContext.Current.CancellationToken;
        (await ((Func<Task>)(() => catalog.PublishAsync<string>(null!, ct)))
            .Should().ThrowAsync<ArgumentNullException>()).Which.ParamName.Should().Be("request");
        (await ((Func<Task>)(() => catalog.PublishAsync(Publish() with { Payload = null! }, ct)))
            .Should().ThrowAsync<ArgumentNullException>()).Which.ParamName.Should().Be("request.Payload");
        (await ((Func<Task>)(() => catalog.PublishAsync(Publish(workflowId: " "), ct)))
            .Should().ThrowAsync<ArgumentException>()).Which.ParamName.Should().Be("request.WorkflowId");
        (await ((Func<Task>)(() => catalog.PublishAsync(
                Publish() with { Key = Key(" ", "n") }, ct)))
            .Should().ThrowAsync<ArgumentException>()).Which.ParamName.Should().Be("request.Key.Kind");
        (await ((Func<Task>)(() => catalog.PublishAsync(
                Publish() with { Key = Key("k", "") }, ct)))
            .Should().ThrowAsync<ArgumentException>()).Which.ParamName.Should().Be("request.Key.Name");
        (await ((Func<Task>)(() => catalog.PublishAsync(Publish(producedBy: "\t"), ct)))
            .Should().ThrowAsync<ArgumentException>()).Which.ParamName.Should().Be("request.ProducedBy");
        (await ((Func<Task>)(() => catalog.PublishAsync(Publish(schemaVersion: 0), ct)))
            .Should().ThrowAsync<ArgumentOutOfRangeException>()).Which.ParamName.Should().Be("request");
    }

    [Fact]
    public async Task TQR_PL82_Republish_supersedes_only_the_live_revision_and_increments()
    {
        var catalog = new PlanningArtifactCatalog(NewRepo());
        var ct = TestContext.Current.CancellationToken;
        var first = await catalog.PublishAsync(Publish(payload: "one"), ct);
        var second = await catalog.PublishAsync(Publish(payload: "two"), ct);
        var third = await catalog.PublishAsync(Publish(payload: "three"), ct);

        first.Revision.Should().Be(1);
        second.Revision.Should().Be(2);
        third.Revision.Should().Be(3);
        (await catalog.GetAsync("wf-1", first.Version, ct))!.State
            .Should().Be(PlanningArtifactState.Superseded);
        (await catalog.GetAsync("wf-1", second.Version, ct))!.State
            .Should().Be(PlanningArtifactState.Superseded);
        (await catalog.GetAsync("wf-1", third.Version, ct))!.State
            .Should().Be(PlanningArtifactState.Candidate);
        (await catalog.GetCurrentAsync("wf-1", Key("contracts", "spec"), ct))!.Version
            .Should().Be(third.Version);
    }

    [Fact]
    public async Task TQR_PL83_Publish_records_declared_inputs_and_rejects_unknown_ones()
    {
        var catalog = new PlanningArtifactCatalog(NewRepo());
        var ct = TestContext.Current.CancellationToken;
        var upstream = await catalog.PublishAsync(Publish(kind: "contracts", name: "spec"), ct);
        var downstream = await catalog.PublishAsync(
            Publish(kind: "code", name: "impl", inputs: [upstream.Version]), ct);

        downstream.Inputs.Should().Equal([upstream.Version]);
        downstream.Content.Kind.Should().Be("code");

        var ghost = Ver("contracts", "ghost", 7);
        var act = () => catalog.PublishAsync(Publish(inputs: [ghost]), ct);
        var exception = (await act.Should().ThrowAsync<PlanningArtifactNotFoundException>()).Which;
        exception.Message.Should().Be(
            $"Planning artifact '{ghost.Value}' does not exist in workflow 'wf-1'.");
        exception.WorkflowId.Should().Be("wf-1");
        exception.Version.Should().Be(ghost);
    }

    [Fact]
    public async Task TQR_PL84_Query_guards_and_unknown_results()
    {
        var catalog = new PlanningArtifactCatalog(NewRepo());
        var ct = TestContext.Current.CancellationToken;
        (await ((Func<Task>)(() => catalog.GetAsync(" ", Ver("k", "n", 1), ct)))
            .Should().ThrowAsync<ArgumentException>()).Which.ParamName.Should().Be("workflowId");
        (await ((Func<Task>)(() => catalog.GetAsync("wf-1", null!, ct)))
            .Should().ThrowAsync<ArgumentNullException>()).Which.ParamName.Should().Be("version");
        (await ((Func<Task>)(() => catalog.GetCurrentAsync("wf-1", null!, ct)))
            .Should().ThrowAsync<ArgumentNullException>()).Which.ParamName.Should().Be("key");
        (await ((Func<Task>)(() => catalog.ListRevisionsAsync("wf-1", null!, ct)))
            .Should().ThrowAsync<ArgumentNullException>()).Which.ParamName.Should().Be("key");
        (await ((Func<Task>)(() => catalog.ListRevisionsAsync(" ", Key("k", "n"), ct)))
            .Should().ThrowAsync<ArgumentException>()).Which.ParamName.Should().Be("workflowId");
        (await ((Func<Task>)(() => catalog.ListCurrentAsync(" ", ct)))
            .Should().ThrowAsync<ArgumentException>()).Which.ParamName.Should().Be("workflowId");

        (await catalog.GetAsync("wf-1", Ver("k", "n", 1), ct)).Should().BeNull();
        (await catalog.GetCurrentAsync("wf-1", Key("k", "n"), ct)).Should().BeNull();
        (await catalog.ListRevisionsAsync("wf-1", Key("k", "n"), ct)).Should().BeEmpty();
        (await catalog.ListCurrentAsync("wf-1", ct)).Should().BeEmpty();
    }

    [Fact]
    public async Task TQR_PL85_List_operations_order_deterministically()
    {
        var catalog = new PlanningArtifactCatalog(NewRepo());
        var ct = TestContext.Current.CancellationToken;
        await catalog.PublishAsync(Publish(kind: "code", name: "b", payload: "1"), ct);
        await catalog.PublishAsync(Publish(kind: "code", name: "b", payload: "2"), ct);
        await catalog.PublishAsync(Publish(kind: "contracts", name: "a", payload: "1"), ct);

        var revisions = await catalog.ListRevisionsAsync("wf-1", Key("code", "b"), ct);
        revisions.Select(r => r.Revision).Should().Equal([1, 2]);

        var current = await catalog.ListCurrentAsync("wf-1", ct);
        current.Select(r => r.Version.Value).Should().Equal(["code/b@2", "contracts/a@1"],
            "current list is ordered by kind, then name");
    }

    [Fact]
    public async Task TQR_PL86_ReadPayload_guards_and_missing_content()
    {
        var catalog = new PlanningArtifactCatalog(NewRepo());
        var ct = TestContext.Current.CancellationToken;
        (await ((Func<Task>)(() => catalog.ReadPayloadAsync<string>(null!, ct)))
            .Should().ThrowAsync<ArgumentNullException>()).Which.ParamName.Should().Be("record");

        var missing = new PlanningArtifactCatalog(new NullStore());
        var record = new PlanningArtifactRecord(
            Ver("k", "n", 1),
            new ArtifactReference("k:h", "k", 1, "runs/w/k/s/h.json", "h"),
            "wf-1", "test", [], PlanningArtifactState.Candidate, DateTimeOffset.UtcNow);
        (await ((Func<Task>)(() => missing.ReadPayloadAsync<string>(record, ct)))
            .Should().ThrowAsync<ArtifactIntegrityException>())
            .WithMessage("Planning artifact 'k/n@1' could not be read from the content store.");
    }

    [Fact]
    public async Task TQR_PL87_Invalidate_marks_transitive_descendants_stale_but_not_the_root()
    {
        var catalog = new PlanningArtifactCatalog(NewRepo());
        var ct = TestContext.Current.CancellationToken;
        // The changed revision stays valid; invalidating a@2 seeds staleness
        // with the *other* revisions of the same identity (a@1), and every
        // downstream revision that pinned those is marked transitively.
        var a1 = await catalog.PublishAsync(Publish(kind: "contracts", name: "a", payload: "1"), ct);
        var a2 = await catalog.PublishAsync(Publish(kind: "contracts", name: "a", payload: "2"), ct);
        var b = await catalog.PublishAsync(Publish(kind: "code", name: "b", inputs: [a1.Version]), ct);
        var c = await catalog.PublishAsync(Publish(kind: "report", name: "c", inputs: [b.Version]), ct);
        var unrelated = await catalog.PublishAsync(Publish(kind: "code", name: "u"), ct);

        var impact = await catalog.InvalidateAsync("wf-1", a2.Version, ct);

        impact.Root.Should().Be(a2.Version);
        impact.Affected.Select(r => r.Version).Should().Equal([a1.Version, b.Version, c.Version]);
        (await catalog.GetAsync("wf-1", a2.Version, ct))!.State.Should().Be(PlanningArtifactState.Candidate,
            "the invalidated root itself stays valid");
        (await catalog.GetAsync("wf-1", a1.Version, ct))!.State.Should().Be(PlanningArtifactState.Superseded,
            "already-superseded revisions are not re-marked stale");
        (await catalog.GetAsync("wf-1", b.Version, ct))!.State.Should().Be(PlanningArtifactState.Stale);
        (await catalog.GetAsync("wf-1", c.Version, ct))!.State.Should().Be(PlanningArtifactState.Stale);
        (await catalog.GetAsync("wf-1", unrelated.Version, ct))!.State
            .Should().Be(PlanningArtifactState.Candidate);
    }

    [Fact]
    public async Task TQR_PL88_Invalidate_and_Revalidate_guards_and_unknown_revisions()
    {
        var catalog = new PlanningArtifactCatalog(NewRepo());
        var ct = TestContext.Current.CancellationToken;
        (await ((Func<Task>)(() => catalog.InvalidateAsync(" ", Ver("k", "n", 1), ct)))
            .Should().ThrowAsync<ArgumentException>()).Which.ParamName.Should().Be("workflowId");
        (await ((Func<Task>)(() => catalog.InvalidateAsync("wf-1", null!, ct)))
            .Should().ThrowAsync<ArgumentNullException>()).Which.ParamName.Should().Be("changed");
        (await ((Func<Task>)(() => catalog.RevalidateAsync("wf-1", null!, ct)))
            .Should().ThrowAsync<ArgumentNullException>()).Which.ParamName.Should().Be("version");

        var ghost = Ver("k", "n", 9);
        (await ((Func<Task>)(() => catalog.InvalidateAsync("wf-1", ghost, ct)))
            .Should().ThrowAsync<PlanningArtifactNotFoundException>())
            .Which.Message.Should().Be(
                $"Planning artifact '{ghost.Value}' does not exist in workflow 'wf-1'.");
        _ = await ((Func<Task>)(() => catalog.RevalidateAsync("wf-1", ghost, ct)))
            .Should().ThrowAsync<PlanningArtifactNotFoundException>();
    }

    [Fact]
    public async Task TQR_PL89_Revalidate_restores_stale_and_passes_through_live()
    {
        var catalog = new PlanningArtifactCatalog(NewRepo());
        var ct = TestContext.Current.CancellationToken;
        var a1 = await catalog.PublishAsync(Publish(kind: "contracts", name: "a", payload: "1"), ct);
        var a2 = await catalog.PublishAsync(Publish(kind: "contracts", name: "a", payload: "2"), ct);
        var b = await catalog.PublishAsync(Publish(kind: "code", name: "b", inputs: [a1.Version]), ct);
        await catalog.InvalidateAsync("wf-1", a2.Version, ct);
        (await catalog.GetAsync("wf-1", b.Version, ct))!.State.Should().Be(PlanningArtifactState.Stale);

        var restored = await catalog.RevalidateAsync("wf-1", b.Version, ct);
        restored.State.Should().Be(PlanningArtifactState.Valid);
        (await catalog.GetAsync("wf-1", b.Version, ct))!.State.Should().Be(PlanningArtifactState.Valid,
            "the revalidation is persisted");

        var live = await catalog.RevalidateAsync("wf-1", a2.Version, ct);
        live.State.Should().Be(PlanningArtifactState.Candidate, "a live revision is returned unchanged");
    }

    public void Dispose()
    {
        if (Directory.Exists(_root))
            Directory.Delete(_root, recursive: true);
    }

    private sealed class NullStore : IArtifactRepository
    {
        public Task<ArtifactEnvelope<TPayload>> WriteAsync<TPayload>(
            ArtifactWriteRequest<TPayload> request, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public Task<ArtifactEnvelope<TPayload>?> ReadAsync<TPayload>(
            ArtifactReference reference, CancellationToken cancellationToken = default) =>
            Task.FromResult<ArtifactEnvelope<TPayload>?>(null);

        public Task<ArtifactEnvelope<TPayload>?> ReadLatestAsync<TPayload>(
            string workflowId, string kind, string stageKey, CancellationToken cancellationToken = default) =>
            Task.FromResult<ArtifactEnvelope<TPayload>?>(null);
    }
}
