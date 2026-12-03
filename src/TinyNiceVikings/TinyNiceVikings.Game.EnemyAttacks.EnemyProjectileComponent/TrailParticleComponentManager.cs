using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Utility;

namespace TinyNiceVikings.Game.EnemyAttacks.EnemyProjectileComponent;

internal class TrailParticleComponentManager
{
	private const int m_MaxComponentCount = 128;

	private static List<TrailParticleComponent> m_TrailParticleComponentList;

	private static TrailParticleComponentManager m_Instance = new TrailParticleComponentManager();

	private int m_CurrentIndex = 0;

	public static TrailParticleComponentManager Singleton => m_Instance;

	private TrailParticleComponentManager()
	{
		m_TrailParticleComponentList = new List<TrailParticleComponent>();
		for (int i = 0; i < 128; i++)
		{
			m_TrailParticleComponentList.Add(new TrailParticleComponent());
		}
	}

	public void Reset()
	{
		for (int i = 0; i < m_TrailParticleComponentList.Count(); i++)
		{
			m_TrailParticleComponentList[i].FlagForDeletion = false;
		}
		m_CurrentIndex = 0;
	}

	public TrailParticleComponent CreateTrailParticleComponent()
	{
		TrailParticleComponent trailParticleComponent = null;
		if (m_CurrentIndex < 128)
		{
			trailParticleComponent = m_TrailParticleComponentList[m_CurrentIndex];
			m_CurrentIndex++;
			return trailParticleComponent;
		}
		TrailParticleComponent trailParticleComponent2 = new TrailParticleComponent();
		m_TrailParticleComponentList.Add(trailParticleComponent2);
		m_CurrentIndex++;
		return trailParticleComponent2;
	}

	public void DeleteTrailParticleComponent(int deletedIndex)
	{
		m_CurrentIndex--;
		UtilityFunction.SwapListElements(m_TrailParticleComponentList, deletedIndex, m_CurrentIndex);
	}

	public void UpdateTrailParticleComponentManager(float deltaTime)
	{
		for (int i = 0; i < m_CurrentIndex; i++)
		{
			if (m_TrailParticleComponentList[i].FlagForDeletion && m_TrailParticleComponentList[i].AllParticles_Inactive())
			{
				DeleteTrailParticleComponent(i);
			}
			m_TrailParticleComponentList[i].UpdateTrailParticleComponent(deltaTime);
		}
	}

	public void DrawTrailParticleComponentManager(SpriteBatch spriteBatch, Vector2 offset)
	{
		for (int i = 0; i < m_CurrentIndex; i++)
		{
			m_TrailParticleComponentList[i].DrawTrailParticleComponent(spriteBatch, offset);
		}
	}
}
