using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.Gashapon.BlackHandGachaGenerator;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.Network.Events;
using TinyNiceVikings.Pets.InGame;
using TinyNiceVikings.Pets.InGame.PetDataStuff;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings.Events.RewardsScreen;

internal class TieredEntryHeading
{
	private GameObject TargetRankTextOBJ;

	private string TargetRank;

	private GameObject ObjectTypeHeading;

	private string ObjectTypeHeadingString;

	private GameObject ObjectDescription;

	private string ObjectDescriptionString;

	private bool BlockHeading;

	public TieredEntryHeading(EventReard_GachaContainer reward, bool IsTeirReard)
	{
		BlockHeading = false;
		float x = -200f;
		TargetRankTextOBJ = new GameObject();
		TargetRankTextOBJ.vLocation = new Vector2(x, 0f);
		TargetRankTextOBJ.scale = AssetContainer.TextScaleFive;
		if (!IsTeirReard)
		{
			TargetRank = reward.Rank_Or_TokenCount + Localization.GetText(228);
		}
		else if (reward.Rank_Or_TokenCount == -1)
		{
			TargetRank = Localization.GetText(229);
		}
		else
		{
			TargetRank = string.Format(Localization.GetText(230), reward.Rank_Or_TokenCount);
		}
		ObjectTypeHeading = new GameObject();
		ObjectTypeHeading.vLocation = new Vector2(x, 45f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		ObjectTypeHeading.SetAllColours(ColourData.GoldTextColour);
		ObjectTypeHeading.scale = AssetContainer.TextScaleFour;
		ObjectTypeHeadingString = GachaPair.GetGachaTyoeToString(reward.gachapair.GetGachaType(), reward.gachapair.loottype);
		if (reward.gachapair.GetGachaType() == GACHATYPE.PetToken)
		{
			ObjectTypeHeadingString = PetData.GetPetNameToString((PETTYPE)reward.gachapair.CountOrIndex) + Localization.GetText(422);
		}
		ObjectDescription = new GameObject();
		ObjectDescription.vLocation = new Vector2(x, 80f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		ObjectDescription.scale = AssetContainer.TextScaleFour;
		ObjectDescription.SetAllColours(ColourData.GoldTextColour);
		if (reward.gachapair.GetGachaType() == GACHATYPE.Resource || reward.gachapair.GetGachaType() == GACHATYPE.Gold)
		{
			ObjectDescriptionString = "x " + reward.gachapair.CountOrIndex;
		}
		else if (reward.gachapair.GetGachaType() == GACHATYPE.Hero)
		{
			ObjectDescriptionString = HeroNames.GetHeroTypeToString((HEROTYPE)reward.gachapair.CountOrIndex);
		}
		else if (reward.gachapair.GetGachaType() == GACHATYPE.Weapon || reward.gachapair.GetGachaType() == GACHATYPE.RareWeapon)
		{
			ObjectDescriptionString = WeaponData.GetWeaponName((Weapon)reward.gachapair.CountOrIndex);
		}
		else if (reward.gachapair.GetGachaType() == GACHATYPE.PremiumCurrency)
		{
			ObjectDescriptionString = "x " + reward.gachapair.CountOrIndex;
		}
		else if (reward.gachapair.GetGachaType() == GACHATYPE.PetToken)
		{
			ObjectDescriptionString = "x " + reward.gachapair.Evolution_OrPetTokenCount;
		}
		else
		{
			ObjectDescriptionString = " ";
		}
	}

	public void RemoveHeading()
	{
		BlockHeading = true;
	}

	public void UpdateTieredEntryHeading()
	{
	}

	public void DrawTieredEntryHeading(SpriteBatch pointspritebatch, Vector2 Position)
	{
		if (!BlockHeading)
		{
			TextFunctions.DrawTextWithDropShadow(TargetRank, TargetRankTextOBJ.scale, TargetRankTextOBJ.vLocation + Position, TargetRankTextOBJ.GetColour(), TargetRankTextOBJ.fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
		}
		TextFunctions.DrawTextWithDropShadow(ObjectTypeHeadingString, ObjectTypeHeading.scale, ObjectTypeHeading.vLocation + Position, ObjectTypeHeading.GetColour(), ObjectTypeHeading.fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
		TextFunctions.DrawTextWithDropShadow(ObjectDescriptionString, ObjectDescription.scale, ObjectDescription.vLocation + Position, ObjectDescription.GetColour(), ObjectDescription.fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
	}
}
