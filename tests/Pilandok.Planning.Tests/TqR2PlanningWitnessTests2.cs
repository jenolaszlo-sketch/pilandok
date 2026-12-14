using System.Text.Json;
using FluentAssertions;
using Penghou.Fuwen;
using Penghou.Fuwen.Compiler;
using Pilandok.Planning;

namespace Pilandok.Planning.Tests;

/// <summary>
/// PILANDOK-TEST-QUALITY-REMEDIATION-01 (Planning) batch 2: exact-message and
/// branch witnesses for <see cref="WorkflowPatchApplier"/> (guards, distinct-
/// list and overlap rules, binding rules, self/unknown dependencies, result
/// ordering), <see cref="PatchPreservationValidator"/> (prompt add/remove/
/// change drift, affected-only prompt references, literal return drift, null
/// guards), <see cref="PlanningStageValidator"/> (full admission matrix and
/// topological order) and <see cref="PlanningStageCatalogue"/> (duplicate ids,
/// per-field definition validation, version fingerprint).
/// </summary>
public sealed class TqR2PlanningWitnessTests2
{
    // ----------------------------------------------------- patch applier harness

    private static PlanningDesign CreateDesign()
    {
        var steps = new[]
        {
            Step("implement_a", "Implement todos", []),
            Step("implement_b", "Implement billing", ["implement_a"], ["contracts/billing@1"]),
            Step("integrate", "Integrate", ["implement_a", "implement_b"]),
            Step("test", "Verify", ["integrate"]),
        };
        var bindings = new[]
        {
            Bind("implement_a", "implement"),
            Bind("implement_b", "implement"),
            Bind("integrate", "integrate"),
            Bind("test", "verify"),
        };
        return new PlanningDesign(
            new PlanningGraph
            {
                WorkflowName = "implementation",
                InputType = "string",
                OutputType = "string",
                Steps = steps,
            },
            new PlanningBindings { WorkflowName = "implementation", Nodes = bindings });
    }

    private static PlanningStep Step(string id, string title, string[] dependsOn, string[]? artifacts = null) =>
        new() { Id = id, Title = title, DependsOn = dependsOn, RequiredArtifacts = artifacts ?? [], AcceptanceCriteria = [] };

    private static PlanningNodeBinding Bind(string stepId, string role, string version = "1") => new()
    {
        StepId = stepId,
        Binding = new PlanningBinding
        {
            Role = role,
            Capability = "code.modify",
            ModelProfile = "implementation",
            ContextArtifacts = [],
            Descriptor = new DescriptorReference(
                DescriptorKind.Activity, "guyabano.execute", version,
                new ContentDigest("sha256", "test/v1", new string('a', 64))),
        },
    };

    private static WorkflowPatch ValidPatch(PlanningDesign current) => new()
    {
        BaseDesignFingerprint = PlanningDesignIdentity.Compute(current),
        DerivedFromArtifacts = ["contracts/billing@1"],
        Rationale = "Patch under test.",
        AddSteps = [], ReplaceSteps = [], RemoveStepIds = [],
        AddBindings = [], ReplaceBindings = [], DependencyEdits = [],
    };

    // ------------------------------------------------------ applier guard contracts

    [Fact]
    public void TQR_PL20_Applier_guards_carry_exact_parameter_names()
    {
        var current = CreateDesign();
        var patch = ValidPatch(current);
        ((Action)(() => WorkflowPatchApplier.Apply(null!, patch)))
            .Should().Throw<ArgumentNullException>().Which.ParamName.Should().Be("current");
        ((Action)(() => WorkflowPatchApplier.Apply(current, null!)))
            .Should().Throw<ArgumentNullException>().Which.ParamName.Should().Be("patch");
        var blank = patch with { Rationale = "   " };
        ((Action)(() => WorkflowPatchApplier.Apply(current, blank)))
            .Should().Throw<ArgumentException>().Which.ParamName.Should().Be("patch.Rationale");
        var noArtifacts = patch with { DerivedFromArtifacts = [] };
        ((Action)(() => WorkflowPatchApplier.Apply(current, noArtifacts)))
            .Should().Throw<InvalidOperationException>()
            .WithMessage("Workflow patch must name the artifact revisions it derives from.");
    }

