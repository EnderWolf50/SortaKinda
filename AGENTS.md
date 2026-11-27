# SortaKinda Taiwan API 13 branch

`api13` keeps MidoriKami/SortaKinda at its last Dalamud API 13 revision for the Taiwan client (game 7.3), plus the changes in `docs/TW_API13_CHANGES.md`. Read that record before changing this branch.

## Invariants

- Keep `master` aligned with the upstream `MidoriKami/SortaKinda`.
- Build `api13` against `$DALAMUD_HOME`; do not substitute another Dalamud installation.
- Preserve the API 13 base and the pinned submodule commits recorded in `docs/TW_API13_CHANGES.md`.
- Do not change game signatures or client-structure assumptions without evidence from the Taiwan client.
- Treat a passing restore, build and package check separately from in-game plugin-load and sorting checks.
- After any reset or update of the `KamiToolKit` submodule, reapply and verify the `KamiToolKit` patch in the record.
