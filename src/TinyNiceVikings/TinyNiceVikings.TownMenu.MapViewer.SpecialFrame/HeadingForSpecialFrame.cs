using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.TownMenu.ReturnFromRaid;

namespace TinyNiceVikings.TownMenu.MapViewer.SpecialFrame;

internal class HeadingForSpecialFrame : GameObject
{
	private string Name;

	public HeadingForSpecialFrame(RETURNFROMRAID_STATE _returnfromraidstate)
	{
		SetAllColours(ColourData.BrownTextColour.X, ColourData.BrownTextColour.Y, ColourData.BrownTextColour.Z);
		switch (_returnfromraidstate)
		{
		case RETURNFROMRAID_STATE.Frame_ReturnFromBattleMapView:
			Name = Localization.GetText(2111);
			break;
		case RETURNFROMRAID_STATE.Frame_GoToBattleMapView:
			Name = Localization.GetText(2112);
			break;
		case RETURNFROMRAID_STATE.Frame_NewWeapon:
			Name = Localization.GetText(2113);
			break;
		case RETURNFROMRAID_STATE.Frame_NewHero:
			Name = Localization.GetText(2114);
			break;
		case RETURNFROMRAID_STATE.Frame_HeroXP:
			Name = Localization.GetText(2115);
			break;
		case RETURNFROMRAID_STATE.Frame_Recruits:
			Name = Localization.GetText(2116);
			break;
		case RETURNFROMRAID_STATE.EventsResults:
			Name = Localization.GetText(2117);
			break;
		case RETURNFROMRAID_STATE.Frame_NewLBPower:
			Name = Localization.GetText(2118);
			break;
		}
		scale = 5f;
		vLocation = new Vector2(0f, 40f * Sengine.ScreenRatioUpwardsMultiplier.Y);
	}

	public void DrawHeadingForSpecialFrame(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		TextFunctions.DrawJustifiedText(Name, scale, Offset + vLocation * new Vector2(1f, Sengine.UltraWideSreenDownardsMultiplier), GetColour(), 1f, AssetContainer.PixelFont, pointspritebatch);
	}
}
