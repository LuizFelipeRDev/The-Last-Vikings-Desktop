using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Game.ParticleSystems;
using TinyNiceVikings.Utility;

namespace TinyNiceVikings.Game.EnemyAttacks.EnemyProjectileComponent;

internal class EnemyProjectileParticleComponentManager
{
	private const int m_MaxComponentCount = 128;

	private static List<EnemyProjectileParticleComponent> m_EnemyProjectileParticleComponentList;

	private static EnemyProjectileParticleComponentManager m_Instance = new EnemyProjectileParticleComponentManager();

	private int m_CurrentIndex = 0;

	public static EnemyProjectileParticleComponentManager Singleton => m_Instance;

	private EnemyProjectileParticleComponentManager()
	{
		m_EnemyProjectileParticleComponentList = new List<EnemyProjectileParticleComponent>();
		for (int i = 0; i < 128; i++)
		{
			m_EnemyProjectileParticleComponentList.Add(new EnemyProjectileParticleComponent());
		}
	}

	public void Reset()
	{
		for (int i = 0; i < m_EnemyProjectileParticleComponentList.Count(); i++)
		{
			m_EnemyProjectileParticleComponentList[i].FlagForDeletion = false;
			m_EnemyProjectileParticleComponentList[i].Reset();
		}
		m_CurrentIndex = 0;
	}

	public EnemyProjectileParticleComponent CreateParticleComponent(EnemyProjectileParticleType _Type, int _EmissionRate)
	{
		EnemyProjectileParticleComponent enemyProjectileParticleComponent = null;
		if (m_CurrentIndex < m_EnemyProjectileParticleComponentList.Count)
		{
			enemyProjectileParticleComponent = m_EnemyProjectileParticleComponentList[m_CurrentIndex];
			m_CurrentIndex++;
			ParticleSystem particleSystem = EnemyProjectileParticleComponentLoader.LoadParticleComponent(_Type);
			enemyProjectileParticleComponent.LoadParticleSystem(particleSystem);
			enemyProjectileParticleComponent.Initialize();
			enemyProjectileParticleComponent.m_EmissionRate = _EmissionRate;
			return enemyProjectileParticleComponent;
		}
		EnemyProjectileParticleComponent enemyProjectileParticleComponent2 = new EnemyProjectileParticleComponent();
		ParticleSystem particleSystem2 = EnemyProjectileParticleComponentLoader.LoadParticleComponent(_Type);
		enemyProjectileParticleComponent2.LoadParticleSystem(particleSystem2);
		enemyProjectileParticleComponent2.Initialize();
		enemyProjectileParticleComponent2.m_EmissionRate = _EmissionRate;
		for (int i = 0; i < m_EnemyProjectileParticleComponentList.Count; i++)
		{
			if (m_EnemyProjectileParticleComponentList[i].TotalLifeTime > 30f)
			{
				m_EnemyProjectileParticleComponentList[i].FlagForDeletion = true;
			}
		}
		m_EnemyProjectileParticleComponentList.Add(enemyProjectileParticleComponent2);
		m_CurrentIndex++;
		return enemyProjectileParticleComponent2;
	}

	public void DeleteParticleComponent(int deletedIndex)
	{
		m_CurrentIndex--;
		m_EnemyProjectileParticleComponentList[deletedIndex].Reset();
		UtilityFunction.SwapListElements(m_EnemyProjectileParticleComponentList, deletedIndex, m_CurrentIndex);
	}

	public void UpdateParticleComponentManager(float deltaTime)
	{
		for (int i = 0; i < m_CurrentIndex; i++)
		{
			if (m_EnemyProjectileParticleComponentList[i].FlagForDeletion && m_EnemyProjectileParticleComponentList[i].AllParticlesDead())
			{
				DeleteParticleComponent(i);
			}
			else
			{
				m_EnemyProjectileParticleComponentList[i].UpdateParticleComponent(deltaTime);
			}
		}
	}

	public void DrawParticleComponentManager(SpriteBatch spriteBatch, Vector2 offset)
	{
		for (int i = 0; i < m_CurrentIndex; i++)
		{
			m_EnemyProjectileParticleComponentList[i].DrawParticleComponent(spriteBatch, offset);
		}
	}
}
