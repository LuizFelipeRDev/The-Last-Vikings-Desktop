using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.Game.World.Weather;

internal class RainManager
{
	private bool IsActive;

	private GameObject FullScreenRainDarkenner;

	private RainEffect raineffect;

	public RainManager()
	{
		raineffect = new RainEffect();
		FullScreenRainDarkenner = new GameObject();
		FullScreenRainDarkenner.SetAllColours(0f, 0.2f, 0.1f);
		FullScreenRainDarkenner.DrawRect = Game1.WHitePixelRect;
		FullScreenRainDarkenner.SetAlpha(0f);
	}

	public void ActivateRain()
	{
		FullScreenRainDarkenner.SetAlpha(AlphaTargetOnly: true, 1f, 0f, 0.3f);
		IsActive = true;
		raineffect.ActivateRainEffect();
	}

	public void DeactivateRain()
	{
		FullScreenRainDarkenner.SetAlpha(AlphaTargetOnly: true, 1f, 0f, 0f);
		raineffect.DeactivateRainEffect();
	}

	public void UpdateRainManager(float DeltaTime)
	{
		if (IsActive)
		{
			FullScreenRainDarkenner.UpdateColours(DeltaTime);
			raineffect.UpdateRainEffect(DeltaTime);
			if (!raineffect.IsActive && FullScreenRainDarkenner.fAlpha == 0f)
			{
				IsActive = false;
			}
		}
	}

	public void DrawRainManager(SpriteBatch pointspritebatch)
	{
		if (IsActive)
		{
			FullScreenRainDarkenner.Draw(pointspritebatch, AssetContainer.SpriteSheet, Vector2.Zero, Sengine.ReferenceScreenRes);
			raineffect.DrawRainEffect(pointspritebatch);
		}
	}
}
