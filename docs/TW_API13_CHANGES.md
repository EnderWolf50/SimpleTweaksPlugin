# SimpleTweaksPlugin Taiwan API 13 maintenance

## Lineage

- Upstream: <https://github.com/Caraxi/SimpleTweaksPlugin> (remote `upstream`, default branch `main`). The fork is remote `origin`.
- Base: `e1b181a5574f49168bf40bebcbb4779f0d77637c` ("1.10.12.6", 2025-11-29). No tag; `git describe` gives `1.10.5.1-144-ge1b181a`. At this commit `SimpleTweaksPlugin.csproj` targets `net9.0-windows`, references `DalamudPackager` 13.0.0, sets `Version` 1.10.12.6, and restores from a lock file.
- Evidence: the next upstream commit changing the API is `4cbb8753157a934bb126843d693a51491e0a0e6b` ("Preliminary 7.4", 2025-12-19), whose first parent is the base. It moves the target framework from `net9.0-windows` to `net10.0-windows`, `DalamudPackager` from 13.0.0 to 14.0.1, and `lib/KamiToolKit` to a newer revision.
- Submodules: `lib/KamiToolKit` at `ec4704b299c78b85d618059e3dc17c045b6bf845` (MidoriKami/KamiToolKit, `Dalamud.NET.Sdk/13.1.0`).
- Other remotes compared: `reference` (cycleapple/SimpleTweaksPlugin, branch `api13-tw`). Its merge base with upstream is `f2ba77b14f3fe2b3bf870210b44f8a0c4dabbf48` ("1.10.11.1", 2025-08-10), 34 first-parent commits before this base. Its only commit since then, `2c7b83c` ("fix: observe optional metrics request failures"), catches exceptions from the optional metrics upload in `MetricsService.cs` and raises `Version` to 1.10.11.2. It is a general robustness change, not a Taiwan client fix, and is not ported.

## Changes

