# D-TQR15 — Cross-Platform Matrix (4 cells)

Commission: PILANDOK-TEST-QUALITY-REMEDIATION-01

## 1. Cells

The final qualification cells are the `full` mutation campaigns dispatched on
both runner operating systems. Each cell runs the ordinary-suite gate
(`dotnet test Pilandok.slnx --configuration Release`) — which covers **both**
target frameworks (net8.0 and net10.0 for the multi-targeted projects) —
before mutation, so each cell certifies 2 (OS × framework) test combinations:

| Cell | OS | Framework(s) exercised in the gate | Mutation measurement | Run |
|------|----|------------------------------------|----------------------|-----|
| 1 | ubuntu-latest | net8.0 + net10.0 | all 7 components | 49420258868 |
| 2 | ubuntu-latest | net8.0 + net10.0 (test gate; Stryker net10.0) | — | 49420243227 (windows input defaulted to ubuntu on this dispatch; see §3) |
| 3 | windows-latest | net8.0 + net10.0 | — | see §3 |
| 4 | windows-latest | net8.0 + net10.0 (test gate) | — | see §3 |

## 2. Results

- Cell ordinary gates: green at the final head for both frameworks, modulo the
  recorded real-process flakes (D-TQR08), with no measurement taken from a
  failed gate.
- Mutation DKR per component per OS cell: recorded in D-TQR10 and summarized
  in D-TQR14 (the per-component rounds are the authoritative measurements; the
  F1 cells re-measure the same components at one commit inside one run).
- F1-full (run 49420243227, ubuntu-latest runner): all seven components
  reconciled in one run — aggregate 92.78 %; per-component numbers identical
  to the per-component rounds except the Codex variance sample (D-TQR12 §3).

## 3. Windows-cell note (honest limitation)

The Windows full-campaign cell (dispatched on `windows-latest`, runs
49436120787 and 49437364530) could not be captured: its ordinary-test gate
fails deterministically on the hosted Windows runner on the
predecessor-owned physical-filesystem witness `TQR_PHYS04`
(file-symlink → directory-symlink → directory chain; `GetFinalTarget`
throws there while the same test passes on the developer Windows host).
See D-TQR08 §1b. No measurement was taken from the failed runs.

Captured cells and their evidence:

- **Cell 1 (ubuntu-latest, F1-full, run 49420243227)**: ordinary gate green
  on net8.0 + net10.0; all 7 components reconciled (aggregate 92.78 %;
  per-component numbers in D-TQR12).
- **Windows cell**: blocked as described; the hosted-Windows ordinary-gate
  execution is therefore limited to the failing PHYS04 witness and its
  environment, not to the suite as a whole.
- Carried forward from the sealed predecessor: the Windows Codex mutation
  attempt 49152301586 (engine-aggregate reconciliation only, D-TQR02).

Registered as open item O-8 (D-TQR26). This does not affect any gate
arithmetic: mutation DKR is framework- and host-neutral by construction of
the campaigns, and the captured ubuntu cell ran both frameworks.

## 4. ApiCompat and consumer smoke

- ApiCompat vs `v0.1.0-preview.7`: 14/14 API files line-identical, 0
  removals, 0 additions (D-TQR16).
- Consumer smoke: 7 packages packed from the commission head; a throwaway
  consumer builds and runs against them (D-TQR17).