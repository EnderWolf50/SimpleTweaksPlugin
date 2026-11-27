# SimpleTweaksPlugin Taiwan API 13 branch

`api13` keeps Caraxi/SimpleTweaksPlugin at its last Dalamud API 13 revision for the Taiwan client (game 7.3), plus the changes in `docs/TW_API13_CHANGES.md`. Read that record before changing this branch.

## Invariants

- The Taiwan runtime reports `ClientLanguage.TraditionalChinese` (7). A tweak that matches game text through a `ClientLanguage` switch needs a `TraditionalChinese` arm whose text comes from the Taiwan client's own sheets or a recorded in-game sample, never a translation.
- `lib/KamiToolKit` stays at the submodule revision the base pins (`ec4704b299c78b85d618059e3dc17c045b6bf845`).
