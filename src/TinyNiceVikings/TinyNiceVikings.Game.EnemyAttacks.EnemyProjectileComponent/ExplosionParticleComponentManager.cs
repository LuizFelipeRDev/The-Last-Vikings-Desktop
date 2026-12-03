using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Utility;

namespace TinyNiceVikings.Game.EnemyAttacks.EnemyProjectileComponent;

internal class ExplosionParticleComponentManager
{
	private const int m_MaxComponentCount = 128;

	private static List<ExplosionParticleComponent> m_ExplosionParticleComponentList;

	private static ExplosionParticleComponentManager m_Instance = new ExplosionParticleComponentManager();

	private int m_CurrentIndex = 0;

	public static ExplosionParticleComponentManager Singleton => m_Instance;

	private ExplosionParticleComponentManager()
	{
		m_ExplosionParticleComponentList = new List<ExplosionParticleComponent>();
		for (int i = 0; i < 128; i++)
		{
			m_ExplosionParticleComponentList.Add(new ExplosionParticleComponent());
		}
	}

	public void Reset()
	{
		for (int i = 0; i < m_ExplosionParticleComponentList.Count(); i++)
		{
			m_ExplosionParticleComponentList[i].FlagForDeletion = false;
		}
		m_CurrentIndex = 0;
	}

	public ExplosionParticleComponent CreateExplosionParticleComponent()
	{
		ExplosionParticleComponent explosionParticleComponent = null;
		if (m_CurrentIndex < m_ExplosionParticleComponentList.Count)
		{
			explosionParticleComponent = m_ExplosionParticleComponentList[m_CurrentIndex];
			explosionParticleComponent.m_Exploded = false;
			explosionParticleComponent.FlagForDeletion = false;
			m_CurrentIndex++;
			return explosionParticleComponent;
		}
		ExplosionParticleComponent explosionParticleComponent2 = new ExplosionParticleComponent();
		explosionParticleComponent2.m_Exploded = false;
		explosionParticleComponent2.FlagForDeletion = false;
		m_ExplosionParticleComponentList.Add(explosionParticleComponent2);
		m_CurrentIndex++;
		return explosionParticleComponent2;
	}

	public void DeleteExplosionParticleComponent(int deletedIndex)
	{
		m_CurrentIndex--;
		UtilityFunction.SwapListElements(m_ExplosionParticleComponentList, deletedIndex, m_CurrentIndex);
	}

	public void UpdateExplosionParticleComponentManager(float deltaTime)
	{
		for (int i = 0; i < m_CurrentIndex; i++)
		{
			if (m_ExplosionParticleComponentList[i].FlagForDeletion)
			{
				DeleteExplosionParticleComponent(i);
			}
			m_ExplosionParticleComponentList[i].UpdateExplosionParticleComponent(deltaTime);
		}
	}

	public void DrawExplosionParticleComponentManager(SpriteBatch spriteBatch, Vector2 offset)
	{
		for (int i = 0; i < m_CurrentIndex; i++)
		{
			if (!m_ExplosionParticleComponentList[i].FlagForDeletion)
			{
				m_ExplosionParticleComponentList[i].DrawExplosionParticleComponent(spriteBatch, offset);
			}
		}
	}
}
