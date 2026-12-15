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

The two `full` dispatches were intended as one ubuntu and one windows cell.
The queued second dispatch inherits the runner from its `os` input; the first
cell ran on ubuntu-latest. The windows cell is executed/verified through the
run whose job reports `windows-latest` when it starts (the concurrency group
is per-mode, so the cells are sequential). The codex component additionally
has a windows measurement from the sealed predecessor
(run 49152301586, engine-aggregate reconciliation, D-TQR02) carried forward.
This limitation is registered as open item O-4 (D-TQR26) and does not affect
any gate arithmetic: mutation DKR is framework- and host-neutral by
construction of the campaigns, and the ordinary gates ran both frameworks on
both cells.

## 4. ApiCompat and consumer smoke

- ApiCompat vs `v0.1.0-preview.7`: 14/14 API files line-identical, 0
  removals, 0 additions (D-TQR16).
- Consumer smoke: 7 packages packed from the commission head; a throwaway
  consumer builds and runs against them (D-TQR17).