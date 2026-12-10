# D-PR141 — Post-publication verification plan (prepared, not executed)

After publication (owner-gated), verify within 24h:

1. **Feed state**: all 7 IDs list `0.1.0-preview.7` in flatcontainer index; nuspec of
   each shows Apache-2.0, correct repo URL, correct dependency versions; downloaded
   nupkg SHA-256 == D-PR124 hashes (or documented re-pack delta).
2. **Fresh consumer**: clean machine/cache, `dotnet add package` each of the 7 at
   `0.1.0-preview.7` from nuget.org only, build + run the D-PR130 consumer checks
   (23/23) on net8.0 and net10.0.
3. **Portal**: nuget.org package pages show correct metadata, license, symbols
   (snupkg) present, not deprecated/unlisted.
4. **Repo state**: tag `v0.1.0-preview.7` exists at the promoted head; GitHub release
   published from D-PR136 text; `main` == tagged head; PR #4 merged/closed per owner
   choice; no other branches/tags modified.
5. **Monitoring**: watch for install errors / vulnerability reports (private channel
   per SECURITY.md); first-week issue triage plan in D-PR142.
