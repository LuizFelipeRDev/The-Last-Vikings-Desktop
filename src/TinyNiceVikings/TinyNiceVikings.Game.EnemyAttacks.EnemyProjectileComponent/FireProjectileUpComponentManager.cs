using System.Collections.Generic;
using System.Linq;
using TinyNiceVikings.Utility;

namespace TinyNiceVikings.Game.EnemyAttacks.EnemyProjectileComponent;

internal class FireProjectileUpComponentManager
{
	private const int m_MaxComponentCount = 128;

	private static List<FireProjectileUpComponent> m_FireProjectileUpComponentList;

	private static FireProjectileUpComponentManager m_Instance = new FireProjectileUpComponentManager();

	private int m_CurrentIndex = 0;

	public static FireProjectileUpComponentManager Singleton => m_Instance;

	private FireProjectileUpComponentManager()
	{
		m_FireProjectileUpComponentList = new List<FireProjectileUpComponent>();
		for (int i = 0; i < 128; i++)
		{
			m_FireProjectileUpComponentList.Add(new FireProjectileUpComponent());
		}
	}

	public void Reset()
	{
		for (int i = 0; i < m_FireProjectileUpComponentList.Count(); i++)
		{
			m_FireProjectileUpComponentList[i].FlagForDeletion = false;
			m_FireProjectileUpComponentList[i].ReadyToEnd = false;
			m_FireProjectileUpComponentList[i].Reset();
		}
		m_CurrentIndex = 0;
	}

	public FireProjectileUpComponent CreateFireProjectileUpComponent()
	{
		FireProjectileUpComponent fireProjectileUpComponent = null;
		if (m_CurrentIndex < m_FireProjectileUpComponentList.Count)
		{
			fireProjectileUpComponent = m_FireProjectileUpComponentList[m_CurrentIndex];
			fireProjectileUpComponent.FlagForDeletion = false;
			m_CurrentIndex++;
			return fireProjectileUpComponent;
		}
		FireProjectileUpComponent fireProjectileUpComponent2 = new FireProjectileUpComponent();
		m_FireProjectileUpComponentList.Add(fireProjectileUpComponent2);
		fireProjectileUpComponent2.Reset();
		fireProjectileUpComponent2.FlagForDeletion = false;
		m_CurrentIndex++;
		return fireProjectileUpComponent2;
	}

	public void DeleteFireProjectileUpComponent(int deletedIndex)
	{
		m_CurrentIndex--;
		UtilityFunction.SwapListElements(m_FireProjectileUpComponentList, deletedIndex, m_CurrentIndex);
	}

	public void UpdateFireProjectileUpComponentManager(float deltaTime)
	{
		for (int i = 0; i < m_CurrentIndex; i++)
		{
			if (m_FireProjectileUpComponentList[i].FlagForDeletion)
			{
				DeleteFireProjectileUpComponent(i);
			}
		}
	}
}
