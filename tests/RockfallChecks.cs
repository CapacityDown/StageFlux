using Mono.Cecil;
using REPOJP.StagePhysicsEvents;

internal static class RockfallChecks
{
    internal static void Run(string root, string gamePath, Action<bool, string> check)
    {
        check(SunstoneEventPolicy.RockResourcePath == "items/hazard items/rock slide rock", "Rockfall uses the audited global Resources entry");
        foreach (float invalid in new[] { float.NaN, float.NegativeInfinity, float.PositiveInfinity, -1f, 0f })
            check(!SunstoneEventPolicy.TryRockSpawnHeight(invalid, 5f, out _), "Invalid rock radius rejected");
        foreach (float invalid in new[] { float.NaN, float.NegativeInfinity, float.PositiveInfinity, -1f, 0f, 0.49f })
            check(!SunstoneEventPolicy.TryRockSpawnHeight(0.5f, invalid, out _), "Insufficient or invalid fall space rejected");
        check(!SunstoneEventPolicy.TryRockSpawnHeight(6f, 10f, out _), "Oversized rock cannot exceed spawn height limit");
        for (int radiusIndex = 1; radiusIndex <= 50; radiusIndex++)
        for (int riseIndex = 0; riseIndex <= 80; riseIndex++)
        {
            float radius = radiusIndex * 0.1f, rise = riseIndex * 0.1f;
            bool allowed = SunstoneEventPolicy.TryRockSpawnHeight(radius, rise, out float height);
            float start = radius + SunstoneEventPolicy.RockSpawnMargin;
            bool expected = Math.Min(rise, SunstoneEventPolicy.RockMaximumHeight - start) >= SunstoneEventPolicy.RockMinimumFall;
            check(allowed == expected, "Indoor/outdoor headroom selection matches available swept space");
            if (allowed)
                check(height <= SunstoneEventPolicy.RockMaximumHeight + 0.0001f &&
                    height - start >= SunstoneEventPolicy.RockMinimumFall - 0.0001f && height <= start + rise + 0.0001f,
                    "Rock stays under ceiling and above floor with minimum falling clearance");
            else check(height == 0f, "Rejected placement never returns a usable height");
        }

        string source = File.ReadAllText(Path.Combine(root, "SunstoneEventAdapter.cs"));
        string resolver = File.ReadAllText(Path.Combine(root, "VanillaSpawnEffectResolver.cs"));
        string placement = File.ReadAllText(Path.Combine(root, "RockfallPlacement.cs"));
        string menu = File.ReadAllText(Path.Combine(root, "EventMenuState.cs"));
        string roomSource = File.ReadAllText(Path.Combine(root, "RockfallRoom.cs"));
        check(!menu.Contains("Requires rockslide terrain."), "Current guide no longer reports the removed map restriction");
        check(!source.Contains("RockslideSources") && !source.Contains("RockSlideRPC") && !source.Contains("FindObjectsByType<RockSlide>"),
            "No scene-owned rockslide or map restriction remains");
        check(resolver.Contains("StageEffect.Rockfall => TryResolveRock") &&
            resolver.Contains("Resources.Load<GameObject>(SunstoneEventPolicy.RockResourcePath)"), "Availability resolves a globally loadable native rock");
        check(source.Contains("FarEnough(floor, minimumDistance)") && source.Contains("FarEnough(position, minimumDistance)"),
            "Both landing region and actual spawn retain configured minimum player distance");
        check(source.Contains("baseRadius * Mathf.Max(1f, size)"), "Placement covers stock size before the launch RPC and sampled size afterwards");
        check(placement.Contains("maximumRise, mask, QueryTriggerInteraction.Ignore") && placement.Contains("Physics.SphereCast") &&
            placement.Contains("Physics.CheckSphere(start") && placement.Contains("Physics.CheckSphere(position"), "Solid-volume sweep and overlap checks protect floor, wall and ceiling clearance");
        check(placement.Contains("sharedMesh.bounds") && placement.Contains("worldToLocalMatrix") && !placement.Contains("collider.bounds"),
            "Prefab geometry does not rely on empty runtime collider bounds");
        check(source.Contains("attempt < 16") && source.Contains("SunstoneEventPolicy.WaveCapacity") &&
            source.Contains("count && Valid(generation)") && source.Contains("used.Add((position, radius))"),
            "Bounded attempts, event cancellation, occupancy and configured counts retained");
        check(source.Contains("if (source.Effect != StageEffect.Rockfall)"), "Rocks retain native physical interaction");
        check(source.Contains("Rockfall wave created") && source.Contains("no clear overhead position"), "Placement failures are diagnosable without repeated warnings");
        check(roomSource.Contains("Dictionary<RoomVolume, RockfallRoom>") && roomSource.Contains("List<RockfallRoom> result = new(rooms.Values)") &&
            roomSource.Contains("Random.Range(0, index + 1)"), "Rooms are randomized without weighting by their point count");
        check(roomSource.Contains("RandomStagePointSelector.IsAllowed") && roomSource.Contains("point.Room.Module.StartRoom") &&
            roomSource.Contains("room.Truck || room.Extraction"), "Truck, extraction and start rooms remain excluded");
        check(roomSource.Contains("NavMesh.Raycast(seed.position") && roomSource.Contains("Contains(floor +") &&
            source.Contains("!room.Contains(position)"), "Floor and overhead spawn remain in the selected room without crossing a navmesh wall");
        check(source.Contains("selected = candidate; created++; break;") && source.Contains("TrySpawnRock(prefab, radius, selected, used"),
            "Successful first rock locks every later shower to one room");
        check(source.Contains("while (Valid(generation) && Time.time < due)") && source.Contains("Time.time >= deadline") &&
            source.Contains("capacitySkipped++") && source.Contains("source.Effect == StageEffect.Rockfall && source.Object != null"),
            "Room sequence checks cancellation, interval deadline and active limit per rock");
        check(placement.Contains("while (!room.Contains(position))") && placement.Contains("height -= 0.25f"),
            "Outdoor spawns lower to the selected room volume without bypassing clearance");
        check(SunstoneEventPolicy.RockShowersMin == 1 && SunstoneEventPolicy.RockShowersMax == 3 &&
            SunstoneEventPolicy.RockShowerDuration == 3f, "Native shower count and fall duration retained");
        check(roomSource.Contains("PlayerAvatarState.IsLiving") && roomSource.Contains("IsTricksterDecoy") &&
            roomSource.Contains("IsInternalCarrier(player)") && roomSource.Contains("!located && player.RoomVolumeCheck"),
            "Occupied priority uses living real players and current geometry before the native room-list fallback");
        check(roomSource.Contains("SunstoneEventPolicy.OccupiedFirst(result, room => room.Occupied)"),
            "Production room collection uses tested stable occupied-first ordering");
        for (int mask = 0; mask < 256; mask++)
        for (int rotation = 0; rotation < 8; rotation++)
        {
            var rooms = Enumerable.Range(0, 8).Select(index => (index + rotation) % 8).ToList();
            bool IsOccupied(int room) => (mask & (1 << room)) != 0;
            var ordered = SunstoneEventPolicy.OccupiedFirst(rooms, IsOccupied);
            check(ordered.SequenceEqual(rooms.Where(IsOccupied).Concat(rooms.Where(room => !IsOccupied(room)))),
                "Occupied rooms precede every fallback room while preserving randomized order without duplicates");
        }
        check(SunstoneEventPolicy.RockDefaultCountMin == 8 && SunstoneEventPolicy.RockDefaultCountMax == 16 &&
            SunstoneEventPolicy.RockMaximumActive == 60, "Rock count and capacity defaults doubled");
        check(SunstoneEventPolicy.MigrateRockDefaults(14, 4, 8, 30) == (8, 16, 60), "Previous default profile migrates once");
        check(SunstoneEventPolicy.MigrateRockDefaults(14, 8, 16, 60) == (8, 16, 60), "Fresh defaults are not doubled again");
        check(SunstoneEventPolicy.MigrateRockDefaults(15, 4, 8, 30) == (4, 8, 30), "Explicit values selected after migration remain unchanged");
        check(SunstoneEventPolicy.MigrateRockDefaults(14, 5, 12, 20) == (5, 12, 20), "Custom count and safety cap preserved");
        check(SunstoneEventPolicy.MigrateRockDefaults(14, 4, 8, 20) == (8, 16, 20), "Custom cap remains even when counts migrate");
        for (int active = 0; active <= 65; active++)
        {
            check(SunstoneEventPolicy.WaveCapacity(1, 60, active, SunstoneEventPolicy.RockMaximumActive) == (active < 60 ? 1 : 0),
                "Rock capacity check uses the new limit without overflow");
            check(SunstoneEventPolicy.WaveCapacity(1, 60, active) == (active < 30 ? 1 : 0),
                "Other Sunstone events retain their old hard cap");
        }
        for (int interval = 1; interval <= 300; interval++)
        for (int showers = 1; showers <= 3; showers++)
        for (int gap = 2; gap <= 4; gap++)
        {
            float scale = SunstoneEventPolicy.RockSequenceScale(showers, gap, gap, interval);
            float span = 3f + (showers - 1) * gap;
            check(scale > 0f && scale <= 1f && span * scale <= interval - 0.099f,
                "Every native-sized sequence fits before the next configurable room interval");
        }

        using var game = ModuleDefinition.ReadModule(gamePath);
        using var mod = ModuleDefinition.ReadModule(Path.Combine(root, "bin/Release/netstandard2.1/StagePhysicsEvents.dll"));
        var rock = game.GetTypes().Single(type => type.Name == "RockSlideRock");
        var launch = rock.Methods.Single(method => method.Name == "LaunchRPC");
        check(launch.CustomAttributes.Any(attribute => attribute.AttributeType.FullName == "Photon.Pun.PunRPC") &&
            launch.Parameters.Select(parameter => parameter.ParameterType.FullName).SequenceEqual(new[] { "UnityEngine.Vector3", "System.Single", "Photon.Pun.PhotonMessageInfo" }),
            "Rock launch is an existing vanilla RPC with the expected payload");
        check(launch.Body.Instructions.Any(instruction => instruction.Operand is MethodReference call && call.Name == "MasterOnlyRPC"),
            "Rock launch remains host-authorized");
        check(launch.Body.Instructions.Any(instruction => instruction.Operand is MethodReference call &&
            call.DeclaringType.Name == "Sound" && call.Name == "Play"), "Native launch RPC plays stock rock audio on every peer");
        var rockUpdate = rock.Methods.Single(method => method.Name == "Update");
        var rockUpdateCalls = rockUpdate.Body.Instructions.Select(instruction => instruction.Operand).OfType<MethodReference>().ToArray();
        check(rockUpdateCalls.Any(call => call.Name == "LoopSoundLogic") && rockUpdateCalls.Any(call => call.Name == "SlideParticlesLogic"),
            "Native rock update retains rolling audio and dust effects for vanilla peers");
        var spawn = mod.GetTypes().Single(type => type.Name == "SunstoneEventAdapter").Methods.Single(method => method.Name == "TrySpawnRock");
        var calls = spawn.Body.Instructions.Select(instruction => instruction.Operand).OfType<MethodReference>().ToArray();
        check(calls.Any(call => call.DeclaringType.FullName == "Photon.Pun.PhotonNetwork" && call.Name == "Instantiate") &&
            calls.Any(call => call.DeclaringType.FullName == "Photon.Pun.PhotonView" && call.Name == "RPC") &&
            calls.Any(call => call.DeclaringType.FullName == "RockSlideRock" && call.Name == "Launch"),
            "Compiled code retains vanilla multiplayer instantiate/launch and singleplayer launch paths");
    }
}
