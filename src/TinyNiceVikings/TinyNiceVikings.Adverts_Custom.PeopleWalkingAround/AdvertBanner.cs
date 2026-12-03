using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;

namespace TinyNiceVikings.Adverts_Custom.PeopleWalkingAround;

internal class AdvertBanner : GameObject
{
	public AdvertBanner()
	{
		vLocation = new Vector2(20f, 768f - 60f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		SetAllColours(1f, 0.5f, 0f);
	}

	public void UpdateAdvertBanner(float DeltaTime)
	{
		AlphaCycle(1f, 1f, 0.5f);
		UpdateColours(DeltaTime);
	}

	public void DrawAdvertBanner(SpriteBatch pointspritebatch)
	{
		TextFunctions.DrawTextWithDropShadow(Localization.GetText(56), AssetContainer.TextScaleFive, vLocation, GetColour(), fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
	}
}
