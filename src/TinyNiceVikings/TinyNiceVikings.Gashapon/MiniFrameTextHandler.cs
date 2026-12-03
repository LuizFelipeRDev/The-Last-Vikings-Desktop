using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.Gashapon.BlackHandGachaGenerator;
using TinyNiceVikings.Gashapon.GashaponCalculator;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.LootUsage;
using TinyNiceVikings.Pets.InGame;
using TinyNiceVikings.Pets.InGame.PetDataStuff;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings.Gashapon;

internal class MiniFrameTextHandler : GameObject
{
	private string TopString;

	private string BasString;

	private GameObject GoldText;

	private string RevealString;

	private bool IsForIAP;

	private string TopRevealstring;

	private bool WillFlipTop;

	public MiniFrameTextHandler(GachaPair gc)
	{
		RevealString = " ";
		SetUpBaseOne();
		switch (gc.GetGachaType())
		{
		case GACHATYPE.Weapon:
			TopString = "WEAPON";
			RevealString = WeaponData.GetWeaponName((Weapon)gc.CountOrIndex);
			break;
		case GACHATYPE.Hero:
			TopString = "HERO";
			RevealString = HeroNames.GetHeroTypeToString((HEROTYPE)gc.CountOrIndex);
			if (gc.HSo > 0)
			{
				RevealString = "X " + gc.HSo;
			}
			break;
		default:
			TopString = "?";
			break;
		}
		ClampStringLength();
	}

	public MiniFrameTextHandler(GashaponCategories gachaponCategory, GachaGen gachagen)
	{
		IsForIAP = false;
		TopString = Localization.GetText(411);
		switch (gachaponCategory)
		{
		case GashaponCategories.LootDrop:
			TopString = Localization.GetText(1482);
			break;
		case GashaponCategories.Recruits:
			TopString = Localization.GetText(417);
			break;
		case GashaponCategories.Weapons:
			TopString = Localization.GetText(409);
			break;
		case GashaponCategories.PC:
			TopString = Localization.GetText(414);
			break;
		case GashaponCategories.PVPBattle:
			TopString = Localization.GetText(415);
			break;
		case GashaponCategories.LandBattle_HeroeAndPets:
			TopString = Localization.GetText(416);
			WillFlipTop = true;
			if (gachagen.RecruitCount > 0)
			{
				gachaponCategory = GashaponCategories.Recruits;
				TopRevealstring = Localization.GetText(417);
			}
			else
			{
				gachaponCategory = GashaponCategories.LandBattle_HeroeAndPets;
			}
			break;
		}
		SetUpBaseOne();
		switch (gachaponCategory)
		{
		case GashaponCategories.Gold:
			RevealString = "x " + gachagen.MoneyCount;
			break;
		case GashaponCategories.Recruits:
			RevealString = "x " + gachagen.RecruitCount;
			if (gachagen.GiveWeapon)
			{
				TopString = Localization.GetText(409);
				RevealString = WeaponData.GetWeaponName(gachagen.FoundWeapon) ?? "";
				if (HeroActiveSpecialsData.DrawPurpleOnWeaponCollection)
				{
					HeroActiveSpecialsData.GotWeaponInGacha = true;
				}
			}
			else if (HeroActiveSpecialsData.DrawPurpleOnRecruitsCollection)
			{
				HeroActiveSpecialsData.GotRecruitsInGacha = true;
			}
			break;
		case GashaponCategories.LootDrop:
			if (gachagen.loottypedrop == LootType.heroSoul)
			{
				TopString = Localization.GetText(420);
				RevealString = "x " + gachagen.LootCount;
			}
			else if (gachagen.loottypedrop == LootType.Pet)
			{
				TopString = Localization.GetText(418);
				RevealString = PetData.GetPetNameToString((PETTYPE)gachagen.LootCount);
			}
			else
			{
				RevealString = gachagen.LootCount + " " + LootTypes.GetLootTypeToString(gachagen.loottypedrop);
			}
			break;
		case GashaponCategories.Weapons:
			RevealString = WeaponData.GetWeaponName(gachagen.FoundWeapon) ?? "";
			break;
		case GashaponCategories.PC:
			RevealString = gachagen.MoneyCount.ToString() ?? "";
			break;
		case GashaponCategories.PVPBattle:
			RevealString = gachagen.PVPDropCount.ToString() ?? "";
			if (gachagen.pvpdrop == PVPDrop.Cloth)
			{
				RevealString += LootTypes.GetLootTypeToString(LootType.Cloth);
			}
			else if (gachagen.pvpdrop == PVPDrop.Gold)
			{
				RevealString += LootTypes.GetLootTypeToString(LootType.Gold);
			}
			else if (gachagen.pvpdrop == PVPDrop.Nails)
			{
				RevealString += LootTypes.GetLootTypeToString(LootType.Nails);
			}
			else if (gachagen.pvpdrop == PVPDrop.Rope)
			{
				RevealString += LootTypes.GetLootTypeToString(LootType.Rope);
			}
			else if (gachagen.pvpdrop == PVPDrop.Wood)
			{
				RevealString += LootTypes.GetLootTypeToString(LootType.Wood);
			}
			break;
		case GashaponCategories.LandBattle_HeroeAndPets:
			if (gachagen.herofound != HEROTYPE.None)
			{
				RevealString = HeroNames.GetHeroTypeToString(gachagen.herofound) ?? "";
				TopRevealstring = Localization.GetText(410);
				if (gachagen.HeroIsHeroStone)
				{
					TopRevealstring = Localization.GetText(420);
					RevealString = "x " + gachagen.Souls;
				}
			}
			else if (gachagen.pettypefound != PETTYPE.None)
			{
				RevealString = PetData.GetPetNameToString(gachagen.pettypefound) + Localization.GetText(422);
				TopRevealstring = Localization.GetText(423);
			}
			break;
		}
		ClampStringLength();
	}

