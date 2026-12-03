using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using TinyNiceVikings.Game.EnemyAttacks;
using TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles;
using TinyNiceVikings.Game.World.Data;
using TinyNiceVikings.Game.World.Ocean;
using TinyNiceVikings.Game.World.Weather;
using TinyNiceVikings.Network.Events;

namespace TinyNiceVikings.Events.CurrentEvent;

internal class EventHolder
{
	private enum OfflineEventType
	{
		DustCity,
		redDeath,
		Cactular,
		Christmas,
		Ruins,
		space,
		None
	}

	public class ProjectileConstructionDataForMakingStrin
	{
		public EnemyProjectileType projectile;

		public int Weight;

		public ProjectileConstructionDataForMakingStrin(EnemyProjectileType _projectile, int _Weight)
		{
			projectile = _projectile;
			Weight = _Weight;
		}
	}

	public class EnemyVehicleConstructionDataForMakingStrin
	{
		public ENEMY_VEHICLE_TYPE vehicle;

		public int Weight;

		public EnemyVehicleConstructionDataForMakingStrin(ENEMY_VEHICLE_TYPE _vehicle, int _Weight)
		{
			vehicle = _vehicle;
			Weight = _Weight;
		}
	}

	public string EventUID;

	public DateTime EndTime;

	public DateTime StartTime;

	public BossEventDefenition Bosseventdefenition;

	public EventEnvironment eventenvironment;

	public string EventName;

	public Event_WaveManagerConstructionData MonsterRush;

	public float healthMultiplierPerWave;

	public float SpeedMultiplierPerWave;

	public bool IsUsingLocalEventData;

	internal static bool EventHasBeenSet = false;

	private Vector3 Converted_ElementTint;

	private Vector3 Converted_SkyTint;

	private Vector3 Converted_WeatherTint;

	private Vector3 Converted_OceanTint;

	private DistantMountainType Converted_distantmountains;

	private TreeLineType Converted_treeline;

	private ClosestIslandType Converted_closetsisland;

	private VillageLineType Converted_villagetype;

	private GameSkyType Converted_skytype;

	private GameCloudType Converted_gamecloudtype;

	private OceanType Converted_ocean;

	private WEATHERTYPE Converted_weather;

	private EnemyProjectileType[] Converted_projectiletypes;

	private int[] Converted_projectileWeights;

	private float Converted_ProjectilesMinSpawn;

	private float Converted_ProjectilesMaxSpawn;

	private ENEMY_VEHICLE_TYPE[] Converted_Vehicles;

	private int[] Converted_VehicleWeights;

	private float Converted_VehiclesMinSpawn;

	private float Converted_VehiclesMaxSpawn;

	private int Converted_MaximumActiveVehicles;

	public EventType Coverted_eventtype;

	public float Coverted_WaveBasedMonsterRush_HealthMultiplierPerWave;

	public int Coverted_WaveBasedMonsterRush_HealthToAddPerWave;

	public float Coverted_WaveBasedMonsterRush_SpawnMultiplierPerWave;

	public int Coverted_WaveBasedMonsterRush_NumberOfThingsToKillPerWave;

	public int Coverted_WaveBasedMonsterRush_NumberOfExtraThingsToKillPerWave;

	public bool Converted_WaveBasedMonsterRush_vehiclesCountTowardsTotal;

	public bool Converted_WaveBasedMonsterRush_ProjectilesCountTowardsTotal;

	public int EventTimer;

	public int Converted_EnemiesInAWave_Cap;

	public float Converted_VehicleHealthMultiplier;

	public int Converted_vehicleHealthToAdd;

	public int StartingWave;

	public void SetUp(DateTime _EndTime, EventType _eventtype, EventEnvironment _eventenvironment, BossEventDefenition _Bosseventdefenition)
	{
		Coverted_eventtype = _eventtype;
		EndTime = _EndTime;
		Bosseventdefenition = _Bosseventdefenition;
		eventenvironment = _eventenvironment;
		EventHasBeenSet = false;
	}

	public void SetUp(DateTime _EndTime, EventType _eventtype, EventEnvironment _eventenvironment, Event_WaveManagerConstructionData _MonsterRush, string _EventName, DateTime _startTime)
	{
		EventName = _EventName;
		EndTime = _EndTime;
		Coverted_eventtype = _eventtype;
		MonsterRush = _MonsterRush;
		eventenvironment = _eventenvironment;
		StartTime = _startTime;
	}

	public string[] GetEventID()
	{
		return new string[2]
		{
			"EventUID",
			EventUID ?? ""
		};
	}

