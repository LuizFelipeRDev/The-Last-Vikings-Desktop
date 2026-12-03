using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.LandBattles.SiegeTower.UpgadeSiegeTower.ManagerSiegeTowerView.StatusFrame;

internal class StatusPageFrameHeading : GameObject
{
	private string HeadingString;

	public StatusPageFrameHeading(SiegeTowerPage towerpage)
	{
		switch (towerpage)
		{
		case SiegeTowerPage.Heroes:
			HeadingString = Localization.GetText(809);
			break;
		case SiegeTowerPage.Troops:
			HeadingString = Localization.GetText(810);
			break;
		case SiegeTowerPage.Strategists:
			HeadingString = Localization.GetText(811);
			break;
		case SiegeTowerPage.Training:
			HeadingString = Localization.GetText(812);
			break;
		}
		vLocation = new Vector2(0f, -60f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		scale = AssetContainer.TextScaleFour;
		SetAllColours(ColourData.GoldTextColour);
	}

	public void UpdateStatusPageFrameHeading(float DeltaTime)
	{
	}

	public void DrawStatusPageFrameHeading(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		TextFunctions.DrawJustifiedText(HeadingString, scale, vLocation + Offset, GetColour(), fAlpha, AssetContainer.PixelFont, pointspritebatch);
	}
}
