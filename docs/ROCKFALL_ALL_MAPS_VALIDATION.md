# Rockfall all-map support and Arcane Burst audit

Date: 2026-12-01. Stage Flux 5.0.0, build-251. Installed game: R.E.P.O. 0.5.4.

The build-251 record below describes the initial all-map implementation. The
build-252 follow-up at the end supersedes its stage-wide distribution and retry count.

## Rockfall

- Availability now resolves the global native resource
  `items/hazard items/rock slide rock`, not a scene-owned `RockSlide`.
  The installed game's ResourceManager entry and prefab were inspected offline.
  The prefab has `RockSlideRock`, `PhysGrabObject`, `Rigidbody` and `PhotonView`.
- Every playable map can use this resource. Scene-specific rockslide sources
  and warning RPCs are no longer required. Natural rockslides are untouched.
- Placement samples navigable floor positions and measures the prefab's solid
  collider geometry. An enclosing sphere covers arbitrary launch rotation,
  stock size before launch, and the selected native launch size.
- Floor overlap, the entire upward swept volume, final overhead overlap and
  previously placed rocks are checked. Trigger colliders are ignored. The
  drop center is at most 6 m above the sampled floor, with 0.15 m clearance and
  at least 0.5 m of free falling travel. Low or obstructed locations are skipped.
- Both the floor point and actual spawn must satisfy the configured minimum
  distance from living players. The general point selector's distance relaxation
  cannot bypass these final checks. This does not prevent later rock/player contact.
- There are at most 12 position attempts per requested rock. Existing per-wave
  counts, intervals, active limits, event generation checks and cleanup remain.
  Fewer rocks can spawn when valid space is scarce.
- Multiplayer uses vanilla instantiation and master-authorized `LaunchRPC`;
  singleplayer uses native `Launch`. No custom participant RPC or new dependency.
  Native rock damage, physics and lifetime remain; only event-created rocks
  are tracked for event cleanup. Internal carrier exclusion is retained.
- The guide and all 21 translations now describe all-map behavior. Obsolete
  map eligibility text is no longer emitted; its catalog entry remains so
  descriptions received from older hosts can still be translated.
- Embedded Noto subsets were regenerated from the existing licensed sources
  to cover the new translations. Japanese's existing font bundle is unchanged.

## Arcane Burst: inspection only

The available player log confirms native wizard-crystal resource resolution and
repeated Arcane Burst event starts/ends, without an Arcane-specific failure.
This is evidence of selection/startup, not proof that a target received Roll.
The existing log does not report per-burst target counts or effect application.

The source uses the native crystal's 3 m effect radius. In the inspected SF_TEST
settings its minimum player spawn distance is also 3 m, so a stationary player
will normally be outside the effect when it activates 0.3 seconds after spawning.
Other eligible objects within the burst radius can be affected. Existing Roll,
target settings, internal carriers and decoys are filtered. Multiplayer sends
the native crystal-effect RPC and singleplayer initializes the native affect.

No Arcane Burst behavior or profile settings were changed for this audit.
Actual Roll application and vanilla-participant visuals require live testing.

## Verification

- Release rebuild: 0 warnings, 0 errors.
- 19,305 offline regression checks passed, including placement arithmetic,
  resource resolution, bounded retries, distance checks, generation checks,
  guide eligibility and compiled native launch paths.
- 269 native menu scroll checks passed.
- 3,570 catalog entries across 21 languages passed key, placeholder and font
  checks. Both embedded Japanese font faces cover the translated text.
- Game assembly SHA-256:
  `FD720445EA0F5912062E71C9CABC90CDB17D95576112E48A4758BAA29B5E878A`.
- Build DLL SHA-256:
  `5A784414812374F938AB896D46C00F3701789F97876D6F3DCE2EB41D4F43255F`.
- The same DLL was copied into `package` and the SF_TEST profile after confirming
  the game was stopped. All three SHA-256 hashes match. Replaced files were
  backed up locally and all three profile configuration files retained their hashes.

Live acceptance still needed: Rockfall in a non-desert indoor map, low ceilings,
open terrain, natural rockslide maps, event stop/scene change, and a vanilla guest.
Offline checks do not establish live success on every map or third-party map.

## Build-252: one room per interval

The subsequent user log showed successful creation of 6/6, 7/7, 7/7, 8/8 and
7/7 rocks: the reported scarcity was not a failed-placement count in that run.
The user requested one random room every 10 seconds, with a native-sized sequence.

- The inspected native `RockSlide` defaults are 4-8 rocks per shower, 1-3 showers
  per sequence, 3 seconds per shower, and 2-4 seconds between shower starts.
  Stage Flux now uses those count/cadence baselines. Existing count settings
  control rocks per shower; existing interval settings retain default 10 seconds.
