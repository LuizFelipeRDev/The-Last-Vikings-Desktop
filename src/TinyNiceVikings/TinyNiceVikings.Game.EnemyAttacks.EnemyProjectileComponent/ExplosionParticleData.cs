using Microsoft.Xna.Framework;

namespace TinyNiceVikings.Game.EnemyAttacks.EnemyProjectileComponent;

internal class ExplosionParticleData
{
	public Vector4 m_Color;

	public float m_Scale;

	public Rectangle m_DrawRect;

	public ExplosionParticleData(Rectangle drawRect, float scale, Vector4 color)
	{
		m_DrawRect = drawRect;
		m_Scale = scale;
		m_Color = color;
	}
}