	public void SetUpOnlineEvent(EventInfo MostRecentlyRetrievedEventInfo)
	{
		IsUsingLocalEventData = false;
		EventHasBeenSet = true;
		StartTime = MostRecentlyRetrievedEventInfo.EventStartTime;
		EndTime = MostRecentlyRetrievedEventInfo.EventEndTime;
		if (string.IsNullOrEmpty(MostRecentlyRetrievedEventInfo.EventInfoPayloadString))
		{
			return;
		}
		DeserializeString(MostRecentlyRetrievedEventInfo.EventInfoPayloadString);
		if (MostRecentlyRetrievedEventInfo.EventInfoPayloadString[0] != '#')
		{
			EventEnvironment eventEnvironment = new EventEnvironment();
			eventEnvironment.SetUp(Converted_ElementTint, Converted_SkyTint, Converted_WeatherTint, Converted_OceanTint, Converted_distantmountains, Converted_treeline, Converted_closetsisland, Converted_villagetype, Converted_skytype, Converted_gamecloudtype, Converted_ocean, Converted_weather);
			if (Coverted_eventtype == EventType.WaveBasedMonsterRush)
			{
				Event_WaveManagerConstructionData monsterRush = new Event_WaveManagerConstructionData(Converted_projectiletypes, Converted_projectileWeights, Converted_ProjectilesMinSpawn, Converted_ProjectilesMaxSpawn, _UseRandomWeightForRandom_NotCyclic: true, Converted_Vehicles, Converted_VehiclesMinSpawn, Converted_VehiclesMaxSpawn, Converted_MaximumActiveVehicles, Coverted_WaveBasedMonsterRush_SpawnMultiplierPerWave, Coverted_WaveBasedMonsterRush_HealthMultiplierPerWave, Coverted_WaveBasedMonsterRush_HealthToAddPerWave, Coverted_WaveBasedMonsterRush_NumberOfThingsToKillPerWave, Coverted_WaveBasedMonsterRush_NumberOfExtraThingsToKillPerWave, Converted_WaveBasedMonsterRush_vehiclesCountTowardsTotal, Converted_WaveBasedMonsterRush_ProjectilesCountTowardsTotal, Converted_VehicleWeights);
				SetUp(EndTime, EventType.WaveBasedMonsterRush, eventEnvironment, monsterRush, EventName, StartTime);
			}
		}
	}

