# SortaKinda Taiwan API 13 maintenance

## Lineage

- Upstream: <https://github.com/MidoriKami/SortaKinda> (remote `upstream`, default branch `master`). The fork is remote `origin`. The branch preserves the upstream source, not a third-party derivative.
- Base: `e5b566d79c5ec482accbc059ff68914bc71e5134` ("Update libs", 2025-08-13). No tag. At this commit the project uses `Dalamud.NET.Sdk/13.0.0`, `Version` `2.1.1.5`, and MSBuild evaluates the target framework to `net9.0-windows`.
- Evidence: the next upstream commit moving `Dalamud.NET.Sdk` is `96e95fe5fd00a7d2b3f9441e520d99caa6bc7463` ("API14", 2025-12-19), whose first parent is the base. It moves the SDK from `13.0.0` to `14.0.1` and advances both submodules.
- Submodules: `KamiLib` pinned at `4b9b72d59b5f46dcdce0416e070ea6328738205a` (<https://github.com/MidoriKami/KamiLib>), unmodified. `KamiToolKit` now points at the fork <https://github.com/EnderWolf50/KamiToolKit>, branch `api13`, commit `958d7b0c2398d7d1ad39996968b988cdace6c702`: upstream `bce6b011ae3fe7cbf4585d65f5418512083173b5` (<https://github.com/MidoriKami/KamiToolKit>, "Rewrite NativeListController", 2025-08-10) plus the patch under Changes.
- The base predates the Taiwan 7.3.5 game-version baseline used by this environment.
- Signatures: SortaKinda has no hard-coded signatures at the base. The pinned `KamiToolKit` has three nullable experimental signatures; no newer signatures were copied in, and their runtime resolution is unverified.
- Other remotes compared: upstream `KamiToolKit` commit `6b59791656d461e270a00c1e9e0e62c56ffeebc7` ("Update for ClientStructs Breaking Changes", 2025-09-02), which makes the same `ushort` correction as the patch below.
- Local commits on `api13`: `a5ded03` (the changes below) and the record commit `a9e1e3a`.

## Changes

- `KamiToolKit/NodeParts/Timeline.cs` (fork commit `958d7b0`): cast the animation label ID to `ushort` in `PlayAnimation` and `StopAnimation`. The Taiwan `$DALAMUD_HOME` FFXIVClientStructs exposes `AtkTimeline.PlayAnimation` with a `ushort` label ID and marks the old `byte` overload as a compile error (`CS0619`).
- `KamiToolKit/Nodes/Image/GifImageNode.cs` (fork commit `958d7b0`): cast the GIF animation label ID to `ushort`, for the same `CS0619` error.
- Traditional Chinese (Taiwan) interface localization: added `SortaKinda/Loc.cs`, embedded `SortaKinda/Localization/zh-TW.json` (119 catalog entries) in `SortaKinda/SortaKinda.csproj`, recorded the string audit in `docs/zh-TW-inventory.tsv`, and wrapped the player-facing strings of `SortaKindaPlugin.cs`, `Addons/`, `Classes/RangeFilter.cs`, `Classes/ToggleFilter.cs`, `ViewComponents/` and `Windows/` in `Loc.T`/`Loc.F`, active only while Dalamud's `UiLanguage` is `tw`. `[Description]` enum labels and `RangeFilter` labels, which are stored in configuration, stay English in source and are translated where drawn; the tutorial texts became properties joining `Loc.T` fragments. Default rule names (`Unsorted`, `New Rule`) stay English, since they are stored in configuration. Hard-coded: `Punchline` and `Description` in `SortaKinda/SortaKinda.json`. Strings inside the `KamiLib` and `KamiToolKit` submodules stay English.

These are the three call sites of the old overload. The patch takes only this type correction from `6b59791` instead of advancing the submodule through unrelated later changes. `.gitmodules` points `KamiToolKit` at the fork, so `git submodule update --init` checks out the patched commit.
- Traditional Chinese gap round (2026-12-01): the default sorting rule's stored name `Unsorted` is translated where it is drawn, for the default rule only (`ViewComponents/SortingRuleListView.cs`, `SortingRuleTooltipView.cs`); the configuration keeps the English name. The catalog has 120 entries. KamiLib's own configuration-manager text stays English (submodule, not forked).

## Build and package

`$DALAMUD_HOME` (machine-local environment variable) points at the Taiwan Dalamud injector directory (Dalamud `13.0.0.16`, API 13). Installed .NET 9 SDK: `9.0.316`. The commands pass it explicitly as `DalamudLibPath`.

Build command, run from the repository root:

```bash
dotnet restore SortaKinda/SortaKinda.csproj --locked-mode "-p:DalamudLibPath=$DALAMUD_HOME/" --nologo
dotnet build SortaKinda/SortaKinda.csproj -c Release --no-restore "-p:DalamudLibPath=$DALAMUD_HOME/" --nologo
```

Last verified build: 2026-11-27, commit `a5ded0357`:

- `DalamudApiLevel`: 13.
- `AssemblyVersion`: 2.1.1.5.
- Package: `SortaKinda/bin/Release/SortaKinda/latest.zip`.
- `latest.zip` SHA-256: `ca2e517062fc9bf0d86375e3dc90e4bc74b705fafb9012bab4bd1a23d0f40fff`.

This build supersedes the earlier `latest.zip` SHA-256 `91d47e00…`. An earlier build passed the locked restore for SortaKinda, KamiLib and KamiToolKit and the Release build with 10 obsolete-API warnings and no errors.

ZIP timestamps are not deterministic, so a rebuild can change the checksum. Re-check the manifest and recompute the checksum after each build.

## Runtime verification

Confirmed in game: none. A build and an API 13 manifest do not prove game-binary or UI-layout compatibility.

Pending for the gap round: with Dalamud's language `tw`, check the rule list and the rule tooltip show 未分類 for the default rule while a rule you named yourself keeps its name; with English, the default rule reads Unsorted.

Pending in the Taiwan client:

1. The plugin constructs and loads without `KamiToolKit` signature-resolution errors.
2. Inventory, expanded inventory, large inventory and armoury-board sort controls attach and detach correctly.
3. Sorting moves the intended items without corrupting inventory order data.
4. Character-specific configuration loads and saves.
5. Sort-on-login, job-change and zone-change triggers behave as configured.
6. With Dalamud's language set to `tw`, the configuration window, rule configuration window, tutorial, sort buttons and tooltips on the inventory and armoury windows, and the import, export and sort-cooldown chat messages show Traditional Chinese; after switching Dalamud to English and reopening the windows (sort buttons: reopen the inventory), they show English.

Do not replace a missing Taiwan signature with bytes from a newer client. Capture evidence from the target executable or a real in-game failure before changing signature-bearing code.

## Rebase policy

- Keep `master` tracking upstream; keep regional work on `api13`.
- The base is the first parent of the API 14 transition `96e95fe`, so no newer upstream revision stays on API 13. Rebuild from the base SHA, then initialize the submodules at the pinned commits.
- Reapply only the three `ushort` casts unless Taiwan-client evidence requires more.
- After every rebase, re-run locked restore, Release build, manifest check, checksum, deployment hash check, and the focused in-game checks.
