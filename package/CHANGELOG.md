## v5.0.0
- Updated for R.E.P.O. v0.5.4.
- Updated the menu and configuration dependencies.
- Made Rockfall available on every map, prioritizing rooms with players and concentrating heavier rock showers in one room each wave.
- Fixed Door Chaos failing to close doors.
- Added a Roles-style Events menu with event descriptions, host-controlled event toggles, and selection presets.
- Matched the Events menu appearance to Roles and added translations that follow the game's language setting.
- Added Overview, host-configured Details, and configuration-based Draw eligibility views.
- Organized REPOConfig settings to match the Event Guide and clarified setting descriptions.
- Added three custom event preset slots with overwrite confirmation.
- Added a HUD editor, display refresh, and local problem reports with a link to GitHub Issues.
- Placed the Events button below Roles when RoleShuffle is installed.
- Added Restoration, Battery Drain, Heavy Cargo, and Butterfingers.
- Added Enemy Blindness, Enemy Armor, and Enemy Vulnerability.
- Added Supply Drop, Player Swap, and Shared Pain.
- Added Recharge Cloud, Rockfall, and Arcane Burst.
- Expanded Dangerous Valuables with snake cans and dynamite towers.
- Added Human Gun, Human Adventure Cable, and Recharge Orb to Supply Drop.
- Added a Pony option to Enemy Wave on supported stages.
- Added settings and dedicated HUD icons for the new events.
- Updated event combinations and the English and Japanese guides.

## v4.2.6
- Improved compatibility with RoleShuffle.
- Improved compatibility with Elite Enemy Variants.
- Prevented countdown announcements from skipping numbers.
- Prevented Stage Flux announcements from overlapping other supported mod announcements.
- Simplified the README and changelog for players.

## v4.2.5
- Added compatibility with RoleShuffle.
- Added compatibility with Elite Enemy Variants.
- Improved compatibility with other mods that add announcements or temporary stage objects.

## v4.2.4
- Money bags created during Value Surge or Value Crash now keep the value they had when created.
- Fixed `StageActivationChancePercent` returning to 20 instead of 50 when settings were reset.
- Changed the default stage activation chance to 50% while preserving custom settings.
- Improved event target selection when some target categories are disabled.
- Improved compatibility with revival effects from other mods.

## v4.2.3
- Fixed Enemy Hunt and Levitation not working correctly.
- Delayed the stage-start `Effects` announcement by one second.
- Fixed Levitation for players without the mod.
- Made non-persistent modes begin each stage with a full interval.
- Changed the default minimum player distance for event spawns to 3 meters.
- Changed every event's default chance to 6% while preserving custom settings.
- Fixed Feather moving affected players unexpectedly.

## v4.2.2
- Changed event names in the Japanese event catalog to their in-game English names.
- Standardized wording and formatting in the English and Japanese README sections.

## v4.2.1
- Replaced the event catalog images with readable tables.

## v4.2.0
- Renamed the mod to Stage Flux while preserving existing settings.
- Added 27 configurable events.
- Added events for enemies, players, doors, valuables, stage hazards, and prices.
- Added separate start and end countdown settings.
- Added separate targeting for Cosmetic Boxes.
- Added individual valuable-protection settings for dangerous events.
- Added a setting that controls whether enemies react to Stage Flux announcements.
- Added controls for dangerous event combinations.
- Improved event cleanup and reduced brief slowdowns during large events.
- Reorganized settings for easier navigation while preserving existing values.
- Fixed jumping problems caused by Feather and other player effects.
- Fixed Spider Scare and Traffic Shock sometimes missing players without the mod.
- Fixed Value Surge and Value Crash restoring damage received during the event.
- Removed Music Override, Object Shuffle, and Trap Frenzy.

## v4.1.0
- Added stage-wide Battery, Heal, Indestructible, Roll, and Void effects.
- Removed Boost and added support for multiple simultaneous effects.
- Added AllMode and FixedPerExtraction.
- Added settings for countdowns, timing, simultaneous effect limits, recovery values, and protection delays.
- Improved multiplayer behavior, the HUD, and chat announcements.
- Improved compatibility with DroneToOrbItem.
- Changed the default effect settings.

## v4.0.0
- First Release
