using Microsoft.Xna.Framework;
using SEngine;

namespace TinyNiceVikings.Game.EnemyAttacks.EnemyProjectileComponent;

internal class ExplosionParticle : GameObject
{
	private Vector2 m_Velocity = Vector2.Zero;

	private Vector2 m_Acceleration = Vector2.Zero;

	private float m_LifeTime;

	private bool m_IsDead;

	public bool IsDead => m_IsDead;

	public void InitializeExplosionParticle(Vector2 spawnLocation, Vector2 velocity, Vector2 acceleration, float lifeTime = 1f)
	{
		vLocation = spawnLocation;
		m_Velocity = velocity;
		m_Acceleration = acceleration;
		m_LifeTime = lifeTime;
		SetAlpha(AlphaTargetOnly: false, m_LifeTime, 1f, 0f);
		SetColours(TargetColoursOnly: false, m_LifeTime * 0.5f, 1f, 1f, 1f, 0.4f, 0.4f, 0.4f);
		m_IsDead = false;
	}

	public void Update(float deltaTime)
	{
		if (fAlpha <= 0f || m_LifeTime <= 0f)
		{
			m_IsDead = true;
			m_Velocity = Vector2.Zero;
			m_Acceleration = Vector2.Zero;
		}
		UpdateColours(deltaTime);
		m_Velocity += m_Acceleration * deltaTime;
		vLocation += m_Velocity * deltaTime;
		m_LifeTime -= deltaTime;
	}
}
