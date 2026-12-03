using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Utility;

namespace TinyNiceVikings.Game.EnemyAttacks.EnemyProjectileComponent;

internal class ExplosionParticleComponent
{
	private List<ExplosionParticle> m_ExplosionParticleList = new List<ExplosionParticle>();

	private const int m_MaxParticleCount = 16;

	private const float m_MinParticleSpeed = 800f;

	private const float m_MaxParticleSpeed = 1000f;

	private const float m_MinFadeTime = 0.3f;

	private const float m_maxFadeTime = 0.5f;

	private Vector2 m_SpawnLocation;

	private bool m_FlagForDeletion;

	public bool m_Exploded;

	public bool FlagForDeletion
	{
		get
		{
			return m_FlagForDeletion;
		}
		set
		{
			m_FlagForDeletion = value;
		}
	}

	private void SpawnParticle(int index, Vector2 explodeLocation, EXPLOSION_PARTICLE_TYPE type)
	{
		double randomDoubleRange = UtilityFunction.GetRandomDoubleRange(0.0, Math.PI * 2.0);
		Vector2 velocity = new Vector2((float)Math.Cos(randomDoubleRange), (float)Math.Sin(randomDoubleRange));
		velocity *= UtilityFunction.GetRandomFloatRange(800f, 16f);
		Vector2 acceleration = new Vector2(0f, 2000f);
		m_ExplosionParticleList[index].InitializeExplosionParticle(explodeLocation, velocity, acceleration, UtilityFunction.GetRandomFloatRange(0.3f, 0.5f));
		ExplosionParticleData randomParticle_AccordingToType = ExplosionParticleData_Getter.GetRandomParticle_AccordingToType(type);
		m_ExplosionParticleList[index].DrawRect = randomParticle_AccordingToType.m_DrawRect;
		m_ExplosionParticleList[index].scale = randomParticle_AccordingToType.m_Scale;
		m_ExplosionParticleList[index].SetDrawOriginToCentre();
	}

	public void Explode(Vector2 explodeLocation, EXPLOSION_PARTICLE_TYPE type = EXPLOSION_PARTICLE_TYPE.EXPLOSION_PARTICLE_BOULDER)
	{
		m_Exploded = true;
		for (int i = 0; i < 16; i++)
		{
			SpawnParticle(i, explodeLocation, type);
		}
	}

	public ExplosionParticleComponent()
	{
		for (int i = 0; i < 16; i++)
		{
			ExplosionParticle item = new ExplosionParticle();
			m_ExplosionParticleList.Add(item);
		}
	}

	public void UpdateExplosionParticleComponent(float deltaTime)
	{
		bool flag = true;
		for (int i = 0; i < m_ExplosionParticleList.Count; i++)
		{
			m_ExplosionParticleList[i].Update(deltaTime);
			if (!m_ExplosionParticleList[i].IsDead)
			{
				flag = false;
			}
		}
		if (flag && m_Exploded)
		{
			m_FlagForDeletion = true;
		}
	}

	public void DrawExplosionParticleComponent(SpriteBatch spriteBatch, Vector2 offset)
	{
		if (!FlagForDeletion)
		{
			for (int i = 0; i < m_ExplosionParticleList.Count; i++)
			{
				m_ExplosionParticleList[i].WorldOffsetDraw(spriteBatch, AssetContainer.SpriteSheet2, m_ExplosionParticleList[i].vLocation + offset, m_ExplosionParticleList[i].scale, m_ExplosionParticleList[i].Rotation);
			}
		}
	}
}
