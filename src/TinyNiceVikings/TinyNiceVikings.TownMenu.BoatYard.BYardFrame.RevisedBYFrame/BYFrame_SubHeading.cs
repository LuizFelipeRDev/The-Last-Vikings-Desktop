using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.BoatYard.BYardFrame.RevisedBYFrame;

internal class BYFrame_SubHeading
{
	private string Heading;

	private GameObject HeadingObj;

	public BYFrame_SubHeading(SetOrBoatChecker seatorboatcost, float FrameTopY)
	{
		Heading = Localization.GetText(436);
		HeadingObj = new GameObject();
		HeadingObj.scale = AssetContainer.TextScaleFour;
		HeadingObj.SetAllColours(ColourData.GoldTextColour);
		HeadingObj.vLocation.X = 512f;
		HeadingObj.vLocation.Y = FrameTopY + 48f * Sengine.ScreenRatioUpwardsMultiplier.Y;
		if (!seatorboatcost.CurrentBoatAtMaxSeats)
		{
			Heading = Localization.GetText(2173);
		}
	}

	public void DrawHeading(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		TextFunctions.DrawJustifiedText(Heading, HeadingObj.scale, HeadingObj.vLocation + Offset, HeadingObj.GetColour(), HeadingObj.fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: false, Uppercase: true);
	}
}
