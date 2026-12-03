using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.VikingCharacters;

namespace TinyNiceVikings.LandBattles.SiegeTower.UpgadeSiegeTower.ManagerSiegeTowerView.StatusAndUpgradesPage.ArmySummary;

internal class ArmyUnitSummary
{
	private Character character;

	private GameObject TextObj;

	private string StringOne;

	private string StringTwo;

	public Vector2 vLocation;

	private static GameObject GCL;

	public ArmyUnitSummary(Player player, bool Hero, float BlackBarLoc)
	{
		if (GCL == null)
		{
			GCL = new GameObject();
			GCL.SetAllColours(ColourData.GreyTextColour);
		}
		Texture2D DrawWithThisTexture = AssetContainer.PeopleSheet;
		vLocation.Y = BlackBarLoc + 70f;
		if (!Hero)
		{
			character = GetViking.GetRandomViking(3f, useWorldOffsetDraw: false);
		}
		else
		{
			character = new Character(HeroData.GetHeroPortraitRectangle(HEROTYPE.EricBloodaxe, ref DrawWithThisTexture), Game1.Rnd, SceneData.PixelScale);
		}
		character.SetTextureToUse(DrawWithThisTexture);
		character.vLocation = new Vector2(0f, 0f);
		character.TargetLocation = character.vLocation;
		TextObj = new GameObject();
		TextObj.SetAllColours(ColourData.GoldTextColour);
		TextObj.scale = AssetContainer.TextScaleFour;
		if (Hero)
		{
			StringOne = Localization.GetText(819);
			StringTwo = "x" + player.siegetowerstatus.GetNumberOfHeroesThatCanBeDeployed();
			vLocation.X = 330f;
		}
		else
		{
			StringOne = Localization.GetText(820);
			StringTwo = "x" + player.siegetowerstatus.GetNumberOfTroopsThatCanBeDeployed();
			vLocation.X = 80f;
		}
	}

	public void DrawArmyUnitSummary(SpriteBatch pointspritebatch, Vector2 Offset, bool Drawheading = false)
	{
		character.DrawCharacterWithInternalTexturePointer(pointspritebatch, AssetContainer.RevisedPixelFont, Offset + vLocation);
		TextFunctions.DrawTextWithDropShadow(StringOne, AssetContainer.TextScaleFour, Offset + vLocation + new Vector2(-40f, 0f - (80f + 20f * Sengine.ScreenRatioUpwardsMultiplier.Y)), TextObj.GetColour(), TextObj.fAlpha, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
		TextFunctions.DrawTextWithDropShadow(StringTwo, AssetContainer.TextScaleSix, Offset + vLocation + new Vector2(25f, -38f * Sengine.ScreenRatioUpwardsMultiplier.Y), TextObj.GetColour(), TextObj.fAlpha, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
		if (Drawheading)
		{
			TextFunctions.DrawTextWithDropShadow(Localization.GetText(821), AssetContainer.TextBoxTextSize, Offset + new Vector2(10f, vLocation.Y - 140f), GCL.GetColour(), TextObj.fAlpha, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
		}
	}
}
