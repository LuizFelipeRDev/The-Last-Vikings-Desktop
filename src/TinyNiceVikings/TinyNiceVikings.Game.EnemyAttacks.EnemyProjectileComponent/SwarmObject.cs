using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Objects;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.Game.EnemyAttacks.EnemyProjectileComponent;

internal class SwarmObject : AnimatedGameObject
{
	public bool m_PreDraw = true;

	private DualSinOscillator m_DualSinOscillator;

	public Vector2 m_Velocity;

	public SwarmObject()
	{
		m_DualSinOscillator = new DualSinOscillator((float)Game1.Rnd.Next(20, 50) * 0.01f, (float)Game1.Rnd.Next(20, 50) * 0.01f, SceneData.PixelScale * 20f, SceneData.PixelScale * 20f);
		m_PreDraw = false;
	}

	public void Reset()
	{
		m_Velocity = Vector2.Zero;
	}

	public void DrawSwarmObject(SpriteBatch spriteBatch, Vector2 offset)
	{
		if (m_PreDraw)
		{
			WorldOffsetDistanceDraw(spriteBatch, AssetContainer.SpriteSheet2, CheckCull: false);
		}
		else
		{
			WorldOffsetDraw(spriteBatch, AssetContainer.SpriteSheet2, vLocation + offset + m_DualSinOscillator.CurrentOffset, scale, Rotation);
		}
	}

	public void UpdateSwarmObject(float _DeltaTime)
	{
		m_DualSinOscillator.UpdateDualSinOscillator(_DeltaTime);
		vLocation += m_Velocity * _DeltaTime;
	}
}
