using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.HeroInfo;

namespace TinyNiceVikings.TownMenu.MapViewer.Waves.Icons.SummaryScreen.Generic;

internal class RareFindsFrame : GameObject
{
	private GameObject frameText;

	private string Text;

	private Vector2 vscale;

	private RarefindsGrid rarefindsgrid;

	public RareFindsFrame(int TownID, int Wave, Player player, bool IsLandBattle, bool DrawAtNormalBrightness, ref HSData hsdata)
	{
		frameText = new GameObject();
		frameText.scale = AssetContainer.TextScaleFour;
		Text = Localization.GetText(2098);
		frameText.SetAllColours(ColourData.GreyTextColour);
		frameText.vLocation = new Vector2(-180f, -100f);
		DrawRect = Game1.WHitePixelRect;
		SetDrawOriginToCentre();
		vscale = new Vector2(380f, 200f);
		vLocation = new Vector2(5f, 450f);
		if (IsLandBattle)
		{
			vLocation.X = 0f - vLocation.X;
		}
		SetAllColours(ColourData.StandardDarkBGCenter);
		frameText.vLocation = new Vector2(0f, (0f - vscale.Y) * 0.5f);
		frameText.vLocation.Y += 20f;
		rarefindsgrid = new RarefindsGrid(TownID, Wave, player, IsLandBattle, ref hsdata);
		if (!DrawAtNormalBrightness)
		{
			frameText.SetAllColours(ColourData.GreyTextColour * ColourData.MultiplierForDarkeningColours);
			SetAllColours(ColourData.StandardDarkBGCenter * ColourData.MultiplierForDarkeningColours);
		}
	}

	public void UpdateRareFindsFrame(float DeltaTime)
	{
		rarefindsgrid.UpdateRarefindsGrid(DeltaTime);
	}

	public void DrawRareFindsFrame(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, AssetContainer.SpriteSheet, Offset, vscale);
		TextFunctions.DrawJustifiedText(Text, AssetContainer.TextBoxTextSize, frameText.vLocation + Offset + vLocation, frameText.GetColour(), frameText.fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch);
		rarefindsgrid.DrawRarefindsGrid(pointspritebatch, Offset + vLocation);
	}
}
