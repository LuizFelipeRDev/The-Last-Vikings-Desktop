using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Game.Camera;
using TinyNiceVikings.Game.GameBoat;

namespace TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles;

internal class EnemyVehicleContainer
{
	public List<EnemyVehicle> m_EnemyVehicleList;

	public bool m_FlagForDeletion;

	public bool CanBeTargeted
	{
		get
		{
			bool result = false;
			for (int i = 0; i < m_EnemyVehicleList.Count; i++)
			{
				if (m_EnemyVehicleList[i].m_CanBeTargeted)
				{
					result = true;
					break;
				}
			}
			return result;
		}
		set
		{
			for (int i = 0; i < m_EnemyVehicleList.Count; i++)
			{
				m_EnemyVehicleList[i].FlipTargetable(value);
			}
		}
	}

	public EnemyVehicleContainer()
	{
		m_EnemyVehicleList = new List<EnemyVehicle>();
		m_FlagForDeletion = false;
	}

	public void AddVehicleIntoContainer(EnemyVehicle _Vehicle)
	{
		m_EnemyVehicleList.Add(_Vehicle);
	}

	public void Initialize()
	{
		m_FlagForDeletion = false;
		m_EnemyVehicleList.Clear();
	}

	public void Reset()
	{
		for (int i = 0; i < m_EnemyVehicleList.Count; i++)
		{
			m_EnemyVehicleList[i].m_FlagForDeletion = true;
		}
		m_EnemyVehicleList.Clear();
		m_FlagForDeletion = false;
	}

	public void PreDrawEnemyVehicleContainer(SpriteBatch pointspritebatch, ingame_BoatManager boatmanager)
	{
		for (int i = 0; i < m_EnemyVehicleList.Count; i++)
		{
			m_EnemyVehicleList[i].PreDrawEnemyVehicle(pointspritebatch, boatmanager.ingameboatpositioncontroller.boat.BoatPosition, m_EnemyVehicleList[0].GetVehicleLocationWithOffset());
		}
	}

	public void DrawEnemyVehicleContainer(SpriteBatch pointspritebatch, ingame_BoatManager boatmanager)
	{
		for (int i = 0; i < m_EnemyVehicleList.Count; i++)
		{
			m_EnemyVehicleList[i].DrawEnemyVehicle(pointspritebatch, boatmanager.ingameboatpositioncontroller.boat.BoatPosition, m_EnemyVehicleList[0].GetVehicleLocationWithOffset());
		}
	}

	public void VehicleTakeDamage(int _VehicleIndex, float _DamageReceived, Vector2 BoatPosition)
	{
		if (_VehicleIndex >= 0 && _VehicleIndex < m_EnemyVehicleList.Count)
		{
			_DamageReceived = GameManager.criticalmanager.PlayerHitsProjectile_CalculateCritical(_DamageReceived, m_EnemyVehicleList[_VehicleIndex].vLocation + m_EnemyVehicleList[_VehicleIndex].m_Offset + BoatPosition, IsPet: false, IsAttackingVehicle: true);
			m_EnemyVehicleList[_VehicleIndex].ReceiveDamange(_DamageReceived);
		}
	}

	public void UpdateEnemyVehicleContainer(float deltaTime, ingame_BoatManager _BoatManager, RevisedCameraManager revisedCamera)
	{
		bool flag = true;
		for (int i = 0; i < m_EnemyVehicleList.Count; i++)
		{
			m_EnemyVehicleList[i].UpdateEnemyVehicle(deltaTime, _BoatManager, m_EnemyVehicleList[0], revisedCamera);
			if (flag && !m_EnemyVehicleList[i].m_TrueDeath)
			{
				flag = false;
			}
		}
		if (flag)
		{
			m_FlagForDeletion = true;
		}
	}
}