	private void DeserializeString(string EventPayload)
	{
		if (EventPayload[0] == '#')
		{
			return;
		}
		bool flag = true;
		bool flag2 = false;
		bool flag3 = false;
		int CurrentArrayPosition = 0;
		if (flag)
		{
			Converted_ElementTint = ConvertStringBackTovector3(EventPayload, ref CurrentArrayPosition);
			CurrentArrayPosition++;
			Converted_SkyTint = ConvertStringBackTovector3(EventPayload, ref CurrentArrayPosition);
			CurrentArrayPosition++;
			Converted_WeatherTint = ConvertStringBackTovector3(EventPayload, ref CurrentArrayPosition);
			CurrentArrayPosition++;
			Converted_OceanTint = ConvertStringBackTovector3(EventPayload, ref CurrentArrayPosition);
			CurrentArrayPosition++;
			Converted_distantmountains = (DistantMountainType)GetNextNumber(EventPayload, ref CurrentArrayPosition);
			Converted_treeline = (TreeLineType)GetNextNumber(EventPayload, ref CurrentArrayPosition);
			Converted_closetsisland = (ClosestIslandType)GetNextNumber(EventPayload, ref CurrentArrayPosition);
			Converted_villagetype = (VillageLineType)GetNextNumber(EventPayload, ref CurrentArrayPosition);
			Converted_skytype = (GameSkyType)GetNextNumber(EventPayload, ref CurrentArrayPosition);
			Converted_gamecloudtype = (GameCloudType)GetNextNumber(EventPayload, ref CurrentArrayPosition);
			Converted_ocean = (OceanType)GetNextNumber(EventPayload, ref CurrentArrayPosition);
			Converted_weather = (WEATHERTYPE)GetNextNumber(EventPayload, ref CurrentArrayPosition);
			flag = false;
			flag2 = true;
			if (EventPayload[CurrentArrayPosition] == '!')
			{
				CurrentArrayPosition++;
			}
		}
		if (flag2)
		{
			List<EnemyProjectileType> list = new List<EnemyProjectileType>();
			List<int> list2 = new List<int>();
			bool IsAllOfThem = false;
			while (!IsAllOfThem)
			{
				ProjectileConstructionDataForMakingStrin projectileConstructionDataForMakingStrin = DeserializeProjectileConstructionDataForMakingStrin(EventPayload, ref CurrentArrayPosition, out IsAllOfThem);
				list.Add(projectileConstructionDataForMakingStrin.projectile);
				list2.Add(projectileConstructionDataForMakingStrin.Weight);
			}
			Converted_projectiletypes = new EnemyProjectileType[list.Count];
			Converted_projectileWeights = new int[list.Count];
			for (int i = 0; i < list.Count; i++)
			{
				Converted_projectiletypes[i] = list[i];
				Converted_projectileWeights[i] = list2[i];
			}
			Converted_ProjectilesMinSpawn = GetNextNumber(EventPayload, ref CurrentArrayPosition);
			Converted_ProjectilesMinSpawn *= 0.1f;
			Converted_ProjectilesMaxSpawn = GetNextNumber(EventPayload, ref CurrentArrayPosition);
			Converted_ProjectilesMaxSpawn *= 0.1f;
			if (Converted_ProjectilesMaxSpawn < Converted_ProjectilesMinSpawn)
			{
				float converted_ProjectilesMinSpawn = Converted_ProjectilesMinSpawn;
				Converted_ProjectilesMinSpawn = Converted_ProjectilesMaxSpawn;
				Converted_ProjectilesMaxSpawn = converted_ProjectilesMinSpawn;
			}
			if (EventPayload[CurrentArrayPosition] == '!')
			{
				CurrentArrayPosition++;
			}
			flag2 = false;
			flag3 = true;
		}
		if (flag3)
		{
			List<ENEMY_VEHICLE_TYPE> list3 = new List<ENEMY_VEHICLE_TYPE>();
			List<int> list4 = new List<int>();
			bool IsAllOfThem2 = false;
			while (!IsAllOfThem2)
			{
				EnemyVehicleConstructionDataForMakingStrin enemyVehicleConstructionDataForMakingStrin = DeserializePEnemyVehicleConstructionDataForMakingStrin(EventPayload, ref CurrentArrayPosition, out IsAllOfThem2);
				list3.Add(enemyVehicleConstructionDataForMakingStrin.vehicle);
				list4.Add(enemyVehicleConstructionDataForMakingStrin.Weight);
			}
			Converted_VehicleWeights = new int[list3.Count];
			Converted_Vehicles = new ENEMY_VEHICLE_TYPE[list3.Count];
			for (int j = 0; j < list3.Count; j++)
			{
				Converted_VehicleWeights[j] = list4[j];
				Converted_Vehicles[j] = list3[j];
			}
			Converted_VehiclesMinSpawn = GetNextNumber(EventPayload, ref CurrentArrayPosition);
			Converted_VehiclesMinSpawn *= 0.1f;
			Converted_VehiclesMaxSpawn = GetNextNumber(EventPayload, ref CurrentArrayPosition);
			Converted_VehiclesMaxSpawn *= 0.1f;
			Converted_MaximumActiveVehicles = GetNextNumber(EventPayload, ref CurrentArrayPosition);
		}
		if (EventPayload[CurrentArrayPosition] != '$')
		{
			throw new Exception("THIS IS THE WRONG CHARACTER - YOU ARE DESERAILZING WRONGLY!");
		}
		CurrentArrayPosition++;
		Coverted_eventtype = (EventType)GetNextNumber(EventPayload, ref CurrentArrayPosition);
		if (Coverted_eventtype == EventType.WaveBasedMonsterRush)
		{
			Coverted_WaveBasedMonsterRush_HealthMultiplierPerWave = GetNextNumber(EventPayload, ref CurrentArrayPosition);
			Coverted_WaveBasedMonsterRush_HealthMultiplierPerWave *= 0.01f;
			Coverted_WaveBasedMonsterRush_HealthToAddPerWave = GetNextNumber(EventPayload, ref CurrentArrayPosition);
			Coverted_WaveBasedMonsterRush_SpawnMultiplierPerWave = GetNextNumber(EventPayload, ref CurrentArrayPosition);
			Coverted_WaveBasedMonsterRush_SpawnMultiplierPerWave *= 0.01f;
			Coverted_WaveBasedMonsterRush_NumberOfThingsToKillPerWave = GetNextNumber(EventPayload, ref CurrentArrayPosition);
			Coverted_WaveBasedMonsterRush_NumberOfExtraThingsToKillPerWave = GetNextNumber(EventPayload, ref CurrentArrayPosition);
			Converted_WaveBasedMonsterRush_vehiclesCountTowardsTotal = GetNBool(EventPayload, ref CurrentArrayPosition);
			Converted_WaveBasedMonsterRush_ProjectilesCountTowardsTotal = GetNBool(EventPayload, ref CurrentArrayPosition);
			Converted_EnemiesInAWave_Cap = GetNextNumber(EventPayload, ref CurrentArrayPosition);
			Converted_VehicleHealthMultiplier = GetNextNumber(EventPayload, ref CurrentArrayPosition);
			Converted_VehicleHealthMultiplier *= 0.01f;
			Converted_vehicleHealthToAdd = GetNextNumber(EventPayload, ref CurrentArrayPosition);
		}
		EventTimer = GetNextNumber(EventPayload, ref CurrentArrayPosition);
	}

