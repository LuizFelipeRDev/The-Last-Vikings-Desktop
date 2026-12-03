using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.LandBattles.LevlledButtons;

internal class WoodenTextHandler
{
	private string TopString;

	private GameObject Top_StringGO;

	private string BottomString;

	private GameObject Bottom_StringGO;

	public WoodenTextHandler(LevellButtonType levelbuttontype, float _Scale, Player player)
	{
		Top_StringGO = new GameObject();
		Top_StringGO.scale = AssetContainer.TextBoxTextSize;
		Top_StringGO.SetAllColours(ColourData.GoldTextColour);
		Top_StringGO.vLocation = new Vector2(0f, -15f * _Scale * Sengine.ScreenRatioUpwardsMultiplier.Y);
		Bottom_StringGO = new GameObject();
		Bottom_StringGO.scale = AssetContainer.TextBoxTextSize;
		Bottom_StringGO.vLocation = new Vector2(15f * _Scale, 12f * _Scale * Sengine.ScreenRatioUpwardsMultiplier.Y);
		switch (levelbuttontype)
		{
		case LevellButtonType.SiegeTower_MoreHeroes:
			TopString = Localization.GetText(880);
			BottomString = "x" + player.siegetowerstatus.GetNumberOfHeroesThatCanBeDeployed();
			break;
		case LevellButtonType.SiegeTower_MoreRecruits:
			BottomString = "x" + player.siegetowerstatus.GetNumberOfTroopsThatCanBeDeployed();
			TopString = Localization.GetText(881);
			break;
		case LevellButtonType.SiegeTower_MoreBarSpeed:
			TopString = Localization.GetText(882);
			BottomString = Localization.GetText(883) + player.siegetowerstatus.GetAttackStratgists_BarSpeedUpgradePurchased() + "/99";
			break;
		case LevellButtonType.SiegeTower_TrainTroops:
			TopString = Localization.GetText(884);
			BottomString = Localization.GetText(883) + player.siegetowerstatus.getTrainingRoomUpgradePurchased() + "/99";
			break;
		}
	}

	public void UpdateWoodenTextHandler()
	{
	}

	public void DrawWoodenTextHandler(SpriteBatch pointspritebatch, Vector2 Position)
	{
		TextFunctions.DrawJustifiedText(TopString, Top_StringGO.scale, Top_StringGO.vLocation + Position, Top_StringGO.GetColour(), Top_StringGO.fAlpha, AssetContainer.PixelFont, pointspritebatch);
		TextFunctions.DrawTextWithDropShadow(BottomString, Bottom_StringGO.scale, Bottom_StringGO.vLocation + Position, Bottom_StringGO.GetColour(), Bottom_StringGO.fAlpha, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: true);
	}
}
