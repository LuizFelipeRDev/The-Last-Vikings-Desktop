using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.Recruitment.Heroes.HeroIcons;

internal class HeroIconStar : GameObject
{
	public HeroIconStar(bool HasBeenEarned, int Index, bool StarIsGolden, bool IsForWeapons = false)
	{
		DrawRect = new Rectangle(912, 679, 5, 4);
		scale = 3f;
		SetDrawOriginToCentre();
		if (HeroIconFrame.FrameSize == 50f)
		{
			HeroIconFrame.FrameSize = 102f;
		}
		float num = HeroIconFrame.FrameSize * 0.5f;
		float num2 = HeroIconFrame.FrameSize / (float)(HeroIconStarContainer.MaxStars + 1);
		vLocation = new Vector2(0f - num + num2 + (float)Index * num2, (num - scale) * Sengine.ScreenRatioUpwardsMultiplier.Y);
		vLocation.Y -= 15f * Sengine.ScreenRatioUpwardsMultiplier.Y;
		if (IsForWeapons)
		{
			num2 = 11f;
			vLocation = new Vector2(0f - num + num2 + (float)Index * num2, (num - scale) * Sengine.ScreenRatioUpwardsMultiplier.Y);
			vLocation.Y -= 5f * Sengine.ScreenRatioUpwardsMultiplier.Y;
			vLocation.Y -= 30f * Sengine.UltraWideSreenUpwardsMultiplier;
			vLocation.Y += 30f;
		}
		if (!StarIsGolden)
		{
			SetAllColours(0f, 0f, 0f);
			fAlpha = 0.6f;
		}
	}

	public void UpdateHeroStar()
	{
	}

	public void DrawHeroStar(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, AssetContainer.UISheet, Offset);
	}
}
