using TinyNiceVikings.Game.EnemyAttacks;
using TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles;
using TinyNiceVikings.Game.EnemyAttacks.WaveController;
using TinyNiceVikings.Game.World.Data;
using TinyNiceVikings.TownMenu.RoutePicker;
using TinyNiceVikings.TownMenu.World;

namespace TinyNiceVikings.WorldLayout;

internal class EnemyProjectilesWaveData
{
	internal static EnemyProjectileType CurrentPorjectileType = EnemyProjectileType.None;

	internal static bool NewTownSpawned;

	internal static TownName currenttown;

	internal static WaveManagerConstructionData[] waveManagerConstructionData;

	internal static void InitializeEnemyProjectilesWaveData()
	{
		NewTownSpawned = true;
		switch (RouteSelectionManager.currentlyselectedRoute)
		{
		case Route.SinglePlayerGame:
			CurrentPorjectileType = EnemyProjectileType.Rock;
			currenttown = TownName.England1;
			break;
		case Route.DailyCI:
			CurrentPorjectileType = EnemyProjectileType.Fireball;
			currenttown = TownName.France1;
			break;
		case Route.Mission02:
			CurrentPorjectileType = EnemyProjectileType.Cow;
			currenttown = TownName.Scotland1;
			break;
		}
		currenttown = (TownName)RouteSelectionManager.GetIndexForTown();
	}

