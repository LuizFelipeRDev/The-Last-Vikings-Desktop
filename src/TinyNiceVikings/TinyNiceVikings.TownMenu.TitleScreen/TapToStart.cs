using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.TitleScreen;

internal class TapToStart : GameObject
{
	private float Timer;

	private bool FadingIn;

	private float WaitTimer;

	public TapToStart()
	{
		vLocation = new Vector2(512f, 700f);
		scale = AssetContainer.TextBoxTextSize;
		FadingIn = true;
		WaitTimer = 3f;
		SetAllColours(ColourData.GoldTextColour);
		SetAlpha(AlphaTargetOnly: false, 0.5f, 0f, 1f);
	}

	public void UpdateTapToStart(float DeltaTime)
	{
		WaitTimer -= DeltaTime;
		if (WaitTimer <= 0f)
		{
			if (FadingIn && fAlpha == 1f)
			{
				FadingIn = false;
			}
			if (!FadingIn)
			{
				AlphaCycle(0.5f, 1f, 0.7f);
			}
			UpdateColours(DeltaTime);
		}
	}

	public void DrawTapToStart(SpriteBatch pointspritebatch)
	{
		if (WaitTimer <= 0f)
		{
			TextFunctions.DrawJustifiedText(Localization.GetText(1489), scale, vLocation, GetColour(), fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: false, Uppercase: true);
		}
	}
}
