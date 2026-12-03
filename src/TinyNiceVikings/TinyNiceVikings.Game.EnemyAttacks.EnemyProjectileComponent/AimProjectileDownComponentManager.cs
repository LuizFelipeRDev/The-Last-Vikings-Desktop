using System.Collections.Generic;
using System.Linq;
using TinyNiceVikings.Utility;

namespace TinyNiceVikings.Game.EnemyAttacks.EnemyProjectileComponent;

internal class AimProjectileDownComponentManager
{
	private const int m_MaxComponentCount = 128;

	private static List<AimProjectileDownComponent> m_AimProjectileDownComponentList;

	private static AimProjectileDownComponentManager m_Instance = new AimProjectileDownComponentManager();

	private int m_CurrentIndex = 0;

	public static AimProjectileDownComponentManager Singleton => m_Instance;

	private AimProjectileDownComponentManager()
	{
		m_AimProjectileDownComponentList = new List<AimProjectileDownComponent>();
		for (int i = 0; i < 128; i++)
		{
			m_AimProjectileDownComponentList.Add(new AimProjectileDownComponent());
		}
	}

	public void Reset()
	{
		for (int i = 0; i < m_AimProjectileDownComponentList.Count(); i++)
		{
			m_AimProjectileDownComponentList[i].FlagForDeletion = false;
			m_AimProjectileDownComponentList[i].HitTarget = false;
			m_AimProjectileDownComponentList[i].Reset();
		}
		m_CurrentIndex = 0;
	}

	public AimProjectileDownComponent CreateAimProjectileDownComponent()
	{
		AimProjectileDownComponent aimProjectileDownComponent = null;
		if (m_CurrentIndex < m_AimProjectileDownComponentList.Count)
		{
			aimProjectileDownComponent = m_AimProjectileDownComponentList[m_CurrentIndex];
			aimProjectileDownComponent.FlagForDeletion = false;
			aimProjectileDownComponent.HitTarget = false;
			m_CurrentIndex++;
		}
		else
		{
			AimProjectileDownComponent aimProjectileDownComponent2 = new AimProjectileDownComponent();
			aimProjectileDownComponent2.Reset();
			aimProjectileDownComponent2.FlagForDeletion = false;
			aimProjectileDownComponent2.HitTarget = false;
			m_AimProjectileDownComponentList.Add(aimProjectileDownComponent2);
			m_CurrentIndex++;
		}
		return aimProjectileDownComponent;
	}

	public void DeleteAimProjectileDownComponent(int deletedIndex)
	{
		m_CurrentIndex--;
		UtilityFunction.SwapListElements(m_AimProjectileDownComponentList, deletedIndex, m_CurrentIndex);
	}

	public void UpdateAimProjectileDownComponentManager(float deltaTime)
	{
		for (int i = 0; i < m_CurrentIndex; i++)
		{
			if (m_AimProjectileDownComponentList[i].FlagForDeletion)
			{
				DeleteAimProjectileDownComponent(i);
			}
		}
	}
}