	internal static WaveManagerConstructionData getThisWaveData(TownName townname)
	{
		if (EnemyProjectilesWaveData.waveManagerConstructionData == null)
		{
			EnemyProjectilesWaveData.waveManagerConstructionData = new WaveManagerConstructionData[25];
		}
		if (townname == (TownName)(-1))
		{
			townname = TownName.England1;
		}
		bool flag = false;
		WaveManagerConstructionData wavetocopy = null;
		switch (townname)
		{
		case TownName.England1:
			if (EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] == null)
			{
				EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] = new WaveManagerConstructionData(new EnemyProjectileType[1] { EnemyProjectileType.Barrel }, new int[1], 3f, 5.5f, _UseRandomWeightForRandom_NotCyclic: true, new ENEMY_VEHICLE_TYPE[1] { ENEMY_VEHICLE_TYPE.NONE }, 4f, 10f, 1);
			}
			break;
		case TownName.England2:
			if (EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] == null)
			{
				EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] = new WaveManagerConstructionData(new EnemyProjectileType[2]
				{
					EnemyProjectileType.Barrel,
					EnemyProjectileType.Rock
				}, new int[2] { 70, 30 }, 2.5f, 4f, _UseRandomWeightForRandom_NotCyclic: true, new ENEMY_VEHICLE_TYPE[1] { ENEMY_VEHICLE_TYPE.NONE }, 4f, 10f, 1);
			}
			break;
		case TownName.England3:
			if (EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] == null)
			{
				EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] = new WaveManagerConstructionData(new EnemyProjectileType[1] { EnemyProjectileType.None }, new int[1], 1f, 2f, _UseRandomWeightForRandom_NotCyclic: true, new ENEMY_VEHICLE_TYPE[1] { ENEMY_VEHICLE_TYPE.ENEMY_VEHICLE_GRIFFIN }, 5f, 10f, 1);
			}
			if (WaveWrapManager.CurrentWave == 1)
			{
				flag = true;
				wavetocopy = new WaveManagerConstructionData(new EnemyProjectileType[2]
				{
					EnemyProjectileType.Frog,
					EnemyProjectileType.Fish
				}, new int[2] { 60, 40 }, 2f, 3.5f, _UseRandomWeightForRandom_NotCyclic: true, new ENEMY_VEHICLE_TYPE[1] { ENEMY_VEHICLE_TYPE.NONE }, 4f, 10f, 1);
			}
			break;
		case TownName.England4:
			if (EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] == null)
			{
				EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] = new WaveManagerConstructionData(new EnemyProjectileType[3]
				{
					EnemyProjectileType.Rock,
					EnemyProjectileType.Chicken,
					EnemyProjectileType.BigBoulder
				}, new int[3] { 85, 5, 10 }, 2.5f, 4.5f, _UseRandomWeightForRandom_NotCyclic: true, new ENEMY_VEHICLE_TYPE[1] { ENEMY_VEHICLE_TYPE.NONE }, 4f, 10f, 1);
			}
			break;
		case TownName.England5:
			if (EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] == null)
			{
				EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] = new WaveManagerConstructionData(new EnemyProjectileType[1] { EnemyProjectileType.BigBoulder }, new int[1], 3f, 4.5f, _UseRandomWeightForRandom_NotCyclic: true, new ENEMY_VEHICLE_TYPE[1] { ENEMY_VEHICLE_TYPE.NONE }, 1f, 4f, 1);
			}
			break;
		case TownName.England6:
			if (EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] == null)
			{
				EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] = new WaveManagerConstructionData(new EnemyProjectileType[4]
				{
					EnemyProjectileType.Fireball,
					EnemyProjectileType.Pumpkin,
					EnemyProjectileType.Chakram,
					EnemyProjectileType.Rock
				}, new int[4] { 20, 5, 25, 50 }, 3f, 5f, _UseRandomWeightForRandom_NotCyclic: true, new ENEMY_VEHICLE_TYPE[1] { ENEMY_VEHICLE_TYPE.NONE }, 1f, 2f, 1);
			}
			break;
		case TownName.England7:
			if (EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] == null)
			{
				EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] = new WaveManagerConstructionData(new EnemyProjectileType[4]
				{
					EnemyProjectileType.Fireball,
					EnemyProjectileType.Cow,
					EnemyProjectileType.Rock,
					EnemyProjectileType.Chicken
				}, new int[4] { 45, 5, 45, 5 }, 3f, 5f, _UseRandomWeightForRandom_NotCyclic: true, new ENEMY_VEHICLE_TYPE[1], 10f, 20f, 1);
			}
			break;
		case TownName.England8:
			if (EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] == null)
			{
				EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] = new WaveManagerConstructionData(new EnemyProjectileType[3]
				{
					EnemyProjectileType.Chakram,
					EnemyProjectileType.Cannon_Ball,
					EnemyProjectileType.BigBoulder
				}, new int[3] { 50, 10, 40 }, 1.5f, 5f, _UseRandomWeightForRandom_NotCyclic: true, new ENEMY_VEHICLE_TYPE[1] { ENEMY_VEHICLE_TYPE.NONE }, 4f, 10f, 1);
			}
			break;
		case TownName.England9:
			if (EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] == null)
			{
				EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] = new WaveManagerConstructionData(new EnemyProjectileType[3]
				{
					EnemyProjectileType.Spike_Ball,
					EnemyProjectileType.Rock,
					EnemyProjectileType.Cow
				}, new int[3] { 20, 75, 5 }, 4f, 7f, _UseRandomWeightForRandom_NotCyclic: true, new ENEMY_VEHICLE_TYPE[1] { ENEMY_VEHICLE_TYPE.ENEMY_VEHICLE_GRIFFIN }, 6f, 8f, 2);
			}
			break;
		case TownName.England10:
			if (EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] == null)
			{
				EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] = new WaveManagerConstructionData(new EnemyProjectileType[3]
				{
					EnemyProjectileType.Spike_Ball,
					EnemyProjectileType.Cannon_Ball,
					EnemyProjectileType.Chicken
				}, new int[3] { 50, 45, 5 }, 5f, 7.5f, _UseRandomWeightForRandom_NotCyclic: true, new ENEMY_VEHICLE_TYPE[1] { ENEMY_VEHICLE_TYPE.ENEMY_VEHICLE_KRAKEN_TENTACLE }, 15f, 20f, 1);
			}
			break;
		case TownName.England11:
			if (EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] == null)
			{
				EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] = new WaveManagerConstructionData(new EnemyProjectileType[3]
				{
					EnemyProjectileType.Fireball,
					EnemyProjectileType.Bomb,
					EnemyProjectileType.Spike_Ball
				}, new int[3] { 40, 10, 50 }, 2.5f, 5f, _UseRandomWeightForRandom_NotCyclic: true, new ENEMY_VEHICLE_TYPE[0], 4f, 10f, 1);
			}
			break;
		case TownName.England12:
			if (EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] == null)
			{
				EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] = new WaveManagerConstructionData(new EnemyProjectileType[1] { EnemyProjectileType.Chicken }, new int[1], 1.5f, 2f, _UseRandomWeightForRandom_NotCyclic: true, new ENEMY_VEHICLE_TYPE[0], 4f, 10f, 1);
			}
			break;
		case TownName.England13:
			if (EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] == null)
			{
				EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] = new WaveManagerConstructionData(new EnemyProjectileType[3]
				{
					EnemyProjectileType.Fireball,
					EnemyProjectileType.Pumpkin,
					EnemyProjectileType.Cannon_Ball
				}, new int[3] { 40, 10, 50 }, 3.5f, 5f, _UseRandomWeightForRandom_NotCyclic: true, new ENEMY_VEHICLE_TYPE[1], 10f, 20f, 1);
			}
			break;
		case TownName.England14:
			if (EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] == null)
			{
				EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] = new WaveManagerConstructionData(new EnemyProjectileType[1] { EnemyProjectileType.None }, new int[1], 1f, 2f, _UseRandomWeightForRandom_NotCyclic: true, new ENEMY_VEHICLE_TYPE[1], 7f, 12f, 3);
			}
			break;
		case TownName.England15:
			if (EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] == null)
			{
				EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] = new WaveManagerConstructionData(new EnemyProjectileType[1] { EnemyProjectileType.Bomb }, new int[1], 5f, 10f, _UseRandomWeightForRandom_NotCyclic: true, new ENEMY_VEHICLE_TYPE[1] { ENEMY_VEHICLE_TYPE.ENEMY_VEHICLE_KRAKEN_TENTACLE }, 8f, 12f, 2);
			}
			if (WaveWrapManager.CurrentWave == 1)
			{
				flag = true;
				wavetocopy = new WaveManagerConstructionData(new EnemyProjectileType[2]
				{
					EnemyProjectileType.Dog,
					EnemyProjectileType.Cat
				}, new int[2] { 50, 50 }, 2.5f, 4f, _UseRandomWeightForRandom_NotCyclic: true, new ENEMY_VEHICLE_TYPE[1] { ENEMY_VEHICLE_TYPE.NONE }, 4f, 10f, 1);
			}
			break;
		case TownName.England16:
			if (EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] == null)
			{
				EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] = new WaveManagerConstructionData(new EnemyProjectileType[1] { EnemyProjectileType.None }, new int[1], 3f, 5f, _UseRandomWeightForRandom_NotCyclic: true, new ENEMY_VEHICLE_TYPE[1] { ENEMY_VEHICLE_TYPE.ENEMY_VEHICLE_GRIFFIN }, 2f, 3f, 5);
			}
			if (WaveWrapManager.CurrentWave == 2)
			{
				flag = true;
				wavetocopy = new WaveManagerConstructionData(new EnemyProjectileType[1] { EnemyProjectileType.GhostWisp }, new int[1], 2f, 3.5f, _UseRandomWeightForRandom_NotCyclic: true, new ENEMY_VEHICLE_TYPE[1] { ENEMY_VEHICLE_TYPE.NONE }, 4f, 10f, 1);
			}
			break;
		case TownName.England17:
			if (EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] == null)
			{
				EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] = new WaveManagerConstructionData(new EnemyProjectileType[3]
				{
					EnemyProjectileType.Meteor,
					EnemyProjectileType.Bee_Hive,
					EnemyProjectileType.Sheep
				}, new int[3] { 40, 40, 20 }, 2.5f, 6f, _UseRandomWeightForRandom_NotCyclic: true, new ENEMY_VEHICLE_TYPE[1] { ENEMY_VEHICLE_TYPE.NONE }, 4f, 10f, 1);
			}
			break;
		case TownName.England18:
			if (EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] == null)
			{
				EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] = new WaveManagerConstructionData(new EnemyProjectileType[1], new int[1], 5f, 8f, _UseRandomWeightForRandom_NotCyclic: true, new ENEMY_VEHICLE_TYPE[1] { ENEMY_VEHICLE_TYPE.ENEMY_VEHICLE_PURPLE_DRAGON }, 3f, 10f, 1);
			}
			break;
		case TownName.England19:
			if (EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] == null)
			{
				EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] = new WaveManagerConstructionData(new EnemyProjectileType[2]
				{
					EnemyProjectileType.Bomb,
					EnemyProjectileType.Meteor
				}, new int[2] { 50, 50 }, 5f, 7f, _UseRandomWeightForRandom_NotCyclic: true, new ENEMY_VEHICLE_TYPE[1] { ENEMY_VEHICLE_TYPE.ENEMY_VEHICLE_PURPLE_DRAGON }, 6f, 15f, 1);
			}
			break;
		case TownName.England20:
			if (EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] == null)
			{
				EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] = new WaveManagerConstructionData(new EnemyProjectileType[2]
				{
					EnemyProjectileType.Flaming_Arrow,
					EnemyProjectileType.Spike_Ball
				}, new int[2] { 80, 20 }, 3.5f, 5f, _UseRandomWeightForRandom_NotCyclic: true, new ENEMY_VEHICLE_TYPE[1] { ENEMY_VEHICLE_TYPE.ENEMY_VEHICLE_UNICORN }, 15f, 25f, 1);
			}
			break;
		case TownName.England21:
			if (EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] == null)
			{
				EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] = new WaveManagerConstructionData(new EnemyProjectileType[2]
				{
					EnemyProjectileType.Flaming_Arrow,
					EnemyProjectileType.Meteor
				}, new int[2] { 50, 50 }, 2f, 6f, _UseRandomWeightForRandom_NotCyclic: true, new ENEMY_VEHICLE_TYPE[1] { ENEMY_VEHICLE_TYPE.ENEMY_VEHICLE_UNICORN }, 15f, 25f, 1);
			}
			break;
		case TownName.England22:
			if (EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] == null)
			{
				EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] = new WaveManagerConstructionData(new EnemyProjectileType[3]
				{
					EnemyProjectileType.Cow,
					EnemyProjectileType.Sheep,
					EnemyProjectileType.Chicken
				}, new int[3] { 10, 45, 45 }, 1.8f, 2.5f, _UseRandomWeightForRandom_NotCyclic: true, new ENEMY_VEHICLE_TYPE[1] { ENEMY_VEHICLE_TYPE.NONE }, 4f, 10f, 1);
			}
			break;
		case TownName.England23:
			if (EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] == null)
			{
				EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] = new WaveManagerConstructionData(new EnemyProjectileType[1] { EnemyProjectileType.Meteor }, new int[1], 4f, 6f, _UseRandomWeightForRandom_NotCyclic: true, new ENEMY_VEHICLE_TYPE[1] { ENEMY_VEHICLE_TYPE.ENEMY_VEHICLE_PURPLE_DRAGON }, 7f, 9f, 1);
			}
			break;
		case TownName.England24:
			if (EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] == null)
			{
				EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] = new WaveManagerConstructionData(new EnemyProjectileType[1], new int[1], 1.5f, 2f, _UseRandomWeightForRandom_NotCyclic: true, new ENEMY_VEHICLE_TYPE[0], 4f, 10f, 1);
			}
			break;
		case TownName.England25:
			if (EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] == null)
			{
				EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] = new WaveManagerConstructionData(new EnemyProjectileType[1], new int[1], 3f, 7f, _UseRandomWeightForRandom_NotCyclic: true, new ENEMY_VEHICLE_TYPE[1] { ENEMY_VEHICLE_TYPE.ENEMY_VEHICLE_KRAKEN_TENTACLE }, 7f, 11f, 2);
			}
			break;
		case TownName.France1:
			if (EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] == null)
			{
				EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] = new WaveManagerConstructionData(new EnemyProjectileType[1], new int[1], 1f, 2f, _UseRandomWeightForRandom_NotCyclic: true, new ENEMY_VEHICLE_TYPE[0], 4f, 10f, 1);
			}
			break;
		case TownName.France2:
			if (EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] == null)
			{
				EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] = new WaveManagerConstructionData(new EnemyProjectileType[1], new int[1], 1f, 2f, _UseRandomWeightForRandom_NotCyclic: true, new ENEMY_VEHICLE_TYPE[0], 4f, 10f, 1);
			}
			break;
		case TownName.France3:
			if (EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] == null)
			{
				EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] = new WaveManagerConstructionData(new EnemyProjectileType[1], new int[1], 1f, 2f, _UseRandomWeightForRandom_NotCyclic: true, new ENEMY_VEHICLE_TYPE[0], 4f, 10f, 1);
			}
			break;
		case TownName.France4:
			if (EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] == null)
			{
				EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] = new WaveManagerConstructionData(new EnemyProjectileType[1], new int[1], 1f, 2f, _UseRandomWeightForRandom_NotCyclic: true, new ENEMY_VEHICLE_TYPE[0], 4f, 10f, 1);
			}
			break;
		case TownName.France5:
			if (EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] == null)
			{
				EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] = new WaveManagerConstructionData(new EnemyProjectileType[1], new int[1], 1f, 2f, _UseRandomWeightForRandom_NotCyclic: true, new ENEMY_VEHICLE_TYPE[0], 4f, 10f, 1);
			}
			break;
		case TownName.France6:
			if (EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] == null)
			{
				EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] = new WaveManagerConstructionData(new EnemyProjectileType[1], new int[1], 1f, 2f, _UseRandomWeightForRandom_NotCyclic: true, new ENEMY_VEHICLE_TYPE[0], 4f, 10f, 1);
			}
			break;
		case TownName.France7:
			if (EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] == null)
			{
				EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] = new WaveManagerConstructionData(new EnemyProjectileType[1], new int[1], 1f, 2f, _UseRandomWeightForRandom_NotCyclic: true, new ENEMY_VEHICLE_TYPE[0], 4f, 10f, 1);
			}
			break;
		case TownName.France8:
			if (EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] == null)
			{
				EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] = new WaveManagerConstructionData(new EnemyProjectileType[1], new int[1], 1f, 2f, _UseRandomWeightForRandom_NotCyclic: true, new ENEMY_VEHICLE_TYPE[0], 4f, 10f, 1);
			}
			break;
		case TownName.France9:
			if (EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] == null)
			{
				EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] = new WaveManagerConstructionData(new EnemyProjectileType[1], new int[1], 1f, 2f, _UseRandomWeightForRandom_NotCyclic: true, new ENEMY_VEHICLE_TYPE[0], 4f, 10f, 1);
			}
			break;
		case TownName.France10:
			if (EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] == null)
			{
				EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] = new WaveManagerConstructionData(new EnemyProjectileType[1], new int[1], 1f, 2f, _UseRandomWeightForRandom_NotCyclic: true, new ENEMY_VEHICLE_TYPE[0], 4f, 10f, 1);
			}
			break;
		case TownName.France11:
			if (EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] == null)
			{
				EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] = new WaveManagerConstructionData(new EnemyProjectileType[1], new int[1], 1f, 2f, _UseRandomWeightForRandom_NotCyclic: true, new ENEMY_VEHICLE_TYPE[0], 4f, 10f, 1);
			}
			break;
		case TownName.France12:
			if (EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] == null)
			{
				EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] = new WaveManagerConstructionData(new EnemyProjectileType[1], new int[1], 1f, 2f, _UseRandomWeightForRandom_NotCyclic: true, new ENEMY_VEHICLE_TYPE[0], 4f, 10f, 1);
			}
			break;
		case TownName.France13:
			if (EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] == null)
			{
				EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] = new WaveManagerConstructionData(new EnemyProjectileType[1], new int[1], 1f, 2f, _UseRandomWeightForRandom_NotCyclic: true, new ENEMY_VEHICLE_TYPE[0], 4f, 10f, 1);
			}
			break;
		case TownName.France14:
			if (EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] == null)
			{
				EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] = new WaveManagerConstructionData(new EnemyProjectileType[1], new int[1], 1f, 2f, _UseRandomWeightForRandom_NotCyclic: true, new ENEMY_VEHICLE_TYPE[0], 4f, 10f, 1);
			}
			break;
		case TownName.France15:
			if (EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] == null)
			{
				EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] = new WaveManagerConstructionData(new EnemyProjectileType[1], new int[1], 1f, 2f, _UseRandomWeightForRandom_NotCyclic: true, new ENEMY_VEHICLE_TYPE[0], 4f, 10f, 1);
			}
			break;
		case TownName.France16:
			if (EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] == null)
			{
				EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] = new WaveManagerConstructionData(new EnemyProjectileType[1], new int[1], 1f, 2f, _UseRandomWeightForRandom_NotCyclic: true, new ENEMY_VEHICLE_TYPE[0], 4f, 10f, 1);
			}
			break;
		case TownName.France17:
			if (EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] == null)
			{
				EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] = new WaveManagerConstructionData(new EnemyProjectileType[1], new int[1], 1f, 2f, _UseRandomWeightForRandom_NotCyclic: true, new ENEMY_VEHICLE_TYPE[0], 4f, 10f, 1);
			}
			break;
		case TownName.France18:
			if (EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] == null)
			{
				EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] = new WaveManagerConstructionData(new EnemyProjectileType[1], new int[1], 1f, 2f, _UseRandomWeightForRandom_NotCyclic: true, new ENEMY_VEHICLE_TYPE[0], 4f, 10f, 1);
			}
			break;
		case TownName.France19:
			if (EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] == null)
			{
				EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] = new WaveManagerConstructionData(new EnemyProjectileType[1], new int[1], 1f, 2f, _UseRandomWeightForRandom_NotCyclic: true, new ENEMY_VEHICLE_TYPE[0], 4f, 10f, 1);
			}
			break;
		case TownName.France20:
			if (EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] == null)
			{
				EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] = new WaveManagerConstructionData(new EnemyProjectileType[1], new int[1], 1f, 2f, _UseRandomWeightForRandom_NotCyclic: true, new ENEMY_VEHICLE_TYPE[0], 4f, 10f, 1);
			}
			break;
		case TownName.France21:
			if (EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] == null)
			{
				EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] = new WaveManagerConstructionData(new EnemyProjectileType[1], new int[1], 1f, 2f, _UseRandomWeightForRandom_NotCyclic: true, new ENEMY_VEHICLE_TYPE[0], 4f, 10f, 1);
			}
			break;
		case TownName.France22:
			if (EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] == null)
			{
				EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] = new WaveManagerConstructionData(new EnemyProjectileType[1], new int[1], 1f, 2f, _UseRandomWeightForRandom_NotCyclic: true, new ENEMY_VEHICLE_TYPE[0], 4f, 10f, 1);
			}
			break;
		case TownName.France23:
			if (EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] == null)
			{
				EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] = new WaveManagerConstructionData(new EnemyProjectileType[1], new int[1], 1f, 2f, _UseRandomWeightForRandom_NotCyclic: true, new ENEMY_VEHICLE_TYPE[0], 4f, 10f, 1);
			}
			break;
		case TownName.France24:
			if (EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] == null)
			{
				EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] = new WaveManagerConstructionData(new EnemyProjectileType[1], new int[1], 1f, 2f, _UseRandomWeightForRandom_NotCyclic: true, new ENEMY_VEHICLE_TYPE[0], 4f, 10f, 1);
			}
			break;
		case TownName.France25:
			if (EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] == null)
			{
				EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname] = new WaveManagerConstructionData(new EnemyProjectileType[1], new int[1], 1f, 2f, _UseRandomWeightForRandom_NotCyclic: true, new ENEMY_VEHICLE_TYPE[0], 4f, 10f, 1);
			}
			break;
		}
		WaveManagerConstructionData waveManagerConstructionData = ((!flag) ? new WaveManagerConstructionData(EnemyProjectilesWaveData.waveManagerConstructionData[(int)townname]) : new WaveManagerConstructionData(wavetocopy));
		waveManagerConstructionData.ModifyForThisStage();
		return waveManagerConstructionData;
	}

	internal static void NewTownHasSpawned(TownName townname)
	{
		currenttown = townname;
		NewTownSpawned = true;
		if (townname == TownName.England2)
		{
			CurrentPorjectileType = EnemyProjectileType.Fireball;
		}
	}
}
