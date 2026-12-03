using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.Game.ParticleSystems;

internal class ParticleSystemController
{
	public GameObject m_ParentReference;

	public ParticleSystem m_ParticleSystem = new ParticleSystem(256);

	public bool m_AllowRotation = false;

	public bool m_FlagForDeletion;

	public bool m_BelongsToEnemy = false;

	public int m_InitialEmissionRate;

	public bool FlagForDeletion => m_FlagForDeletion && ZeroParticlesAlive();

	public void Reset()
	{
		m_ParticleSystem.emissionRate = 0;
		m_ParticleSystem.KillAllParticles();
		m_ParticleSystem.Reset();
		m_FlagForDeletion = true;
		m_BelongsToEnemy = false;
	}

	public void StopEmission()
	{
		m_ParticleSystem.emissionRate = 0;
	}

	public void StartEmission()
	{
	}

	private bool ZeroParticlesAlive()
	{
		return m_ParticleSystem.FreeParticlesCount == m_ParticleSystem.Particles.Count;
	}

	public void UpdateController(float _DeltaTime)
	{
		if (m_ParentReference != null)
		{
			m_ParticleSystem.origin = m_ParentReference.vLocation;
			if (m_AllowRotation)
			{
				m_ParticleSystem.rotation = m_ParentReference.Rotation;
			}
		}
		m_ParticleSystem.OnUpdate(_DeltaTime);
	}

	public void DrawController(SpriteBatch _PointSpriteBatch, Texture2D _SpriteSheet, Vector2 _Offset)
	{
		m_ParticleSystem.OnDrawWithOffset(_PointSpriteBatch, _SpriteSheet, _Offset);
	}
}
