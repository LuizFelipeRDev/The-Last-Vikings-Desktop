using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.Game.EnemyAttacks.EnemyProjectileComponent;

internal class TrailParticle : GameObject
{
	public bool m_PreDraw = true;

	public TrailParticle()
	{
		m_PreDraw = true;
	}

	public void DrawTrailParticle(SpriteBatch spriteBatch, Vector2 offset)
	{
		if (m_PreDraw)
		{
			WorldOffsetDistanceDraw(spriteBatch, AssetContainer.SpriteSheet2, CheckCull: false);
		}
		else
		{
			WorldOffsetDraw(spriteBatch, AssetContainer.SpriteSheet2, vLocation + offset, scale, Rotation);
		}
	}
}
