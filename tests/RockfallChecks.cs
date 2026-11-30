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
        check(source.Contains("attempt < 12") && source.Contains("SunstoneEventPolicy.WaveCapacity") &&
            source.Contains("count && Valid(generation)") && source.Contains("used.Add((position, radius))"),
            "Bounded attempts, event cancellation, occupancy and configured counts retained");
        check(source.Contains("if (source.Effect != StageEffect.Rockfall)"), "Rocks retain native physical interaction");
        check(source.Contains("Rockfall wave created") && source.Contains("no clear overhead position"), "Placement failures are diagnosable without repeated warnings");

        using var game = ModuleDefinition.ReadModule(gamePath);
        using var mod = ModuleDefinition.ReadModule(Path.Combine(root, "bin/Release/netstandard2.1/StagePhysicsEvents.dll"));
        var rock = game.GetTypes().Single(type => type.Name == "RockSlideRock");
        var launch = rock.Methods.Single(method => method.Name == "LaunchRPC");
        check(launch.CustomAttributes.Any(attribute => attribute.AttributeType.FullName == "Photon.Pun.PunRPC") &&
            launch.Parameters.Select(parameter => parameter.ParameterType.FullName).SequenceEqual(new[] { "UnityEngine.Vector3", "System.Single", "Photon.Pun.PhotonMessageInfo" }),
            "Rock launch is an existing vanilla RPC with the expected payload");
        check(launch.Body.Instructions.Any(instruction => instruction.Operand is MethodReference call && call.Name == "MasterOnlyRPC"),
            "Rock launch remains host-authorized");
        var spawn = mod.GetTypes().Single(type => type.Name == "SunstoneEventAdapter").Methods.Single(method => method.Name == "TrySpawnRock");
        var calls = spawn.Body.Instructions.Select(instruction => instruction.Operand).OfType<MethodReference>().ToArray();
        check(calls.Any(call => call.DeclaringType.FullName == "Photon.Pun.PhotonNetwork" && call.Name == "Instantiate") &&
            calls.Any(call => call.DeclaringType.FullName == "Photon.Pun.PhotonView" && call.Name == "RPC") &&
            calls.Any(call => call.DeclaringType.FullName == "RockSlideRock" && call.Name == "Launch"),
            "Compiled code retains vanilla multiplayer instantiate/launch and singleplayer launch paths");
    }
}
