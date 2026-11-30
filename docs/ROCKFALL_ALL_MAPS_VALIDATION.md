# Rockfall all-map support and Arcane Burst audit

Date: 2026-12-01. Stage Flux 5.0.0, build-251. Installed game: R.E.P.O. 0.5.4.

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