	internal static ProjectileConstructionDataForMakingStrin DeserializeProjectileConstructionDataForMakingStrin(string PayLoad, ref int CurrentArrayPosition, out bool IsAllOfThem)
	{
		IsAllOfThem = false;
		ProjectileConstructionDataForMakingStrin projectileConstructionDataForMakingStrin = new ProjectileConstructionDataForMakingStrin(EnemyProjectileType.None, 0);
		int nextNumber = GetNextNumber(PayLoad, ref CurrentArrayPosition);
		projectileConstructionDataForMakingStrin.projectile = (EnemyProjectileType)nextNumber;
		projectileConstructionDataForMakingStrin.Weight = GetNextNumber(PayLoad, ref CurrentArrayPosition);
		if (CurrentArrayPosition < PayLoad.Length && PayLoad[CurrentArrayPosition] == '!')
		{
			CurrentArrayPosition++;
			IsAllOfThem = true;
		}
		return projectileConstructionDataForMakingStrin;
	}

	internal static EnemyVehicleConstructionDataForMakingStrin DeserializePEnemyVehicleConstructionDataForMakingStrin(string PayLoad, ref int CurrentArrayPosition, out bool IsAllOfThem)
	{
		IsAllOfThem = false;
		EnemyVehicleConstructionDataForMakingStrin enemyVehicleConstructionDataForMakingStrin = new EnemyVehicleConstructionDataForMakingStrin(ENEMY_VEHICLE_TYPE.ENEMY_VEHICLE_TYPE_COUNT, 0);
		int nextNumber = GetNextNumber(PayLoad, ref CurrentArrayPosition);
		enemyVehicleConstructionDataForMakingStrin.vehicle = (ENEMY_VEHICLE_TYPE)nextNumber;
		enemyVehicleConstructionDataForMakingStrin.Weight = GetNextNumber(PayLoad, ref CurrentArrayPosition);
		if (CurrentArrayPosition < PayLoad.Length && PayLoad[CurrentArrayPosition] == '!')
		{
			CurrentArrayPosition++;
			IsAllOfThem = true;
		}
		return enemyVehicleConstructionDataForMakingStrin;
	}

	internal static string ConvertVector3ToParseableString(Vector3 thisvector)
	{
		return (int)(thisvector.X * 100f) + "," + (int)(thisvector.X * 100f) + "," + (int)(thisvector.X * 100f) + ",";
	}

	internal static int AddBoolToString(bool Value)
	{
		if (Value)
		{
			return 1;
		}
		return 0;
	}

	internal static bool GetNBool(string PayLoad, ref int CurrentArrayPosition)
	{
		bool result = false;
		if (PayLoad[CurrentArrayPosition] != '0' && PayLoad[CurrentArrayPosition] == '1')
		{
			result = true;
		}
		CurrentArrayPosition++;
		return result;
	}

	internal static int GetNextNumber(string PayLoad, ref int CurrentArrayPosition)
	{
		string text = "";
		int result = 0;
		bool flag = true;
		for (int i = CurrentArrayPosition; i < PayLoad.Length; i++)
		{
			if (!flag)
			{
				break;
			}
			if (PayLoad[i] == ',')
			{
				flag = false;
				result = Convert.ToInt32(text);
				CurrentArrayPosition = i + 1;
				break;
			}
			text += PayLoad[i];
		}
		return result;
	}

	internal static Vector3 ConvertStringBackTovector3(string PayLoad, ref int CurrentArrayPosition)
	{
		Vector3 result = default(Vector3);
		int num = 0;
		string text = "";
		bool flag = true;
		for (int i = CurrentArrayPosition; i < PayLoad.Length; i++)
		{
			if (!flag)
			{
				break;
			}
			if (PayLoad[i] == ',')
			{
				switch (num)
				{
				case 0:
					result.X = Convert.ToInt32(text);
					break;
				case 1:
					result.Y = Convert.ToInt32(text);
					break;
				case 2:
					result.Z = Convert.ToInt32(text);
					break;
				}
				num++;
				if (num == 3)
				{
					flag = false;
					CurrentArrayPosition = i;
					result *= 0.01f;
				}
				text = "";
			}
			else
			{
				text += PayLoad[i];
			}
		}
		return result;
	}
}