- `Tweaks/Chat/ReplyChannelSwitch.cs`: adds a `ClientLanguage.TraditionalChinese` arm with the Taiwan `/r` error text `「/r」出現問題：1號指定的字串不存在。`. Without it the language switch reached its throwing default arm, so the Reply Channel Switch tweak failed to enable on the Taiwan client. The text is LogMessage row 3802 (`「<string(lstr3)>」出現問題：<num(lnum1)>號指定的<string(lstr2)>不存在。`) rendered with the command `/r`, parameter number 1 and Addon row 3632 (`字串`), the same rows the English text (`“/r” requires a valid string.`, Addon 3632 `string`) comes from.
- `Tweaks/FixTarget.cs`: adds a `ClientLanguage.TraditionalChinese` regex `^「(.+)」出現問題：\d+號指定的目標名不正確。$`. Without it the regex was null and the chat handler threw a `NullReferenceException` on the first error message after `/target <name>`. The pattern is LogMessage row 3803 (`「<string(lstr3)>」出現問題：<num(lnum1)>號指定的<string(lstr2)>不正確。`) with Addon row 3621 (`目標名`), the rows behind the English `“(.+)” is not a valid target name.`; it captures the name as the other languages do.
- Traditional Chinese interface through the plugin's own `Loc` (Crowdin format): `Localization/zh-TW.strings.json` translates all 642 keys of `strings.json` (game terms from the Taiwan sheets, `docs/zh-tw-glossary.tsv`), embedded in `SimpleTweaksPlugin.csproj` as `SimpleTweaksPlugin.Localization.zh-TW.json`, which `Loc.LoadLanguage` reads before any copy in the plugin's loc directory (commit `8e71578`). The file is not named `zh-TW.json` so that name stays free for the catalog of literals outside `Loc`. `SimpleTweaksPlugin.SetupLocalization` picks `zh-TW` for `ClientLanguage.TraditionalChinese` or, on another client, when Dalamud's UI language is `tw`; it applies only while `PluginConfig.Language` is unset, and `zh-TW` is listed in the settings' language dropdown (unless Crowdin's list ever adds it), so English stays selectable there. Hardcoded: the Description and Punchline in `SimpleTweaksPlugin.yaml`. About 770 player-visible literals outside `Loc.Localize`/`LocString` stay English (`docs/zh-TW-inventory.tsv`, state `translate`); the next bullet translates their P0/P1 part.
- Traditional Chinese for the literals outside `Loc`, through the catalog: `TwLoc.cs` (the `scripts/zh_tw/template/Loc.cs` catalog class, renamed because `Loc` is the Crowdin class) reads `Localization/zh-TW.json` (604 entries), embedded in `SimpleTweaksPlugin.csproj` as `SimpleTweaksPlugin.TwCatalog.zh-TW.json` so its lookup cannot match the Crowdin resource. `TwLoc.Init` and `TwLoc.Dispose` run in the `SimpleTweaksPlugin` constructor and `Dispose`. `TwLoc.T`/`TwLoc.F` return Chinese only while Dalamud's UI language is `tw`, whatever `PluginConfig.Language` says; English otherwise. 670 P0/P1 `translate` rows are wrapped: chat errors and command help (`HelpMessage`), notifications, window titles, the config and changelog windows, and tweak config labels. Attribute text the catalog cannot reach at the literal (`TweakConfigOption` `HelpText`, `[Description]` and `[EnumTooltip]` enum labels, `ChangeMapAreaColors` `AreaType`, the category descriptions) is wrapped where it is drawn (`BaseTweak.DrawAutoConfig`, `TargetHP`, `ChangeMapAreaColors`, `SimpleTweaksPluginConfig`); the two `+`-joined `AreaType` description literals became one literal for that. `CollectableRewards.HeaderText` became a property and `ExpandedCurrencyDisplay`'s `text` a local so they can go through `TwLoc.T`. Rows already shown through `Loc.Localize`/`LocString` (tweak names, descriptions, config option names) are `preserve` with note `covered by Loc.Localize`. P2 rows (debug windows and the 184 changelog entries) stay English. No hardcoded items beyond the manifest.
- Traditional Chinese gap round (2026-12-01): the enum labels drawn with `ToString()` or `nameof` now go through `TwLoc.T` literals, through a `MoveModeName`, `DirectionName` or `PositionName` switch in `Tweaks/CombatMovementControl.cs`, `Tweaks/UiAdjustment/ExpandedCurrencyDisplay.cs`, `ImprovedInterruptableCastbars.cs` and `TargetCastbarCountdown.cs`; the config values stay the enum members. The default command help in `Tweaks/AbstractTweaks/CommandTweak.cs` names the tweak by its `LocalizedName` (the Crowdin `Loc` key) instead of its English `Name`. The catalog has 615 entries. The changelog stays out of scope.
- Cross-vendor review fixes (2026-12-01): the combo items of Combat Movement Type Control, Expanded Currency Display, Improved Interruptable Castbars and Target Castbar Countdown keep an ID that does not depend on the translation (`TwLoc.WithId`, ID = enum member) while the catalog is active; English IDs are unchanged.
- Translation breakage fix (2026-12-01, item 5): `Tweaks/TryOnCorrectItem.cs` passes English `"Default"` to `Editor(...)` and translates it only at `ImGui.Text`, keeping `name != "Default"` and the ImGui ID intact so the Default row does not show a Remove button under `tw`.

## Build and package

`$DALAMUD_HOME` (machine-local environment variable) points at the Taiwan Dalamud API 13 injector directory. The commands pass it explicitly as `DalamudLibPath`. Initialize the submodule first.

```bash
git -c url.https://github.com/.insteadOf=git@github.com: submodule update --init --recursive
dotnet restore SimpleTweaksPlugin.csproj --locked-mode "-p:DalamudLibPath=$DALAMUD_HOME/" --nologo
dotnet build SimpleTweaksPlugin.csproj -c Release --no-restore "-p:DalamudLibPath=$DALAMUD_HOME/" --nologo
```

Last verified build: 2026-11-27, commit `364e17ea3368229434c133941aaec7cd82b09b8a`; the branch tip adds only these docs, so its source is identical to that commit.

- `DalamudApiLevel`: 13.
- `AssemblyVersion`: 1.10.12.6.
- Package: `bin/Release/SimpleTweaksPlugin/latest.zip`.
- `latest.zip` SHA-256: `8b5571a84a50d3230abe7a62cea62a0764596f366b393e4e62751e7fb1037d32`.

The cycleapple reference ships `AssemblyVersion` 1.10.11.2.

## Runtime verification

Confirmed in game: none.

Signature scan (`scripts/sigscan.py` in the DalamudPlugins home repository, 2026-11-27) against the Taiwan `ffxiv_dx11.exe`: 100 byte patterns, 98 distinct, 1 missing. The missing one is `E8 ?? ?? ?? ?? 48 8D 4F 40 48 8B D0` in `Debugging/AddonDebug.cs`, hooked only when the "Enable Logging" box on the debug window's Addon Text tab is ticked, so only that debug logging is unavailable. It is unchanged since the reference merge base, so the reference build lacks it too. `E8 ?? ?? ?? ?? 41 B1 08` (`Tweaks/UiAdjustment/MarketEnhancements.cs`, the list setup hook) matches 20 call sites. Signature resolution takes the first, whose call target is the one 16 of the 20 share; whether it is the function the Market Enhancements tweak expects is an in-game check. Hooks declared through `TweakHook(typeof(...), nameof(...))` resolve through the Taiwan Dalamud's FFXIVClientStructs and are not part of the scan.

Pending for the gap round: with Dalamud's language `tw`, open the settings of Combat Movement Type Control, Expanded Currency Display (Direction and Grid Growth Direction), Improved Interruptable Castbars and Target Castbar Countdown and check the combo values show Chinese; type `/help` in chat with a command tweak enabled that has no help text of its own and check its help names the tweak in Chinese. Switch Dalamud to English and check the same places show English and the saved settings are unchanged.

Pending in the Taiwan client:

- Catalog literals (`TwLoc`): with Dalamud language `tw`, `/tweaks` errors, command help in `/xlhelp`, enable/disable notifications, the config window title and General Options labels, and tweak option labels (for example High Resolution Screenshots, Target HP display formats, Change Map Area Colors) show Traditional Chinese; after switching Dalamud to English they show English again (window titles set at load and option lists built when a tweak loads switch after a plugin reload).
- Localization: with no saved language, the settings and tweak names, descriptions and options show Traditional Chinese on the Taiwan client (and with Dalamud language `tw`); choosing `en` in General Options > Language shows English, choosing `zh-TW` again shows Chinese. A configuration saved before this change keeps its language until changed there.
- Load and reload Simple Tweaks, and open its configuration window.
- Reply Channel Switch: typing `/r` alone switches the chat channel to Tell (the added error text is rendered from the sheets, not recorded from the client).
- Fix '/target' command: `/target <part of a name>` targets the nearest matching object.
- Market Enhancements: the market board result list still sets up and the tweak's additions appear.
- Fixed offsets the plugin defines outside FFXIVClientStructs, which the scan cannot check. Added since the reference merge base: `Tweaks/AbstractTweaks/CommandTweak.cs` (`RaptureShellModule` + 0x2B2, macro error suppression for command tweaks) and `Tweaks/Chat/IncreaseChatBubbleLines.cs` (chat bubble entry `Timestamp` at 0x1B8). Present in the reference too: `Debugging/DebugManager.cs`, `Tweaks/CharaViewIncreasedZoom.cs`, `Tweaks/Chat/DisableChatAutoscroll.cs`, `Tweaks/EmoteLogSubcommand.cs`, `Tweaks/ExtendedMacroIcon.cs`, `Tweaks/OpenEstateAccess.cs`, `Tweaks/SpecialCharacterInput.cs`, `Tweaks/UiAdjustment/FadeUnavailableActions.cs`, `Tweaks/UiAdjustment/FastSearch.cs`, `Tweaks/UiAdjustment/RememberTitleSorting.cs`, `Utility/SendInput.cs`, `Utility/ValueParser.cs`, `lib/KamiToolKit/Nodes/InputText/TextInputNode.cs`.

Known limitations on the Taiwan client, unchanged from upstream:

- Tweaks that compare game text for English, Japanese, German and French only and fall back to English text elsewhere do not match Taiwan text: Auto Open Loot Window, Blue Action Info's duplicate check, Logos Tooltip, Exp Gain Level Percent (English-only regex).
- The View On Console Games Wiki and View On Gamer Escape hotkeys read the English `Item` sheet, and View On Eriones the Japanese one. The Taiwan data has only Traditional Chinese sheets and Lumina returns those, so the sites are searched with the Traditional Chinese name.

Pending for the review fixes: with SimpleTweaks' language Traditional Chinese, pick each value in those four combos and check the choice sticks; in English, the same.

Pending for breakage fixes: with Dalamud language `tw`, open Try On Correct Item settings and confirm the Default row shows `預設` with no Remove button; switch to English and confirm it shows `Default` with no Remove button.

## Rebase policy

Do not fast-forward `api13` across the API 14 transition `4cbb875`; the base is its first parent, so no newer upstream revision stays on API 13. Review and cherry-pick later upstream fixes individually, only once their API 13 compatibility and their signatures on the Taiwan executable are shown. Keep the base above when rebuilding or distributing this branch.
