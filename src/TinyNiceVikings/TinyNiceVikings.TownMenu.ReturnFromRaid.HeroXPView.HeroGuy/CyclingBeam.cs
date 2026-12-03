using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.ReturnFromRaid.HeroXPView.HeroGuy;

internal class CyclingBeam : GameObject
{
	private int ExtraY;

	private float AnimationTimer;

	private static float SnimationTimeMax = 0.2f;

	public CyclingBeam(float ParentScale)
	{
		DrawRect = new Rectangle(278, 1, 33, 29);
		SetDrawOriginToCentre();
		DrawOrigin.Y = DrawRect.Height;
		scale = ParentScale;
	}

	public void UpdateCyclingBeam(float DeltaTime)
	{
		AnimationTimer -= DeltaTime;
		if (AnimationTimer < 0f)
		{
			AnimationTimer = SnimationTimeMax;
			ExtraY++;
			if (ExtraY > 3)
			{
				ExtraY = 0;
			}
			DrawRect.Y = 1 + ExtraY;
		}
		fAlpha = 0.7f;
	}

	public void DrawCyclingBeam(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		float num = Offset.Y - (HeroXPPortraitManager.HeroGap + 30f);
		while (Offset.Y > num)
		{
			Draw(pointspritebatch, AssetContainer.UISheetTwo, Offset);
			Offset.Y -= (float)DrawRect.Height * scale * Sengine.ScreenRatioUpwardsMultiplier.Y;
		}
	}
}
