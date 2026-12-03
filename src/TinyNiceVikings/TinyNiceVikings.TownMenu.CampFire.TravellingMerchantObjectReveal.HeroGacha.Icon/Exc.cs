using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.CampFire.TravellingMerchantObjectReveal.HeroGacha.Icon;

internal class Exc : GameObject
{
	private GameObject EXText;

	public Exc()
	{
		DrawRect = new Rectangle(129, 160, 11, 11);
		SetAllColours(0.2f, 0.6f, 0.2f);
		SetAlpha(0.8f);
		scale = 3f;
		vLocation = new Vector2(-52f, -52f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		EXText = new GameObject();
	}

	public void UpdateExc(float DeltaTime)
	{
		EXText.ColourCycle(0.4f, 1f, 1f, 1f, 14f / 51f, 0.96862745f, 0.23921569f);
		EXText.AlphaCycle(0.2f, 1f, 0.6f);
		EXText.UpdateColours(DeltaTime);
	}

	public void DreawExc(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, AssetContainer.UISheet, Offset);
		TextFunctions.DrawTextWithDropShadow("EX", AssetContainer.TextBoxTextSize, Offset + new Vector2(-48f, -48f * Sengine.ScreenRatioUpwardsMultiplier.Y), Color.White, EXText.fAlpha, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
	}
}
