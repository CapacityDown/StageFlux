using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace REPOJP.StagePhysicsEvents;

// One instance is selected for the entire shower sequence, never per rock.
internal sealed class RockfallRoom
{
    private readonly RoomVolume _room;
    private readonly List<LevelPoint> _points = new();
    private readonly Collider[] _overlaps = new Collider[32];

    private RockfallRoom(RoomVolume room) { _room = room; }
    internal int Id => _room != null ? _room.GetInstanceID() : 0;
    internal bool Occupied { get; private set; }

    internal static List<RockfallRoom> Collect()
    {
        Dictionary<RoomVolume, RockfallRoom> rooms = new();
        HashSet<int> excluded = new();
        var points = SemiFunc.LevelPointsGetAll();
        if (points == null) return new List<RockfallRoom>();
        foreach (LevelPoint point in points)
        {
            if (!RandomStagePointSelector.IsAllowed(point, 0f, excluded, true) || point.Room == null ||
                (point.Room.Module != null && point.Room.Module.StartRoom)) continue;
            if (!rooms.TryGetValue(point.Room, out RockfallRoom room))
                rooms.Add(point.Room, room = new RockfallRoom(point.Room));
            room._points.Add(point);
        }
        // Shuffle distinct rooms, not LevelPoints: large rooms do not get extra votes.
        List<RockfallRoom> result = new(rooms.Values);
        for (int index = result.Count - 1; index > 0; index--)
        {
            int other = Random.Range(0, index + 1);
            (result[index], result[other]) = (result[other], result[index]);
        }
        // Stable partition preserves random order within both groups. Every occupied
        // room is attempted before unoccupied rooms, even when its first point fails.
        HashSet<RoomVolume> occupied = new();
        foreach (PlayerAvatar player in SemiFunc.PlayerGetList())
        {
            if (!PlayerAvatarState.IsLiving(player) || RoleShuffleCompatibility.IsTricksterDecoy(player) ||
                StagePhysicsEffectCarrierUtility.IsInternalCarrier(player)) continue;
            // Current position takes precedence over the native periodic room list,
            // which can briefly still contain the room a player just left.
            bool located = false;
            foreach (RockfallRoom room in result)
                if (room.Contains(player.transform.position + Vector3.up * 0.25f))
                { occupied.Add(room._room); located = true; }
            if (!located && player.RoomVolumeCheck != null && player.RoomVolumeCheck.CurrentRooms != null)
                foreach (RoomVolume room in player.RoomVolumeCheck.CurrentRooms)
                    if (room != null) occupied.Add(room);
        }
        foreach (RockfallRoom room in result)
            room.Occupied = occupied.Contains(room._room);
        return SunstoneEventPolicy.OccupiedFirst(result, room => room.Occupied);
    }

    internal bool TryGetFloor(out Vector3 floor)
    {
        floor = default;
        if (_room == null || !_room.gameObject.activeInHierarchy || _points.Count == 0) return false;
        LevelPoint point = _points[Random.Range(0, _points.Count)];
        if (point == null || point.Room != _room || !point.gameObject.activeInHierarchy) return false;
        if (!NavMesh.SamplePosition(point.transform.position, out NavMeshHit seed, 1f, NavMesh.AllAreas)) return false;
        Vector2 offset = Random.insideUnitCircle * 3f;
        Vector3 requested = seed.position + new Vector3(offset.x, 0f, offset.y);
        if (!NavMesh.SamplePosition(requested, out NavMeshHit hit, 1f, NavMesh.AllAreas) ||
            NavMesh.Raycast(seed.position, hit.position, out _, NavMesh.AllAreas)) return false;
        if (!Physics.Raycast(hit.position + Vector3.up * 1.5f, Vector3.down, out RaycastHit ground,
            4f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) || ground.normal.y < 0.65f) return false;
        floor = ground.point + ground.normal * 0.12f;
        return Contains(floor + Vector3.up * 0.2f);
    }

    internal bool Contains(Vector3 position)
    {
        if (_room == null || !_room.gameObject.activeInHierarchy) return false;
        int count = Physics.OverlapSphereNonAlloc(position, 0.01f, _overlaps,
            LayerMask.GetMask("RoomVolume"), QueryTriggerInteraction.Collide);
        if (count == _overlaps.Length) return false; // Unknown overlaps must not bypass room boundaries.
        bool selectedRoom = false;
        for (int index = 0; index < count; index++)
        {
            RoomVolume room = _overlaps[index].GetComponentInParent<RoomVolume>();
            if (room == null) continue;
            if (room.Truck || room.Extraction || (room.Module != null && room.Module.StartRoom)) return false;
            if (room == _room) selectedRoom = true;
        }
        return selectedRoom;
    }
}
