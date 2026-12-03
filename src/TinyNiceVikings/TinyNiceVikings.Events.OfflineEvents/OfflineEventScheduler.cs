using System;
using Microsoft.Xna.Framework;
using TinyNiceVikings.Events.CurrentEvent;
using TinyNiceVikings.Game.EnemyAttacks;
using TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles;
using TinyNiceVikings.Game.World.Data;
using TinyNiceVikings.Game.World.Ocean;
using TinyNiceVikings.Game.World.Weather;

namespace TinyNiceVikings.Events.OfflineEvents;

internal class OfflineEventScheduler
{
	public void SetUpOnlineEvent()
	{
	}

	public void SetUpOffLineEvents(ref EventHolder eventcontainer)
	{
		if (Game1.timemanager.IsCurrentlyUsingServerTime)
		{
		}
		eventcontainer = new EventHolder();
		EventEnvironment eventEnvironment = new EventEnvironment();
		eventEnvironment.SetUp(Vector3.One, Vector3.One, Vector3.One, Vector3.One, DistantMountainType.RedEndMountains, TreeLineType.RedTreesTreeLine, ClosestIslandType.RedEndCliffs, VillageLineType.BlackSilhouetteLine, GameSkyType.RedSky, GameCloudType.None, OceanType.EV_RedBlue, WEATHERTYPE.None);
		Event_WaveManagerConstructionData monsterRush = new Event_WaveManagerConstructionData(new EnemyProjectileType[1] { EnemyProjectileType.None }, new int[1], 3f, 4f, _UseRandomWeightForRandom_NotCyclic: true, new ENEMY_VEHICLE_TYPE[1] { ENEMY_VEHICLE_TYPE.EV_ENEMY_VEHICLE_FIREBONEDRAGON }, 3f, 5f, 1);
		eventcontainer.SetUp(default(DateTime), EventType.WaveBasedMonsterRush, eventEnvironment, monsterRush, "EVENT", default(DateTime));
	}
}