- Distinct eligible `RoomVolume` instances are shuffled once per sequence.
  LevelPoint density does not weight the initial room order. Rooms without a
  valid first spawn can be skipped before choosing a room. The first successful
  spawn locks every remaining shower to that room. No fallback spills into other rooms.
- Floor positions are sampled around that room's LevelPoints, with NavMesh path
  and native RoomVolume overlap checks. Both floor and spawn are checked inside
  the chosen room; truck, start and extraction areas remain excluded.
- Outdoor room volumes can be lower than the 6 m spawn cap. A free overhead
  position is lowered in 0.25 m increments until its center is inside the chosen
  room, retaining minimum fall distance, swept-volume and final overlap checks.
- There are 16 bounded position attempts per rock. Failed room searches and
  every successful spawn yield a frame. Timing is compressed when needed to
  finish before the next configured interval. No overdue sequence survives the
  interval deadline or event-generation cancellation.
- Active capacity is checked before each rock, not only at the start of the
  sequence. Existing maximum 30 remains. Space and capacity can reduce the total.
  Position reservations reset per shower, while live geometry is always rechecked.
- Diagnostic wave logs include requested/created rocks, shower count, selected
  room ID and active-cap skips. No UI, RPC or optional-MOD changes were added.
- Release: 0 warnings, 0 errors. Offline regression: 22,018 checks passed;
  native scroll harness: 269 passed; 21-language catalog/font checks passed.
- Build DLL SHA-256:
  `8A8B7E63F37EC1C420EC6456BDB35ECC2BEACFBE579A8DFA75B0ED14AFA2248F`.
- Package and SF_TEST deployment were updated after confirming the game was
  stopped. Build/package/deployed DLL hashes match. Replaced files were backed
  up locally; all three profile configuration files retained their hashes.

Live acceptance remains: count/cadence in a single room, subsequent room redraw,
low-ceiling/outdoor volumes, safety distance, stop during a shower, active-cap
saturation, and vanilla-client observation. Native defaults are code-level
baselines; this does not claim identical map-specific prefab overrides.

## Build-253: occupied-room priority, doubled quantity, shared presentation only

- Each cycle still shuffles distinct eligible rooms once. A stable partition
  now puts rooms containing living, non-decoy, non-carrier players first.
  Current room-volume overlaps take precedence over the periodic native room
  list; the latter is only a fallback when a current eligible room cannot be
  located. Room tracking is read-only. Failed placement can fall back to another
  occupied room, then to the randomized empty-room group. After the first rock,
  the sequence remains locked to the selected room.
- Default rocks per shower are now 8-16, with 1-3 showers: requested total 8-48.
  Rockfall's active default and allowable maximum both increase from 30 to 60.
  Other Sunstone events retain their maximum 30. Per-rock capacity, distance,
  room containment, deadline and generation checks remain in place.
- Config revision 15 migrates exactly the previous 4/8 count pair to 8/16 and
  active value 30 to 60. Different custom values are preserved. Fresh defaults
  are not doubled again, and explicit values after revision 15 remain unchanged.
  The hidden revision is not a visible REPOConfig setting. No profile files were
  edited manually; migration runs through the normal configuration load.
- The native `RockSlide` warning calls `triggerSound.Play`, distance camera shake
  and impact shake, then starts native rock spawning on the host. The installed
  Resources catalog has the global Rock Slide Rock, but no independently loadable
  Rock Slide Hazard resource. The hazard is contained within map/module content.
  No safe common vanilla RPC was identified for replaying that exact warning
  on arbitrary maps without introducing unrelated scene content or client code.
- The user explicitly chose presentation supported in common for all players.
  Therefore no host-only/modded-client warning path, new client RPC, dummy module,
  natural-rockslide trigger, pre-fall warning sound or camera shake was added.
  Standard rock instantiation and LaunchRPC remain: native launch audio plays
  on every peer; the native update continues rolling audio and dust particles.
  Native impact and break behavior are not replaced. This is preservation and
  verification of the shared native presentation, not a claim of newly added
  pre-fall effects.
- Release: 0 warnings, 0 errors. Offline regression: 24,211 checks, including
  occupied-first ordering combinations, migration idempotence/custom values,
  separate rock/other-event capacity limits and native sound/particle call paths.
  Native scroll harness: 269 checks. All 21 catalogs and bundled glyph checks pass.
- Build DLL SHA-256:
  `B4D06176EF498E55DDB8EE063687834D4EDF4B5C53066F4B2266FE64FAC59CC6`.
- Package and SF_TEST were updated with the game stopped. Build/package/deploy
  hashes match; replaced files were backed up, and all three configuration
  files were unchanged during deployment. Revision-15 migration is deferred
  to the next normal game/plugin startup.

Live acceptance remains: player room changes, multiple occupied rooms, no safe
occupied-room placement, death/spectator exclusion, 60-rock cap, configuration
migration after restart, and vanilla-client particle/audio observation.
