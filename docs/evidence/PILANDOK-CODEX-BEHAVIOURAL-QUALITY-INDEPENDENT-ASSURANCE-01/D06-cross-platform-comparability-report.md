# D06 — Cross-Platform Comparability Report

Commission: **PILANDOK-CODEX-BEHAVIOURAL-QUALITY-INDEPENDENT-ASSURANCE-01**

## 1. The claim under test

> "the first like-for-like Windows/Linux pair … same commit, same 280-test suite,
> same 1353-mutant inventory, only the OS differed" — D-CDC20 §6

## 2. Verified identity of the things that *were* identical

| Property | Linux | Windows | Verdict |
|----------|-------|---------|---------|
| Source revision | `7e10a6b6` | `7e10a6b6` | **identical** — job logs show the same checkout |
| Production source tree | — | — | **identical** (`git diff` empty) |
| Mutation configuration | `stryker.security-codex.json` | same | **identical** — one config, no platform filter |
| `mutate` filter | `**/*.cs` | same | **identical** |
| Mutation level | Standard | Standard | **identical** |
| Concurrency | 4 | 4 | **identical** |
| `coverage-analysis` | off | off | **identical** |
| Thresholds | high 90 / low 85 / break 85 | same | **identical** |
| Engine + version | dotnet-stryker 5.2.0 | same | **identical** |
| Test runner / TFM | mtp / net10.0 | same | **identical** |
| SDK / runtime installed | 10.0.405 / 10.0.16 | same | **identical** |
| **Mutation inventory** | 1353 mutants, identical identity set | **1353, matched 1353/1353, unmatched 0** | **identical — proven by join, not asserted** |

## 3. What was *not* identical

| Property | Linux | Windows |
|----------|-------|---------|
| Runner OS | Ubuntu 26.04.1 LTS | Windows Server 2025 |
| Runner image | `20261214.36.1` | `20261213.340.1` |
| **Executed inventory** | **871** | **880** |
| Timeouts | 30 | 21 |
| Reporter / provenance | engine manifest + workflow reconciliation ran | commission-authored manifest, reconciliation skipped |
| Post-campaign steps | ran | skipped |

**The executed inventory is NOT identical.** 871 vs 880. The identical *generated*
inventory (1353) produces a different *executed* set because timeouts differ.

## 4. The five identities the mandate requires to be distinguished

| Concept | Status in this pair | Proof |
|---------|---------------------|-------|
| **Identical mutation inventory** | **HOLDS** | 1353 generated on both; identity join matches 1353/1353 with 0 unmatched |
| **Identical executed inventory** | **DOES NOT HOLD** | 871 vs 880 — 9 more mutants executed on Windows because 9 fewer timed out |
| **Identical test inventory** | **HOLDS numerically, unverified semantically** | 280 tests on both; no assertion-level equivalence established; see §5 |
| **Identical execution semantics** | **DOES NOT HOLD** | different OS, different runner image, 4× different concurrency timings, different filesystem and process semantics |
| **Identical behavioural coverage** | **DOES NOT HOLD** | this is precisely what the per-file split shows differs |

The pair is therefore **like-for-like on source, configuration, toolchain and
inventory**, and **not** like-for-like on execution semantics or coverage. The
phrase "only the OS differed" is accurate as a statement of *provenance* and
misleading as a statement of *comparability*, because OS is exactly the variable
whose effect is being measured.

## 5. The test-inventory identity is asserted, not proven

Both runs executed 280 tests. But:

- the codex suite is **partitioned into collections** (`[Collection("CodexHostState")]`, 7 classes), so *which* tests run, and in *what order*, can
  differ between platforms;
- no per-test outcome manifest was captured for either campaign;
- 4 of the 284 tests are `async` and timing-sensitive by construction.

So the test *count* matches while the test *execution* is not proven equivalent.
A 117-mutant status change (D07) is within the range that execution-order and
timing differences could contribute to.

## 6. Residual comparability limits

| Limit | Effect on the comparison | Severity |
|-------|--------------------------|----------|
| Runner images differ by one day | small, unmeasurable | low |
| `dotnet --version` recorded only on Linux | cannot confirm the same default SDK was used | **medium** — unquantified |
| No per-test outcome evidence | cannot separate timing from behavioural causes | **medium** |
| One campaign per platform | no stability estimate on either side | **high** |
| Windows unreconciled | the Windows number has no pipeline-level verification | **high** |

## 7. Attribution discipline

The +65 Windows kills are **NOT** evidence of test effectiveness. Nothing between
the two campaigns changed: same tests, same source, same config. The delta is
attributable to platform, alone, and the mechanism must be adjudicated per
mutant — which is what D08 does.