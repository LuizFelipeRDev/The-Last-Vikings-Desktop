using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Utility;

namespace TinyNiceVikings.Game.ParticleSystems;

internal class ParticleSystemControllerManager
{
	private const int m_MaxComponentCount = 256;

	private static List<ParticleSystemController> m_ParticleSystemControllerList;

	private static ParticleSystemControllerManager m_Instance = new ParticleSystemControllerManager();

	private int m_CurrentIndex = 0;

	public static ParticleSystemControllerManager Singleton => m_Instance;

	private ParticleSystemControllerManager()
	{
		m_ParticleSystemControllerList = new List<ParticleSystemController>();
		for (int i = 0; i < 256; i++)
		{
			m_ParticleSystemControllerList.Add(new ParticleSystemController());
		}
	}

	public void Reset()
	{
		for (int i = 0; i < m_ParticleSystemControllerList.Count(); i++)
		{
			m_ParticleSystemControllerList[i].m_FlagForDeletion = true;
			m_ParticleSystemControllerList[i].Reset();
		}
		m_CurrentIndex = 0;
	}

	public ParticleSystemController CreateParticleSystemController()
	{
		ParticleSystemController particleSystemController = null;
		if (m_CurrentIndex < m_ParticleSystemControllerList.Count)
		{
			particleSystemController = m_ParticleSystemControllerList[m_CurrentIndex];
			particleSystemController.m_FlagForDeletion = false;
			m_CurrentIndex++;
			return particleSystemController;
		}
		ParticleSystemController particleSystemController2 = new ParticleSystemController();
		particleSystemController2.Reset();
		particleSystemController2.m_FlagForDeletion = false;
		m_ParticleSystemControllerList.Add(particleSystemController2);
		m_CurrentIndex++;
		return particleSystemController2;
	}

	private void DeleteParticleSystemController(int deletedIndex)
	{
		m_CurrentIndex--;
		m_ParticleSystemControllerList[deletedIndex].Reset();
		UtilityFunction.SwapListElements(m_ParticleSystemControllerList, deletedIndex, m_CurrentIndex);
	}

	public void UpdateParticleSystemControllerManager(float deltaTime)
	{
		for (int i = 0; i < m_CurrentIndex; i++)
		{
			if (m_ParticleSystemControllerList[i].FlagForDeletion)
			{
				DeleteParticleSystemController(i);
			}
			else
			{
				m_ParticleSystemControllerList[i].UpdateController(deltaTime);
			}
		}
	}

	public void DrawParticleSystemControllerManager(SpriteBatch _PointSpriteBatch, Vector2 _Offset)
	{
		for (int i = 0; i < m_CurrentIndex; i++)
		{
			if (!m_ParticleSystemControllerList[i].FlagForDeletion && !m_ParticleSystemControllerList[i].m_BelongsToEnemy)
			{
				m_ParticleSystemControllerList[i].DrawController(_PointSpriteBatch, AssetContainer.SpriteSheet2, _Offset);
			}
		}
	}

	public void DrawParticleSystemControllerManager_EnemyProjectile(SpriteBatch _PointSpriteBatch, Vector2 _Offset)
	{
		for (int i = 0; i < m_CurrentIndex; i++)
		{
			if (!m_ParticleSystemControllerList[i].FlagForDeletion && m_ParticleSystemControllerList[i].m_BelongsToEnemy)
			{
				m_ParticleSystemControllerList[i].DrawController(_PointSpriteBatch, AssetContainer.SpriteSheet2, _Offset);
			}
		}
	}
}
