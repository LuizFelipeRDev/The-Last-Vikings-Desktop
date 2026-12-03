using Microsoft.Xna.Framework;

namespace TinyNiceVikings.Game.EnemyAttacks.EnemyProjectileComponent;

internal class TrailParticleData
{
	public Vector4 m_Color;

	public bool m_WillScaleDown = false;

	public TrailParticleData(Vector4 color, bool willScaleDown)
	{
		m_Color = new Vector4(color.X, color.Y, color.Z, color.W);
		m_WillScaleDown = willScaleDown;
	}
}
