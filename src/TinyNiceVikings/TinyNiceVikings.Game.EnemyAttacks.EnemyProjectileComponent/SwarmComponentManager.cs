using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Utility;

namespace TinyNiceVikings.Game.EnemyAttacks.EnemyProjectileComponent;

internal class SwarmComponentManager
{
	private const int m_MaxComponentCount = 64;

	private static List<SwarmComponent> m_SwarmComponentList;

	private static SwarmComponentManager m_Instance = new SwarmComponentManager();

	private int m_CurrentIndex = 0;

	public static SwarmComponentManager Singleton => m_Instance;

	private SwarmComponentManager()
	{
		m_SwarmComponentList = new List<SwarmComponent>();
		for (int i = 0; i < 64; i++)
		{
			m_SwarmComponentList.Add(new SwarmComponent());
		}
	}

	public void Reset()
	{
		for (int i = 0; i < m_SwarmComponentList.Count(); i++)
		{
			m_SwarmComponentList[i].FlagForDeletion = false;
		}
		m_CurrentIndex = 0;
	}

	public SwarmComponent CreateSwarmComponent()
	{
		SwarmComponent swarmComponent = null;
		if (m_CurrentIndex < 64)
		{
			swarmComponent = m_SwarmComponentList[m_CurrentIndex];
			m_CurrentIndex++;
			return swarmComponent;
		}
		SwarmComponent swarmComponent2 = new SwarmComponent();
		m_SwarmComponentList.Add(swarmComponent2);
		m_CurrentIndex++;
		return swarmComponent2;
	}

	public void DeleteSwarmComponent(int deletedIndex)
	{
		m_CurrentIndex--;
		m_SwarmComponentList[deletedIndex].Reset();
		UtilityFunction.SwapListElements(m_SwarmComponentList, deletedIndex, m_CurrentIndex);
	}

	public void UpdateSwarmComponentManager(float deltaTime)
	{
		for (int i = 0; i < m_CurrentIndex; i++)
		{
			if (m_SwarmComponentList[i].FlagForDeletion && m_SwarmComponentList[i].AllParticles_Inactive() && m_SwarmComponentList[i].m_Active)
			{
				DeleteSwarmComponent(i);
			}
			m_SwarmComponentList[i].UpdateSwarmComponent(deltaTime);
		}
	}

	public void DrawSwarmComponentManager(SpriteBatch spriteBatch, Vector2 offset)
	{
		for (int i = 0; i < m_CurrentIndex; i++)
		{
			m_SwarmComponentList[i].DrawSwarmComponent(spriteBatch, offset);
		}
	}
}
