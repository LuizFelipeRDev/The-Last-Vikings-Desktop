using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.Game.EnemyAttacks.EnemyProjectileComponent;

internal class TrailParticleComponent
{
	private List<TrailParticle> m_TrailObjectList = new List<TrailParticle>();

	private float m_FadeTime;

	private TrailParticleData m_TrailParticleData;

	private float m_SpawnTimer;

	private float m_SpawnTime;

	private GameObject m_ParentReference = null;

	private int m_CurrentSpawnIndex;

	private const int m_MaxParticleCount = 32;

	private bool m_FlagForDeletion;

	public bool m_PreDraw = true;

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

	public TrailParticleComponent()
	{
		for (int i = 0; i < 32; i++)
		{
			TrailParticle item = new TrailParticle();
			m_TrailObjectList.Add(item);
		}
	}

	public void Initialize(GameObject gameObject, float spawnInterval = 0.1f, float fadeTime = 1f, TRAIL_PARTICLE_TYPE trailParticleType = TRAIL_PARTICLE_TYPE.DEFAULT)
	{
		m_PreDraw = true;
		m_ParentReference = gameObject;
		m_FlagForDeletion = false;
		m_SpawnTimer = 0f;
		m_SpawnTime = spawnInterval;
		m_FadeTime = fadeTime;
		m_CurrentSpawnIndex = 0;
		m_TrailParticleData = TrailParticleData_Getter.GetTrailParticleData(trailParticleType);
		for (int i = 0; i < 32; i++)
		{
			m_TrailObjectList[i].SetAllColours(m_TrailParticleData.m_Color.X, m_TrailParticleData.m_Color.Y, m_TrailParticleData.m_Color.Z);
			m_TrailObjectList[i].fAlpha = (m_TrailObjectList[i].fTargetAlpha = 0f);
		}
	}

	public void Reset()
	{
		m_CurrentSpawnIndex = 0;
	}

	public void SetScale(float scale)
	{
		for (int i = 0; i < m_TrailObjectList.Count; i++)
		{
			m_TrailObjectList[i].scale = scale;
		}
	}

	public bool AllParticles_Inactive()
	{
		bool result = true;
		for (int i = 0; i < m_TrailObjectList.Count; i++)
		{
			if (m_TrailObjectList[i].fAlpha > 0f)
			{
				result = false;
				break;
			}
		}
		return result;
	}

	public void SetZDepth(float zDepth)
	{
		for (int i = 0; i < m_TrailObjectList.Count; i++)
		{
			m_TrailObjectList[i].SetZDepth(zDepth);
		}
	}

	public void UpdateTrailParticleComponent(float deltaTime)
	{
		if (!FlagForDeletion)
		{
			if (m_SpawnTimer >= m_SpawnTime)
			{
				m_CurrentSpawnIndex %= m_TrailObjectList.Count;
				SpawnTrailParticle(m_ParentReference);
				m_CurrentSpawnIndex++;
				m_SpawnTimer -= m_SpawnTime;
			}
			m_SpawnTimer += deltaTime;
		}
		for (int i = 0; i < m_TrailObjectList.Count; i++)
		{
			m_TrailObjectList[i].UpdateColours(deltaTime);
		}
	}

	public void DrawTrailParticleComponent(SpriteBatch spriteBatch, Vector2 offset)
	{
		for (int i = 0; i < m_TrailObjectList.Count; i++)
		{
			m_TrailObjectList[i].DrawTrailParticle(spriteBatch, offset);
		}
	}

	public void DrawTrailParticleComponent_WorldOffsetDistanceDraw(SpriteBatch spriteBatch, Vector2 offset)
	{
		if (!FlagForDeletion)
		{
			for (int i = 0; i < m_TrailObjectList.Count; i++)
			{
				m_TrailObjectList[i].WorldOffsetDistanceDraw(spriteBatch, AssetContainer.SpriteSheet2, CheckCull: false);
			}
		}
	}

	public void DrawTrailParticleComponent_WorldOffsetDraw(SpriteBatch spriteBatch, Vector2 offset)
	{
		if (!FlagForDeletion)
		{
			for (int i = 0; i < m_TrailObjectList.Count; i++)
			{
				m_TrailObjectList[i].WorldOffsetDraw(spriteBatch, AssetContainer.SpriteSheet2, m_TrailObjectList[i].vLocation + offset, m_TrailObjectList[i].scale, m_TrailObjectList[i].Rotation);
			}
		}
	}

	private void SpawnTrailParticle(GameObject particleObject)
	{
		m_TrailObjectList[m_CurrentSpawnIndex].fAlpha = (m_TrailObjectList[m_CurrentSpawnIndex].fTargetAlpha = m_TrailParticleData.m_Color.W);
		m_TrailObjectList[m_CurrentSpawnIndex].SetAlpha(AlphaTargetOnly: true, m_FadeTime, m_TrailObjectList[m_CurrentSpawnIndex].fAlpha, 0f);
		m_TrailObjectList[m_CurrentSpawnIndex].vLocation = particleObject.vLocation;
		m_TrailObjectList[m_CurrentSpawnIndex].Rotation = particleObject.Rotation;
		m_TrailObjectList[m_CurrentSpawnIndex].DrawRect = particleObject.DrawRect;
		m_TrailObjectList[m_CurrentSpawnIndex].scale = particleObject.scale;
		m_TrailObjectList[m_CurrentSpawnIndex].SetDrawOriginToCentre();
		m_TrailObjectList[m_CurrentSpawnIndex].SetZDepth(particleObject.Z_Depth);
		m_TrailObjectList[m_CurrentSpawnIndex].m_PreDraw = m_PreDraw;
	}
}
