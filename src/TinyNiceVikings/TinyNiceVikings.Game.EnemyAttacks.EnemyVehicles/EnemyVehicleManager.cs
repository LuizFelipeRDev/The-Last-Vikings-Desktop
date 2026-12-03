using System.Collections.Generic;
using TinyNiceVikings.Game.Camera;
using TinyNiceVikings.Game.EnemyAttacks.Projectiles;
using TinyNiceVikings.Game.GameBoat;
using TinyNiceVikings.Utility;

namespace TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles;

internal class EnemyVehicleManager
{
	public List<EnemyVehicleContainer> m_EnemyVehicleContainerList = null;

	private List<EnemyVehicle> m_EnemyVehicleList = null;

	internal static int m_CurrentContainerIndex = 0;

	private static int m_CurrentVehicleIndex = 0;

	private static int m_TotalVehicleContainersCreated = 0;

	internal static int DeadEnemies;

	private static EnemyVehicleManager m_Instance = new EnemyVehicleManager(32);

	public int ListSize => m_CurrentContainerIndex;

	public static EnemyVehicleManager Singleton => m_Instance;

	public void ResetEnemyVehicleManager()
	{
		TargetCalculator.HasEnemiesToTarget = false;
		for (int i = 0; i < m_EnemyVehicleContainerList.Count; i++)
		{
			m_EnemyVehicleContainerList[i].Reset();
		}
		for (int j = 0; j < m_EnemyVehicleList.Count; j++)
		{
			m_EnemyVehicleList[j].ResetVehicle();
		}
		m_CurrentContainerIndex = 0;
		m_CurrentVehicleIndex = 0;
		DeadEnemies = 0;
	}

	public EnemyVehicleManager(int maxVehicleCount)
	{
		m_EnemyVehicleList = new List<EnemyVehicle>();
		m_CurrentContainerIndex = 0;
		m_EnemyVehicleContainerList = new List<EnemyVehicleContainer>();
		for (int i = 0; i < maxVehicleCount; i++)
		{
			m_EnemyVehicleList.Add(new EnemyVehicle());
			m_EnemyVehicleContainerList.Add(new EnemyVehicleContainer());
		}
	}

	private EnemyVehicle CreateVehicle()
	{
		if (m_CurrentVehicleIndex < m_EnemyVehicleList.Count)
		{
			EnemyVehicle result = m_EnemyVehicleList[m_CurrentVehicleIndex];
			m_CurrentVehicleIndex++;
			return result;
		}
		EnemyVehicle enemyVehicle = new EnemyVehicle();
		m_EnemyVehicleList.Add(enemyVehicle);
		enemyVehicle.Initialize();
		m_CurrentVehicleIndex++;
		return enemyVehicle;
	}

	private void DeleteVehicle(int deletedIndex)
	{
		m_CurrentVehicleIndex--;
		UtilityFunction.SwapListElements(m_EnemyVehicleList, deletedIndex, m_CurrentVehicleIndex);
	}

	private void DeleteVehicleContainer(int index)
	{
		m_CurrentContainerIndex--;
		int num = 0;
		while (num < m_CurrentContainerIndex)
		{
			UtilityFunction.SwapListElements(m_EnemyVehicleContainerList, index, index + 1);
			num++;
			index++;
		}
	}

	public void CreateVehicleContainer(ENEMY_VEHICLE_TYPE _Type, ingame_BoatManager _BoatManager)
	{
		EnemyVehicleContainer newVehicleContainer = CreateVehicleContainer();
		EnemyVehicle newVehicle = CreateVehicle();
		newVehicle.Initialize();
		switch (_Type)
		{
		case ENEMY_VEHICLE_TYPE.ENEMY_VEHICLE_GRIFFIN_RIDER:
			CreateEnemyVehicle(_Type, _BoatManager, newVehicleContainer, ref newVehicle);
			CreateEnemyRider(_BoatManager, newVehicleContainer);
			break;
		case ENEMY_VEHICLE_TYPE.ENEMY_VEHICLE_WHALE:
			CreateEnemyVehicle(_Type, _BoatManager, newVehicleContainer, ref newVehicle);
			CreateEnemyRider(_BoatManager, newVehicleContainer);
			break;
		default:
			CreateEnemyVehicle(_Type, _BoatManager, newVehicleContainer, ref newVehicle);
			break;
		}
	}

	private void CreateEnemyVehicle(ENEMY_VEHICLE_TYPE _Type, ingame_BoatManager _BoatManager, EnemyVehicleContainer newVehicleContainer, ref EnemyVehicle newVehicle)
	{
		newVehicle.LoadBehavior(EnemyVehicleBehaviourLoader.GetBehavior(_Type), _BoatManager);
		newVehicle.m_EnemyVehicleType = _Type;
		newVehicleContainer.AddVehicleIntoContainer(newVehicle);
	}

	private void CreateEnemyRider(ingame_BoatManager _BoatManager, EnemyVehicleContainer newVehicleContainer)
	{
		EnemyVehicle enemyVehicle = CreateVehicle();
		enemyVehicle.Initialize();
		enemyVehicle.LoadBehavior(EnemyVehicleBehaviourLoader.GetBehavior(ENEMY_VEHICLE_TYPE.ENEMY_VEHICLE_WHALE_ARMOR), _BoatManager);
		enemyVehicle.m_EnemyVehicleType = ENEMY_VEHICLE_TYPE.ENEMY_VEHICLE_WHALE_ARMOR;
		enemyVehicle.AttatchedTo = newVehicleContainer.m_EnemyVehicleList[0];
		enemyVehicle.UseAttatchedFrames = true;
		newVehicleContainer.m_EnemyVehicleList[0].m_vehicleRiders.Add(enemyVehicle);
		newVehicleContainer.AddVehicleIntoContainer(enemyVehicle);
	}

	public EnemyVehicleContainer CreateVehicleContainer()
	{
		if (m_CurrentContainerIndex < m_EnemyVehicleContainerList.Count)
		{
			EnemyVehicleContainer enemyVehicleContainer = m_EnemyVehicleContainerList[m_CurrentContainerIndex];
			enemyVehicleContainer.Initialize();
			m_CurrentContainerIndex++;
			return enemyVehicleContainer;
		}
		EnemyVehicleContainer enemyVehicleContainer2 = new EnemyVehicleContainer();
		enemyVehicleContainer2.Initialize();
		m_EnemyVehicleContainerList.Add(enemyVehicleContainer2);
		m_CurrentContainerIndex++;
		return enemyVehicleContainer2;
	}

	public void UpdateEnemyVehicleManager(float deltaTime, ingame_BoatManager _BoatManager, RevisedCameraManager _RevisedCamera)
	{
		for (int i = 0; i < m_CurrentContainerIndex; i++)
		{
			if (m_EnemyVehicleContainerList[i].m_FlagForDeletion)
			{
				DeleteVehicleContainer(i);
			}
			else
			{
				m_EnemyVehicleContainerList[i].UpdateEnemyVehicleContainer(deltaTime, _BoatManager, _RevisedCamera);
			}
		}
		for (int j = 0; j < m_CurrentVehicleIndex; j++)
		{
			if (m_EnemyVehicleList[j].m_FlagForDeletion)
			{
				DeleteVehicle(j);
			}
		}
	}
}
