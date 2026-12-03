using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.CampFire.TravellingMerchantObjectReveal.HeroGacha.Icon;

internal class NumberPopUp : GameObject
{
	private string NumberToDraw;

	private GameObject Highlight;

	private bool RollStopped;

	public NumberPopUp(int Index)
	{
		SetAllColours(ColourData.GreyBrownTextColour);
		NumberToDraw = Index.ToString() ?? "";
		vLocation.Y = -50f * Sengine.ScreenRatioUpwardsMultiplier.Y;
		vLocation.Y -= 18f * Sengine.ScreenRationReductionMultiplier.Y;
		scale = AssetContainer.TextBoxTextSize;
		Highlight = new GameObject();
		Highlight.DrawRect = Game1.WHitePixelRect;
		Highlight.scale = 20f;
		Highlight.vLocation.Y -= 4f;
		Highlight.SetDrawOriginToCentre();
		Highlight.SetAllColours(ColourData.MainGreen);
		Highlight.SetAlpha(0f);
		RollStopped = false;
	}

	public void GachaCompleteResetAlpha()
	{
		Highlight.SetAlpha(0f);
		RollStopped = false;
	}

	public void SetActive(bool _RollStopped)
	{
		RollStopped = _RollStopped;
		SetColours(TargetColoursOnly: false, 0.06f, ColourData.MainGreen.X, ColourData.MainGreen.Y, ColourData.MainGreen.Z, ColourData.GreyBrownTextColour.X, ColourData.GreyBrownTextColour.Y, ColourData.GreyBrownTextColour.Z);
		Highlight.SetAlpha(AlphaTargetOnly: false, 0.09f, 0.4f, 0f);
		if (RollStopped)
		{
			Highlight.SetAlpha(0.4f);
		}
	}

	public void UpdateNumberPopUp(float DeltaTime)
	{
		Highlight.UpdateColours(DeltaTime);
		UpdateColours(DeltaTime);
	}

	public void DrawNumberPopUp(Vector2 IconLocation, SpriteBatch pointspritebatch)
	{
		if (Highlight.fAlpha > 0f && !RollStopped)
		{
			Highlight.Draw(pointspritebatch, AssetContainer.SpriteSheet, vLocation + IconLocation);
		}
		TextFunctions.DrawJustifiedText(NumberToDraw, scale, vLocation + IconLocation, GetColour(), fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch);
	}
}
