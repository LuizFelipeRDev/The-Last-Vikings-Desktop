using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.Events.RewardsScreen.RewardVerify;

internal class WaitingText : GameObject
{
	private string YoTextMama;

	public WaitingText()
	{
		SetAllColours(ColourData.MainGreen);
		scale = AssetContainer.TextBoxTextSize;
		YoTextMama = Localization.GetText(24);
		vLocation = new Vector2(600f, 500f);
	}

	public void UpdateWaitingText(float DeltaTime)
	{
		AlphaCycle(0.8f, 1f, 0.8f);
	}

	public void DrawWaitingText(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		TextFunctions.DrawTextWithDropShadow(YoTextMama, scale, vLocation + Offset, GetColour(), fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
	}
}
