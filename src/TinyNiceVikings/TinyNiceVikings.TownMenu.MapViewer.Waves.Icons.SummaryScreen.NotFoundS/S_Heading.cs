using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.MapViewer.Waves.Icons.SummaryScreen.NotFoundS;

internal class S_Heading : GameObject
{
	private string MainHeading;

	private GameObject BG;

	private Vector2 BGScale;

	public S_Heading(bool LandBattle, float WidthOfFrameWithoutHeading, bool ForceCentreJustify = false, bool IsUnlocked = true)
	{
		float num = 20f;
		BG = new GameObject();
		if (ForceCentreJustify)
		{
			BGScale = new Vector2(WidthOfFrameWithoutHeading, 590f);
			vLocation = new Vector2(0f, 110f);
		}
		else
		{
			BGScale = new Vector2(WidthOfFrameWithoutHeading * 0.5f, 590f);
			BGScale.X -= num;
			vLocation = new Vector2(WidthOfFrameWithoutHeading * 0.25f, 110f);
		}
		BG.DrawRect = Game1.WHitePixelRect;
		BG.SetDrawOriginToCentre();
		BG.vLocation.Y = 235f;
		BG.SetAlpha(0.1f);
		SetAllColours(ColourData.GoldTextColour);
		scale = AssetContainer.TextScaleSix;
		if (LandBattle)
		{
			MainHeading = Localization.GetText(2079);
			BG.vLocation.X -= num * 0.25f;
		}
		else
		{
			MainHeading = Localization.GetText(2080);
			vLocation.X *= -1f;
			BG.vLocation.X += num * 0.25f;
		}
		if (!IsUnlocked)
		{
			Darken();
		}
	}

	public void SetBGToGreen()
	{
		BG.SetAllColours(0.8f, 1f, 0.8f);
		BG.SetAlpha(0.3f);
	}

	public void Darken()
	{
		SetAllColours(ColourData.GoldTextColour * ColourData.MultiplierForDarkeningColours);
	}

	public void SetText(string TextToDraw)
	{
		MainHeading = TextToDraw;
	}

	public void DrawS_Heading(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		BG.Draw(pointspritebatch, AssetContainer.SpriteSheet, vLocation + Offset, BGScale);
		TextFunctions.DrawJustifiedText(MainHeading, scale, vLocation + Offset, GetColour(), fAlpha, AssetContainer.PixelFont, pointspritebatch);
	}
}
