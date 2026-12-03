using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using SEngine.Text;
using TinyNiceVikings.BeachBattle.Barricade;
using TinyNiceVikings.Game.World.Data;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.MapViewer.Waves.Icons.SummaryScreen.SeaS;

internal class BarricadeHealth : GameObject
{
	public ParagraphTeletext paragraph;

	private GameObject whiteboxframe;

	private Vector2 WhiteBoxvScale;

	private GameObject TextClr;

	private string TextToWrite;

	private GameObject FlagOrSword;

	public BarricadeHealth(RelicStatus relicstatus, int TownID, int Wave)
	{
		bool flag = true;
		whiteboxframe = new GameObject();
		whiteboxframe.DrawRect = Game1.WHitePixelRect;
		whiteboxframe.SetDrawOriginToCentre();
		whiteboxframe.SetAllColours(ColourData.StandardDarkBGCenter);
		if (flag)
		{
			whiteboxframe.vLocation = new Vector2(3f, 0f);
			WhiteBoxvScale = new Vector2(370f, 30f);
		}
		else
		{
			WhiteBoxvScale = new Vector2(190f, 70f);
			whiteboxframe.vLocation = new Vector2(45f, 12f);
		}
		paragraph = new ParagraphTeletext(DrawWithaFrame: false);
		if (relicstatus.BarricadeHealthRemaining <= 0)
		{
			TextToWrite = Localization.GetText(2077);
			SetAllColours(ColourData.MainGreen);
		}
		else
		{
			TextToWrite = Localization.GetText(2078) + relicstatus.BarricadeHealthRemaining + "/" + BarricadeSmashData.GetDefaultBarricadeSmashCounter((TownName)TownID, Wave);
			SetAllColours(ColourData.MainRed);
		}
		string tgtLength = "XXXXXXXXXXXXX";
		if (flag)
		{
			tgtLength = "XXXXXXXXXXXXXXXXXXXXXXXXXXXXX";
			TextClr = new GameObject();
			TextClr.SetAllColours(ColourData.GreyTextColour);
		}
		paragraph.SetUpParagraph(Vector2.Zero, 0f, AssetContainer.RevisedPixelFont, AssetContainer.TextBoxTextSize, TextToWrite, tgtLength, drawWithFrame: false);
		paragraph.linemaker.SetAllColours(ColourData.GreyTextColour);
		if (relicstatus.BarricadeHealthRemaining <= 0)
		{
			paragraph.linemaker.SetAllColours(ColourData.MainGreen);
		}
		paragraph.AutoCompleteParagraph();
		vLocation = new Vector2(0f, 145f);
		if (flag)
		{
			vLocation.Y += 7f;
		}
	}

	public void UpdateBarricadeHealth(float DeltaTime)
	{
	}

	public void DrawBarricadeHealth(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		whiteboxframe.Draw(pointspritebatch, AssetContainer.SpriteSheet, Offset + vLocation + whiteboxframe.vLocation, WhiteBoxvScale);
		if (TextClr == null)
		{
			paragraph.DrawParagraphTeletext(AssetContainer.RevisedPixelFont, pointspritebatch, Offset + vLocation);
		}
		else
		{
			TextFunctions.DrawJustifiedText(TextToWrite, AssetContainer.TextBoxTextSize, Offset + vLocation + whiteboxframe.vLocation, TextClr.GetColour(), TextClr.fAlpha, AssetContainer.PixelFont, pointspritebatch);
		}
	}
}