    [Fact]
    public void TQR_PL21_Stale_base_message_is_exact()
    {
        var current = CreateDesign();
        var patch = ValidPatch(current) with { BaseDesignFingerprint = "stale" };
        ((Action)(() => WorkflowPatchApplier.Apply(current, patch)))
            .Should().Throw<InvalidOperationException>()
            .WithMessage("Workflow patch was authored against a different execution design and is stale.");
    }

    // ------------------------------------------------------ distinct/overlap rules

    [Theory]
    [InlineData("AddSteps", "added steps")]
    [InlineData("ReplaceSteps", "replaced steps")]
    [InlineData("RemoveStepIds", "removed steps")]
    [InlineData("AddBindings", "added bindings")]
    [InlineData("ReplaceBindings", "replaced bindings")]
    [InlineData("DependencyEdits", "dependency edits")]
    public void TQR_PL22_Duplicate_ids_in_each_list_are_reported_sorted_ordinal(string section, string label)
    {
        var current = CreateDesign();
        var patch = ValidPatch(current);
        patch = section switch
        {
            "AddSteps" => patch with { AddSteps = [Step("z", "t", []), Step("z", "t", []), Step("a", "t", []), Step("a", "t", [])] },
            "ReplaceSteps" => patch with { ReplaceSteps = [Step("implement_a", "t", []), Step("implement_a", "t", [])] },
            "RemoveStepIds" => patch with { RemoveStepIds = ["test", "test"] },
            "AddBindings" => patch with
            {
                AddSteps = [Step("n", "t", [])],
                AddBindings = [Bind("n", "r"), Bind("n", "r")],
            },
            "ReplaceBindings" => patch with { ReplaceBindings = [Bind("implement_a", "r"), Bind("implement_a", "r")] },
            _ => patch with
            {
                DependencyEdits =
                [
                    new StepDependencyEdit { StepId = "test", DependsOn = [] },
                    new StepDependencyEdit { StepId = "test", DependsOn = [] },
                ],
            },
        };

        var act = () => WorkflowPatchApplier.Apply(current, patch);
        var expected = section switch
        {
            "AddSteps" => "Workflow patch contains duplicate added steps: a, z.",
            "ReplaceSteps" => "Workflow patch contains duplicate replaced steps: implement_a.",
            "RemoveStepIds" => "Workflow patch contains duplicate removed steps: test.",
            "AddBindings" => "Workflow patch contains duplicate added bindings: n.",
            "ReplaceBindings" => "Workflow patch contains duplicate replaced bindings: implement_a.",
            _ => "Workflow patch contains duplicate dependency edits: test.",
        };
        act.Should().Throw<InvalidOperationException>().WithMessage(expected);
        label.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public void TQR_PL23_Add_and_replace_overlap_is_reported_sorted_ordinal()
    {
        var current = CreateDesign();
        var patch = ValidPatch(current) with
        {
            AddSteps = [Step("z", "t", []), Step("a", "t", [])],
            ReplaceSteps = [Step("a", "t", []), Step("implement_b", "t", [])],
        };
        // Overlap = {a}; ReplaceSteps referencing implement_b is fine at this stage.
        ((Action)(() => WorkflowPatchApplier.Apply(current, patch)))
            .Should().Throw<InvalidOperationException>()
            .WithMessage("Workflow patch both adds and replaces steps: a.");
    }

    [Fact]
    public void TQR_PL24_Replace_and_remove_overlap_is_exact()
    {
        var current = CreateDesign();
        var patch = ValidPatch(current) with
        {
            ReplaceSteps = [Step("test", "t", [])],
            RemoveStepIds = ["test"],
        };
        ((Action)(() => WorkflowPatchApplier.Apply(current, patch)))
            .Should().Throw<InvalidOperationException>()
            .WithMessage("Workflow patch both replaces and removes steps: test.");
    }

    [Fact]
    public void TQR_PL25_Dependency_edit_of_removed_step_is_exact()
    {
        var current = CreateDesign();
        var patch = ValidPatch(current) with
        {
            RemoveStepIds = ["test"],
            DependencyEdits = [new StepDependencyEdit { StepId = "test", DependsOn = [] }],
        };
        ((Action)(() => WorkflowPatchApplier.Apply(current, patch)))
            .Should().Throw<InvalidOperationException>()
            .WithMessage("Workflow patch edits dependencies of removed steps: test.");
    }

    // ------------------------------------------------------ binding rules

    [Fact]
    public void TQR_PL26_Add_binding_without_add_step_is_exact()
    {
        var current = CreateDesign();
        var patch = ValidPatch(current) with { AddBindings = [Bind("integrate", "r")] };
        ((Action)(() => WorkflowPatchApplier.Apply(current, patch)))
            .Should().Throw<InvalidOperationException>()
            .WithMessage("Workflow patch adds a binding for 'integrate' without adding that step.");
    }

    [Fact]
    public void TQR_PL27_Replace_binding_of_unknown_or_removed_step_is_exact()
    {
        var current = CreateDesign();
        var unknown = ValidPatch(current) with { ReplaceBindings = [Bind("ghost", "r")] };
        ((Action)(() => WorkflowPatchApplier.Apply(current, unknown)))
            .Should().Throw<InvalidOperationException>()
            .WithMessage("Workflow patch replaces the binding of unknown or removed step 'ghost'.");

        var removed = ValidPatch(current) with
        {
            RemoveStepIds = ["test"],
            ReplaceBindings = [Bind("test", "r")],
        };
        ((Action)(() => WorkflowPatchApplier.Apply(current, removed)))
            .Should().Throw<InvalidOperationException>()
            .WithMessage("Workflow patch replaces the binding of unknown or removed step 'test'.");
    }

    [Fact]
    public void TQR_PL28_Added_step_without_binding_is_exact()
    {
        var current = CreateDesign();
        var patch = ValidPatch(current) with { AddSteps = [Step("n", "t", [])] };
        ((Action)(() => WorkflowPatchApplier.Apply(current, patch)))
            .Should().Throw<InvalidOperationException>()
            .WithMessage("Execution step 'n' has no binding.");
    }

    [Fact]
    public void TQR_PL29_Self_dependency_is_exact()
    {
        var current = CreateDesign();
        var patch = ValidPatch(current) with
        {
            DependencyEdits = [new StepDependencyEdit { StepId = "test", DependsOn = ["test"] }],
        };
        ((Action)(() => WorkflowPatchApplier.Apply(current, patch)))
            .Should().Throw<InvalidOperationException>()
            .WithMessage("Execution step 'test' cannot depend on itself.");
    }

    [Fact]
    public void TQR_PL30_Dependency_edit_introducing_unknown_dependency_is_exact()
    {
        var current = CreateDesign();
        var patch = ValidPatch(current) with
        {
            DependencyEdits = [new StepDependencyEdit { StepId = "test", DependsOn = ["ghost"] }],
        };
        ((Action)(() => WorkflowPatchApplier.Apply(current, patch)))
            .Should().Throw<InvalidOperationException>()
            .WithMessage("Execution step 'test' depends on unknown step 'ghost'.");
    }

    [Fact]
    public void TQR_PL31_Result_preserves_survivor_order_and_appends_added_steps_and_bindings()
    {
        var current = CreateDesign();
        var patch = ValidPatch(current) with
        {
            AddSteps = [Step("zeta", "t", ["test"]), Step("alpha", "t", ["test"])],
            AddBindings = [Bind("zeta", "r"), Bind("alpha", "r")],
        };

        var result = WorkflowPatchApplier.Apply(current, patch);

        result.Graph.Steps.Select(s => s.Id)
            .Should().Equal("implement_a", "implement_b", "integrate", "test", "zeta", "alpha");
        result.Bindings.Nodes.Select(n => n.StepId)
            .Should().Equal("implement_a", "implement_b", "integrate", "test", "zeta", "alpha");
    }

    // ------------------------------------------------------ preservation validator

    private static ContentDigest D(char c) => new("sha256", "test/v1", new string(c, 64));
    private static DescriptorReference Act(string version = "1") =>
        new(DescriptorKind.Activity, "guyabano.execute", version, D('a'));
    private static string P(string name) => StructuralNodeIdentity.Create("demo", name);

    private static ActivityNode Node(string name, string dependsOn, string version = "1")
    {
        var str = new PrimitiveType(FuwenPrimitiveKind.String);
        var arguments = dependsOn.Length == 0
            ? new List<ArgumentBinding>()
            : new List<ArgumentBinding> { new("answer", new NodeOutputBinding(P(dependsOn), [])) };
        return new ActivityNode(name, P(name), Act(version), arguments, str);
    }

    private static WorkflowPlan Plan() =>
        new WorkflowPlanBuilder("demo", "1", new PrimitiveType(FuwenPrimitiveKind.String),
                new PrimitiveType(FuwenPrimitiveKind.String), "routing/1")
            .AddNode(Node("implement_a", string.Empty))
            .AddNode(Node("implement_b", "implement_a"))
            .AddNode(new ReturnNode("return_result", P("return_result"),
                new NodeOutputBinding(P("implement_b"), [])))
            .SetExecutionOrder(new WorkflowExecutionOrder([
                new WorkflowExecutionRegion("demo", [
                    new WorkflowExecutionPhase([P("implement_a")]),
                    new WorkflowExecutionPhase([P("implement_b")]),
                    new WorkflowExecutionPhase([P("return_result")]),
                ]),
            ]))
            .Build();

    private static PromptDefinition Prompt(string name, string text = "hello") => new(
        name,
        [],
        [new PromptMessage(PromptMessageRole.User, text)],
        Act());

    private static InferenceNode Inference(string name, string promptName)
    {
        var str = new PrimitiveType(FuwenPrimitiveKind.String);
        return new InferenceNode(
            name, P(name), Act(), Act(),
            [], [], str, [], promptName, [], [],
            new InferenceLimits(null, null),
            new InferenceProtocol(new InferenceProtocolLimits()));
    }

    private static WorkflowPatch PatchAffecting(params string[] ids) => new()
    {
        BaseDesignFingerprint = "base",
        DerivedFromArtifacts = ["contracts/billing@1"],
        Rationale = "r",
        AddSteps = ids.Select(id => Step(id, "t", [])).ToArray(),
        ReplaceSteps = [], RemoveStepIds = [],
        AddBindings = ids.Select(id => Bind(id, "r")).ToArray(),
        ReplaceBindings = [], DependencyEdits = [],
    };

    [Fact]
    public void TQR_PL32_Validator_guards_carry_exact_parameter_names()
    {
        var plan = Plan();
        var patch = PatchAffecting("implement_cache");
        ((Action)(() => PatchPreservationValidator.Validate(null!, plan, patch)))
            .Should().Throw<ArgumentNullException>().Which.ParamName.Should().Be("prior");
        ((Action)(() => PatchPreservationValidator.Validate(plan, null!, patch)))
            .Should().Throw<ArgumentNullException>().Which.ParamName.Should().Be("candidate");
        ((Action)(() => PatchPreservationValidator.Validate(plan, plan, null!)))
            .Should().Throw<ArgumentNullException>().Which.ParamName.Should().Be("patch");
    }

    [Fact]
    public void TQR_PL33_Unchanged_prompts_produce_no_drift()
    {
        var prior = Plan() with { Prompts = [Prompt("greet")] };
        var candidate = Plan() with { Prompts = [Prompt("greet")] };
        PatchPreservationValidator.Validate(prior, candidate, PatchAffecting("implement_cache"))
            .Should().BeEmpty();
    }

    [Fact]
    public void TQR_PL34_Prompt_changed_outside_scope_is_reported_exactly()
    {
        var prior = Plan() with { Prompts = [Prompt("greet", "hello")] };
        var candidate = Plan() with { Prompts = [Prompt("greet", "goodbye")] };
        PatchPreservationValidator.Validate(prior, candidate, PatchAffecting("implement_cache"))
            .Should().ContainSingle()
            .Which.Should().Be("Candidate changes prompt 'greet' outside the patch scope.");
    }

    [Fact]
    public void TQR_PL35_Prompt_removed_and_added_outside_scope_are_reported_exactly()
    {
        var prior = Plan() with { Prompts = [Prompt("old")] };
        var candidate = Plan() with { Prompts = [Prompt("new")] };
        var drifts = PatchPreservationValidator.Validate(prior, candidate, PatchAffecting("implement_cache"));
        drifts.Should().Equal(
            "Candidate adds prompt 'new' outside the patch scope.",
            "Candidate removes prompt 'old' outside the patch scope.");
    }

    [Fact]
    public void TQR_PL36_Prompt_referenced_only_by_an_affected_step_is_allowed()
    {
        var prior = Plan() with
        {
            Prompts = [Prompt("greet")],
            Nodes = [.. Plan().Nodes, Inference("implement_cache", "greet")],
        };
        var candidate = prior with { Prompts = [Prompt("greet", "changed")] };

        PatchPreservationValidator.Validate(prior, candidate, PatchAffecting("implement_cache"))
            .Should().BeEmpty("the only referencing node is inside the patch scope");
    }

    [Fact]
    public void TQR_PL37_Prompt_referenced_by_an_unaffected_node_still_drifts()
    {
        var prior = Plan() with
        {
            Prompts = [Prompt("greet")],
            Nodes = [.. Plan().Nodes, Inference("review_summary", "greet")],
        };
        var candidate = prior with { Prompts = [Prompt("greet", "changed")] };

        PatchPreservationValidator.Validate(prior, candidate, PatchAffecting("implement_cache"))
            .Should().ContainSingle()
            .Which.Should().Be("Candidate changes prompt 'greet' outside the patch scope.");
    }

    [Fact]
    public void TQR_PL38_Literal_return_outside_scope_drifts_with_exact_message()
    {
        var prior = Plan();
        var candidate = Plan() with
        {
            Nodes =
            [
                .. Plan().Nodes.Where(n => n is not ReturnNode),
                new ReturnNode("return_result", P("return_result"),
                    new LiteralBinding(JsonSerializer.SerializeToElement("done"))),
            ],
        };

        PatchPreservationValidator.Validate(prior, candidate, PatchAffecting("implement_cache"))
            .Should().ContainSingle()
            .Which.Should().Be("Candidate changes the workflow return outside the patch scope.");
    }

    // ------------------------------------------------------ stage validator

    private static PlanningStageDefinition Def(string id, string kind, params string[] inputKinds) => new()
    {
        Id = id,
        ArtifactKind = kind,
        SystemPack = "sys",
        UserPack = "user",
        InputKinds = inputKinds,
        OutputSchema = "{}",
        MaxAttempts = 3,
        ModelProfile = "implementation",
    };

    private static PlanningStageCatalogue Catalogue() => PlanningStageCatalogue.Create(
    [
        Def("spec", "contracts", []),
        Def("impl", "code", ["contracts"]),
        Def("verify", "report", ["code"]),
    ]);

    private static PlanningStagePlan StagePlan(PlanningStageCatalogue catalogue, params PlannedStage[] stages) => new()
    {
        Stages = stages,
        Rationale = "plan under test",
        Provenance = new PlanningStagePlanProvenance
        {
            ProducedBy = "test-decider",
            InputRevisions = ["contracts/spec@1"],
            DefinitionCatalogueVersion = catalogue.Version,
        },
    };

    private static PlannedStage Stage(string name, string stageId, string[]? dependsOn = null, string[]? inputs = null) =>
        new()
        {
            StageId = stageId,
            Name = name,
            DependsOn = dependsOn ?? [],
            InputArtifacts = inputs ?? [],
        };

    [Fact]
    public void TQR_PL40_StageValidator_guards_carry_exact_parameter_names()
    {
        var catalogue = Catalogue();
        var plan = StagePlan(catalogue, Stage("contracts/spec", "spec"));
        ((Action)(() => PlanningStageValidator.Validate(null!, catalogue, new HashSet<string>())))
            .Should().Throw<ArgumentNullException>().Which.ParamName.Should().Be("plan");
        ((Action)(() => PlanningStageValidator.Validate(plan, null!, new HashSet<string>())))
            .Should().Throw<ArgumentNullException>().Which.ParamName.Should().Be("catalogue");
        ((Action)(() => PlanningStageValidator.Validate(plan, catalogue, null!)))
            .Should().Throw<ArgumentNullException>().Which.ParamName.Should().Be("knownRevisions");
    }

    [Fact]
    public void TQR_PL41_Admissible_plan_has_no_errors()
    {
        var catalogue = Catalogue();
        var known = new HashSet<string>(StringComparer.Ordinal) { "contracts/spec@1" };
        var plan = StagePlan(catalogue,
            Stage("contracts/spec", "spec"),
            Stage("code/impl", "impl", ["contracts/spec"], ["contracts/spec@1"]),
            Stage("report/verify", "verify", ["code/impl"]));

        PlanningStageValidator.Validate(plan, catalogue, known).Should().BeEmpty();
    }

    [Fact]
    public void TQR_PL42_Missing_rationale_and_provenance_are_reported_and_short_circuit()
    {
        var catalogue = Catalogue();
        var plan = new PlanningStagePlan
        {
            Stages = [],
            Rationale = " ",
            Provenance = null!,
        };
        PlanningStageValidator.Validate(plan, catalogue, new HashSet<string>(StringComparer.Ordinal))
            .Should().Equal(
                "Stage plan must state a rationale.",
                "Stage plan must carry provenance.");
    }

    [Fact]
    public void TQR_PL43_Provenance_errors_are_exact_and_stale_short_circuits()
    {
        var catalogue = Catalogue();
        var plan = StagePlan(catalogue, Stage("contracts/spec", "spec")) with
        {
            Provenance = new PlanningStagePlanProvenance
            {
                ProducedBy = " ",
                InputRevisions = ["contracts/spec@9", "contracts/spec@9", "contracts/spec@8"],
                DefinitionCatalogueVersion = "stale-version",
            },
        };

        PlanningStageValidator.Validate(plan, catalogue, new HashSet<string>(StringComparer.Ordinal) { "contracts/spec@1" })
            .Should().Equal(
                "Stage plan provenance must name its producer.",
                "Stage plan was built against a different definition catalogue and is stale.");
    }

    [Fact]
    public void TQR_PL44_Unknown_input_revisions_are_distinct_sorted_ordinal()
    {
        var catalogue = Catalogue();
        var plan = StagePlan(catalogue, Stage("contracts/spec", "spec")) with
        {
            Provenance = new PlanningStagePlanProvenance
            {
                ProducedBy = "test",
                InputRevisions = ["contracts/spec@z", "contracts/spec@a", "contracts/spec@z"],
                DefinitionCatalogueVersion = catalogue.Version,
            },
        };

        PlanningStageValidator.Validate(plan, catalogue, new HashSet<string>(StringComparer.Ordinal))
            .Should().Equal(
                "Stage plan provenance observes unknown artifact revision 'contracts/spec@a'.",
                "Stage plan provenance observes unknown artifact revision 'contracts/spec@z'.");
    }

    [Fact]
    public void TQR_PL45_Instance_level_errors_are_all_reported()
    {
        var catalogue = Catalogue();
        // Note: a duplicate instance name cannot be observed here - Validate
        // reports it but HasCycle->Order then throws on the duplicate key, so
        // the duplicate branch is covered by the dedicated test below.
        var plan = StagePlan(catalogue,
            Stage(" ", "spec"),
            Stage("contracts/spec", "spec"),
            Stage("contracts/ghost", "no-such-stage"),
            Stage("contracts/mis", "impl"),
            Stage("report/self", "verify", ["report/self"]),
            Stage("report/unk", "verify", ["contracts/missing"]));

        var errors = PlanningStageValidator.Validate(
            plan, catalogue, new HashSet<string>(StringComparer.Ordinal) { "contracts/spec@1" });

        errors.Should().Equal(
            "Stage instances must be named.",
            "Stage instance ' ' is not a kind/name identity.",
            "Stage instance 'contracts/ghost' references unknown stage id 'no-such-stage'.",
            "Stage instance 'contracts/mis' has kind 'contracts' but definition 'impl' produces 'code'.",
            "Stage instance 'report/self' cannot depend on itself.",
            "Stage instance 'report/unk' depends on unknown instance 'contracts/missing'.",
            "Stage plan contains a dependency cycle.");
    }

    [Fact]
    public void TQR_PL45b_Duplicate_instance_names_throw_in_the_cycle_check()
    {
        // The duplicate-instance error is added first, but HasCycle -> Order
        // builds a name dictionary and throws before the list is returned;
        // the observable contract is therefore the ArgumentException.
        var catalogue = Catalogue();
        var plan = StagePlan(catalogue,
            Stage("contracts/spec", "spec"),
            Stage("contracts/spec", "spec"));
        ((Action)(() => PlanningStageValidator.Validate(
            plan, catalogue, new HashSet<string>(StringComparer.Ordinal))))
            .Should().Throw<ArgumentException>();
    }

    [Fact]
    public void TQR_PL46_Kind_mismatch_and_input_kind_errors_are_exact()
    {
        var catalogue = Catalogue();
        var known = new HashSet<string>(StringComparer.Ordinal) { "contracts/spec@1", "code/impl@1" };
        var plan = StagePlan(catalogue,
            Stage("code/spec", "spec"),
            Stage("report/impl", "impl", inputs: ["code/impl@1", "contracts/spec@9"]));

        var errors = PlanningStageValidator.Validate(plan, catalogue, known);

        errors.Should().Contain(e => e ==
            "Stage instance 'code/spec' has kind 'code' but definition 'spec' produces 'contracts'.");
        errors.Should().Contain(e => e ==
            "Stage instance 'report/impl' has kind 'report' but definition 'impl' produces 'code'.");
        errors.Should().Contain(e => e ==
            "Stage instance 'report/impl' consumes unknown artifact revision 'contracts/spec@9'.");
        // impl declares only contracts as input kind; code/impl@1 is kind code
        errors.Should().Contain(e => e ==
            "Stage instance 'report/impl' consumes kind 'code' which definition 'impl' does not declare.");
    }

    [Fact]
    public void TQR_PL47_Upstream_kind_not_declared_is_exact()
    {
        var catalogue = Catalogue();
        // verify declares only code as input; spec upstream produces contracts
        var plan2 = StagePlan(catalogue,
            Stage("contracts/spec", "spec"),
            Stage("report/verify", "verify", ["contracts/spec"]));

        var errors = PlanningStageValidator.Validate(
            plan2, catalogue, new HashSet<string>(StringComparer.Ordinal) { "contracts/spec@1" });

        errors.Should().Contain(e => e ==
            "Stage instance 'report/verify' consumes 'contracts' which definition 'verify' does not declare.");
    }

    [Fact]
    public void TQR_PL48_Cycle_is_reported_and_Order_returns_empty()
    {
        var catalogue = PlanningStageCatalogue.Create([Def("loop", "code", ["code"])]);
        var known = new HashSet<string>(StringComparer.Ordinal) { "contracts/spec@1" };
        var plan = StagePlan(catalogue,
            Stage("code/a", "loop", ["code/b"]),
            Stage("code/b", "loop", ["code/a"]));

        PlanningStageValidator.Validate(plan, catalogue, known)
            .Should().ContainSingle()
            .Which.Should().Be("Stage plan contains a dependency cycle.");

        PlanningStageValidator.Order(plan.Stages).Should().BeEmpty();
    }

    [Fact]
    public void TQR_PL49_Order_is_topological_and_deterministic()
    {
        var catalogue = Catalogue();
        var plan = StagePlan(catalogue,
            Stage("report/verify", "verify", ["code/impl"]),
            Stage("contracts/spec", "spec"),
            Stage("code/impl", "impl", ["contracts/spec"]));

        PlanningStageValidator.Order(plan.Stages).Select(s => s.Name)
            .Should().Equal("contracts/spec", "code/impl", "report/verify");
    }

    [Fact]
    public void TQR_PL50_Catalogue_rejects_duplicate_ids_sorted_ordinal()
    {
        var act = () => PlanningStageCatalogue.Create([Def("b", "k"), Def("a", "k"), Def("b", "k")]);
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("Stage catalogue contains duplicate ids: b.");
    }

    [Fact]
    public void TQR_PL51_Catalogue_validates_every_definition_field()
    {
        var bad = Def("x", "k");
        var invalid = bad with
        {
            Id = " ", ArtifactKind = "", SystemPack = " ", UserPack = "",
            OutputSchema = "", MaxAttempts = 0, ModelProfile = " ",
        };
        var act = () => PlanningStageCatalogue.Create([invalid]);
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("Stage definition ' ' is invalid: Id must not be empty. ArtifactKind must not be empty. " +
                         "SystemPack must not be empty. UserPack must not be empty. OutputSchema must not be empty. " +
                         "MaxAttempts must be at least 1. ModelProfile must not be empty.");
    }

    [Fact]
    public void TQR_PL52_Catalogue_version_is_ordered_fingerprint()
    {
        var a = PlanningStageCatalogue.Create([Def("b", "k2"), Def("a", "k1")]);
        var b = PlanningStageCatalogue.Create([Def("a", "k1"), Def("b", "k2")]);
        a.Version.Should().Be(b.Version, "definition order must not affect the fingerprint");
        a.Version.Should().StartWith(PlanningStageCatalogue.VersionScheme);
        a.Definitions.Select(d => d.Id).Should().Equal("a", "b");
    }
}
