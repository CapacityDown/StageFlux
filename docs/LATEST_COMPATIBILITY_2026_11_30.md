# Latest-release compatibility audit — 2026-11-30

## Status and scope

Dependency update and **R.E.P.O. 0.5.4 Release build/contract verification completed**.
Following the user's game update, the installed Steam public-branch game is
**0.5.4**, build **26893562**, using Unity **6000.3.28f1**.
Stage Flux remains **5.0.0**, cumulative **build-249**. Live Unity gameplay and
vanilla-client multiplayer acceptance testing remain separate and unperformed.

## Official releases checked

- R.E.P.O.: **0.5.4**, from the [official Steam news feed](https://api.steampowered.com/ISteamNews/GetNewsForApp/v2/?appid=3241660&count=12&maxlength=5000).
- [MenuLib](https://thunderstore.io/c/repo/p/REPOModding/MenuLib/): **2.6.3**.
- [REPOConfig](https://thunderstore.io/c/repo/p/REPOModding/REPOConfig/): **1.3.0**.
- [BepInExPack](https://thunderstore.io/c/repo/p/BepInEx/BepInExPack/): **5.4.2305**, unchanged. SF_TEST's BepInEx assembly is **5.4.23.5**.

MenuLib and REPOConfig were downloaded from their official Thunderstore download
endpoints. Both archive manifests and embedded BepInPlugin GUIDs/versions were
checked. Stage Flux's manifest now requires those releases, its runtime minimum
MenuLib dependency is 2.6.3, and its local MenuLib build reference matches the
official DLL. REPOConfig is still not a compile-time reference. Optional-mod
dependencies and vanilla-client requirements have not changed.

## Preliminary verification against 0.5.2

- Release build-248: **0 warnings, 0 errors**.
- **11,159** regression/resource/version/installed-game checks passed.
- **269** native scroll checks passed, including both peer patch orders.
- Resolved Stage Flux, MenuLib and REPOConfig game/Unity/Photon references.
- Checked native RPC payloads, reflection targets and Harmony argument contracts.
- Expanded the audit to cover all **22** MenuLib reflection lookups, including
  the native `MenuPage.isInteractable` **property** used by popup Escape handling.
- Verified REPOConfig 1.3.0 retains `CreateModEntries(REPOPopupPage, ConfigEntryBase[])`
  and arrival-order grouping; Stage Flux's guide-based setting order remains valid.
- REPOConfig's package requires MenuLib 2.6.3, while its DLL retains a compiled
  minimum of 2.6.0. The test checks that the selected library satisfies that
  minimum, rather than assuming upstream metadata strings are identical.
- Live Unity UI, event playthroughs and vanilla-client multiplayer were not tested.

Installed 0.5.2 `Assembly-CSharp.dll` SHA-256:
`98A0FEDCDF70FC47FA49257BF8AAB80955D9B947717D236BCEB9DA6FD44F4D40`.
Version was checked in the PlayerSettings object's serialized strings, separately
from the Steam appmanifest, rather than stale runtime logs.

## Final verification against installed 0.5.4

- Confirmed serialized PlayerSettings version **0.5.4** and Steam public-branch
  build **26893562** after the user updated the game.
- Rebuilt against the updated installed game and Unity assemblies through the
  counted wrapper: **build-249, 0 warnings, 0 errors**.
- **11,160** regression/resource/version/installed-game checks passed with the
  deployed REPOConfig 1.3.0 and MenuLib 2.6.3 build reference.
- **269** native scroll checks passed, including both peer patch orders.
- Existing game/RPC/Harmony contracts, all 22 MenuLib reflection lookups, popup
  interactability and REPOConfig display ordering remained compatible. No new
  gameplay patch, optional-mod reference or client-required RPC was necessary.
- Updated the English/Japanese requirements and existing v5.0.0 changelog entry
  to 0.5.4; kept technical details and dependency version numbers out of those
  player-facing compatibility descriptions.

Installed 0.5.4 `Assembly-CSharp.dll` SHA-256:
`FD720445EA0F5912062E71C9CABC90CDB17D95576112E48A4758BAA29B5E878A`.

## Deployment completed

Updated package and **SF_TEST** Stage Flux DLL/manifest/README/changelog. Updated
SF_TEST's MenuLib and REPOConfig from their official packages and their matching
`mods.yml` dependency/version entries. BepInEx needed no replacement. No game was
running at deployment. All **3** profile configuration files retain their hashes.
Default, other profiles, RoleShuffle and Elite Enemy Variants were not modified.
The final 0.5.4 build-249 deployment replaced only the Stage Flux package/profile
files. It left `mods.yml` and dependency installations unchanged and rechecked
their DLL hashes against the downloaded official packages.

Stage Flux build/package/SF_TEST DLL SHA-256:
`A679ED8D90F1C8FF49F0B195400DF4B16A83307BEBFBEA5A602093B548E895D4`.

MenuLib official/build-reference/SF_TEST DLL SHA-256:
`4CA986D8D341949CF7C56D3E1CDCE5C8EE387690AC4D59AFA5BA14424F8A1F39`.

REPOConfig official/SF_TEST DLL SHA-256:
`575FBFCC9FC146B9AB57E0922E11B134868B56E0E049272549017629317BB1AF`.

Backups are local and Git-ignored:
`output/deploy-backups/latest-20261130-before` and
`output/deploy-backups/latest-20261130-deploy-224752`.
The preceding build-248 package/profile files are also preserved in
`output/deploy-backups/repo-054-20261130-build249`.
Downloaded third-party binaries and decompiled inspection output are not tracked
or bundled with Stage Flux. No release ZIP, Thunderstore upload or public release
was created.

## In-game acceptance checks not performed

Actual popup layering/Escape, configuration Save/Revert/Reset, localized Events
pages, representative events and vanilla-client synchronization still require
in-game acceptance testing.
