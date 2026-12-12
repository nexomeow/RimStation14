using System.Collections.Generic;
using Verse;
using RimWorld;

namespace RimStation.ScenParts
{
    public class GenStep_RS_NukiesMap : GenStep
    {
        public PrefabDef prefab;
        public PrefabDef shuttlePrefab;

        public override int SeedPart => 123456789;

        public override void Generate(Map map, GenStepParams parms)
        {
            if (prefab == null) return;

            var root = map.Center - new IntVec3(prefab.size.x / 2, 0, prefab.size.z / 2);

            PrefabUtility.SpawnPrefab(prefab, map, root, Rot4.North);

            var shuttle = shuttlePrefab;
            var shuttleRoot = root + new IntVec3(-19, 0, 4);
            if (shuttle != null)
            {
                PrefabUtility.SpawnPrefab(shuttle, map, shuttleRoot, Rot4.North);
            }

            var stationStart = root + new IntVec3(42, 0, 18);

            MapGenerator.PlayerStartSpot = stationStart;

            ClaimWholeMapForPlayer(map);
        }

        public static void ClaimWholeMapForPlayer(Map map)
        {
            if (map == null || Faction.OfPlayer == null) return;

            var playerFaction = Faction.OfPlayer;

            var allThings = new List<Thing>(map.listerThings.AllThings);
            foreach (var thing in allThings)
            {
                if (thing != null && !thing.Destroyed && thing.def.CanHaveFaction && thing.Faction == null)
                {
                    thing.SetFaction(playerFaction);
                }
            }

            var prevEnabled = map.regionAndRoomUpdater.Enabled;
            map.regionAndRoomUpdater.Enabled = true;
            map.regionAndRoomUpdater.RebuildAllRegionsAndRooms();

            map.regionAndRoomUpdater.Enabled = prevEnabled;

            LongEventHandler.ExecuteWhenFinished(() =>
            {
                if (map == null || map.fogGrid == null) return;

                map.fogGrid.ClearAllFog();
                map.mapDrawer.WholeMapChanged(MapMeshFlagDefOf.FogOfWar);
            });
        }
    }
}