	private void SetUpBaseOne()
	{
		scale = 2f;
		SetAllColours(ColourData.GreyTextColour.X, ColourData.GreyTextColour.Y, ColourData.GreyTextColour.Z);
		SetAlpha(AlphaTargetOnly: false, 0f, 0.6f, 0.6f);
		vLocation = new Vector2(0f, -45f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		GoldText = new GameObject();
		GoldText.SetAllColours(ColourData.GoldTextColour.X, ColourData.GoldTextColour.Y, ColourData.GoldTextColour.Z);
		GoldText.SetAlpha(AlphaTargetOnly: false, 0f, 0.6f, 0.6f);
		GoldText.scale = 2f;
		GoldText.vLocation = new Vector2(0f, 50f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		BasString = "?????";
	}

	public void ForceToPet()
	{
		TopString = "  ";
		BasString = "    ";
	}

	private void ClampStringLength()
	{
		Vector2 vector = SpringFontUtil.MeasureString(RevealString, AssetContainer.PixelFont);
		if (vector.X * GoldText.scale > 37f)
		{
			GoldText.scale = 37f * SceneData.PixelScale / (vector.X * GoldText.scale);
			if (GoldText.scale > 2f)
			{
				GoldText.scale = 2f;
			}
		}
	}

	public void RevealActivated()
	{
		SetAlpha(AlphaTargetOnly: true, 0.1f, 0f, 1f);
		GoldText.SetAlpha(AlphaTargetOnly: true, 0.1f, 0f, 1f);
		BasString = RevealString;
		if (WillFlipTop)
		{
			TopString = TopRevealstring;
		}
	}

	public void SwicthScaleForIAP(bool DoNotSwitchLowerSting = false)
	{
		scale = 3f;
		if (!DoNotSwitchLowerSting)
		{
			GoldText.scale = 3f;
		}
		IsForIAP = true;
		SetAlpha(1f);
		GoldText.SetAlpha(1f);
	}

	public void UpdateMiniFrameTextHandler(float DeltaTime)
	{
		UpdateColours(DeltaTime);
		GoldText.UpdateColours(DeltaTime);
	}

	public void DrawMiniFrameTextHandler(SpriteBatch pointspritebatch, Vector2 ParentPosition, float AlphaToBeUsedAsScaleMultiplier)
	{
		if (IsForIAP)
		{
			AlphaToBeUsedAsScaleMultiplier = 1f;
		}
		TextFunctions.DrawJustifiedText(TopString, scale + AlphaToBeUsedAsScaleMultiplier * 1f, vLocation + ParentPosition, GetColour(), fAlpha, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: false, Uppercase: true);
		TextFunctions.DrawJustifiedText(BasString, GoldText.scale + AlphaToBeUsedAsScaleMultiplier * 1f, GoldText.vLocation + ParentPosition, GoldText.GetColour(), GoldText.fAlpha, AssetContainer.PixelFont, pointspritebatch);
	}
}
