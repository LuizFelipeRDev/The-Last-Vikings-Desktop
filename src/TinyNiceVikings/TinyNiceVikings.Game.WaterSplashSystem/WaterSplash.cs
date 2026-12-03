using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.Game.WaterSplashSystem;

internal class WaterSplash : AnimatedGameObject
{
	private bool m_IsDead = false;

	public bool IsDead()
	{
		return m_IsDead;
	}

	public void SetUpWaterSplash()
	{
		m_IsDead = false;
		SetUpAnimation(new Rectangle(899, 95, 24, 13), 5, StartOnRandomFrame: false, 0.15f, 0.15f, Game1.Rnd);
		PlayOnlyOnce = true;
		SetDrawOriginToCentre();
	}

	public void UpdateWaterSplash(float deltaTime)
	{
		UpdateAnimation(deltaTime);
		if (Frame >= GetMaxFrames())
		{
			m_IsDead = true;
		}
	}

	public void DrawWaterSplash(SpriteBatch pointspritebatch)
	{
		if (!m_IsDead)
		{
			WorldOffsetDistanceDraw(pointspritebatch, AssetContainer.SpriteSheet2, CheckCull: true, UseZDepthForScale: false, XOnly: true, YOnly: true, SceneData.PixelScale);
		}
	}
}
