using System;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.LootUsage;
using TinyNiceVikings.PVPRaid.Oponent;
using TinyNiceVikings.Pets.InGame;
using TinyNiceVikings.TownMenu.RoutePicker;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings.Gashapon.GashaponCalculator;

internal class GachaGen
{
	public MoneyDrop moneydroptype;

	public int MoneyCount;

	public LootType loottypedrop;

	public int RecruitCount;

	public RecruitDrop recruitdrop;

	public int LootCount;

	public PVPDrop pvpdrop;

	public int PVPDropCount;

	public bool GiveWeapon;

	public bool GiveRecruits;

	public Weapon FoundWeapon;

	public HEROTYPE herofound;

	public bool HeroIsHeroStone;

	public PETTYPE pettypefound;

	public int Souls;

	public bool IsLandBattleGacha;

	/// <summary>
	/// HackSilver shown under the reward panel when this land battle captured a
	/// city for the first time. Zero means no extra banner.
	/// </summary>
	public int CaptureHackSilver;

	public void GenerateGacha(Player player, int TownIndex, int Wave)
	{
		IsLandBattleGacha = false;
		herofound = HEROTYPE.None;
		HeroIsHeroStone = false;
		pettypefound = PETTYPE.None;
		RecruitCount = 0;
		MoneyCount = 0;
		LootCount = 0;
		if (player.stats.TotalRaidsAttempted == 0)
		{
			moneydroptype = MoneyDrop.MoneyLess;
			MoneyCount = 50;
			recruitdrop = RecruitDrop.VikingLess;
			RecruitCount = 5;
			loottypedrop = LootType.Wood;
			LootCount = 2;
			return;
		}
		loottypedrop = LootCheckSum.GetLootTypeForNormalDrop(player);
		LootCount = Game1.Rnd.Next(2, 7);
		moneydroptype = GetMoneyDrop(ref MoneyCount);
		recruitdrop = GetRecruitDrop(ref RecruitCount);
		FoundWeapon = GetWeaponDrop(TownIndex, Wave);
		GiveRecruits = true;
		GiveWeapon = false;
		int num = TownIndex % 5;
		num += 3;
		num *= 5;
		int num2 = 50;
		switch (num)
		{
		case 0:
			num2 = 110;
			break;
		case 4:
			num2 = 120;
			break;
		case 3:
			num2 = 130;
			break;
		case 2:
			num2 = 140;
			break;
		case 1:
			num2 = 150;
			break;
		}
		if (TownIndex > 10)
		{
			switch (num)
			{
			case 0:
				num2 = 210;
				break;
			case 4:
				num2 = 220;
				break;
			case 3:
				num2 = 230;
				break;
			case 2:
				num2 = 240;
				break;
			case 1:
				num2 = 250;
				break;
			}
		}
		if (TownIndex > 15)
		{
			switch (num)
			{
			case 0:
				num2 = 320;
				break;
			case 4:
				num2 = 340;
				break;
			case 3:
				num2 = 360;
				break;
			case 2:
				num2 = 380;
				break;
			case 1:
				num2 = 400;
				break;
			}
		}
		if (HeroActiveSpecialsData.GodOfWeapons_MoreChanceOfFindingWeapons > 0)
		{
			num2 -= (int)Math.Ceiling((float)num2 * 0.5f * ((float)HeroActiveSpecialsData.GodOfWeapons_MoreChanceOfFindingWeapons * 0.01f));
			if (num2 <= num)
			{
				num = num2 + 2;
			}
		}
		if (Game1.Rnd.Next(0, num2) < num)
		{
			GiveWeapon = true;
			GiveRecruits = false;
		}
		if (player.playerarmy.getCurrentTotalUnitsInBaseCamp() < 3 && Game1.Rnd.Next(0, 2) == 0)
		{
			GiveRecruits = true;
			GiveWeapon = false;
		}
		if (player.stats.TotalRaidsAttempted == 1)
		{
			GiveWeapon = true;
			GiveRecruits = false;
		}
		if (player.stats.TotalRaidsAttempted == 2)
		{
			GiveWeapon = false;
			GiveRecruits = true;
		}
		if (Game1.IsPlayingLandBattle && RouteSelectionManager.currentlyselectedRoute != Route.Mercenaries)
		{
			GiveRecruits = true;
			GiveWeapon = false;
		}
		if (RouteSelectionManager.currentlyselectedRoute == Route.Mercenaries)
		{
			GiveWeapon = true;
			GiveRecruits = true;
			LootCount = Game1.Rnd.Next(10, 20);
			MoneyCount *= 2;
			RecruitCount *= 2;
			return;
		}
		MoneyCount = GetBonusForWavAndIndex(MoneyCount, Wave, TownIndex);
		int num3 = (GetBonusForWavAndIndex(LootCount, Wave, TownIndex) - LootCount) / 2;
		if (num3 > 0)
		{
			LootCount += num3;
		}
		int num4 = (GetBonusForWavAndIndex(RecruitCount, Wave, TownIndex) - RecruitCount) / 2;
		if (num4 > 0)
		{
			RecruitCount += num4;
		}
		if (HeroActiveSpecialsData.GodOfWealthbetterGoldLootDrop_Multiplier > 0f)
		{
			MoneyCount += (int)Math.Ceiling(HeroActiveSpecialsData.GodOfWealthbetterGoldLootDrop_Multiplier * 0.01f * (float)MoneyCount);
		}
		if (HeroActiveSpecialsData.EarnPercentMoreResources > 0)
		{
			LootCount += (int)Math.Ceiling((float)HeroActiveSpecialsData.EarnPercentMoreResources * 0.01f * (float)LootCount);
		}
		if (HeroActiveSpecialsData.GodOfArmies_AddPercentageToRecruits > 0f)
		{
			RecruitCount += (int)Math.Ceiling(HeroActiveSpecialsData.GodOfArmies_AddPercentageToRecruits * 0.01f * (float)RecruitCount);
			if (RecruitCount == 0)
			{
				RecruitCount = 1;
				recruitdrop = RecruitDrop.VikingLess;
			}
		}
	}

	public int GetLandBattleSpecialIndex()
	{
		if (herofound != HEROTYPE.None)
		{
			return (int)herofound;
		}
		if (pettypefound != PETTYPE.None)
		{
			return (int)pettypefound;
		}
		return (int)recruitdrop;
	}

	public void OverrideForLandBattle(HEROTYPE herotypefound, bool IsHeroStone, PETTYPE _pettypefound, int _HeroSTonesFound)
	{
		IsLandBattleGacha = true;
		if (!FlagSettings.AllowHeroStones && IsHeroStone)
		{
			IsHeroStone = false;
			herotypefound = HEROTYPE.None;
		}
		if (herotypefound != HEROTYPE.None || (_pettypefound != PETTYPE.None && FlagSettings.AllowPets))
		{
			RecruitCount = 0;
			herofound = herotypefound;
			HeroIsHeroStone = IsHeroStone;
			pettypefound = _pettypefound;
			Souls = _HeroSTonesFound;
		}
	}

	public int GetBonusForWavAndIndex(int StartingCount, int Wave, int TownID)
	{
		if (Wave > 1)
		{
			StartingCount += Wave + 1;
		}
		float num = (float)TownID / 25f;
		if (num > 1f)
		{
			num = 1f;
		}
		num *= 0.5f;
		float num2 = Wave;
		if (Wave > 3)
		{
			num2 = 3f + (float)(Wave - 3) * 0.6f;
		}
		return StartingCount + (int)((float)StartingCount * (num2 + num));
	}

	public void GeneratePVPGacha()
	{
		pvpdrop = (PVPDrop)Game1.Rnd.Next(0, 5);
		bool isGold = false;
		switch (pvpdrop)
		{
		case PVPDrop.Cloth:
			PVPDropCount = OponentManager.currentoponent.OpponentInventory.GetItemCount(LootType.Cloth);
			break;
		case PVPDrop.Gold:
			PVPDropCount = OponentManager.currentoponent.OpponentInventory.GetItemCount(LootType.Gold);
			isGold = true;
			break;
		case PVPDrop.Nails:
			PVPDropCount = OponentManager.currentoponent.OpponentInventory.GetItemCount(LootType.Nails);
			break;
		case PVPDrop.Rope:
			PVPDropCount = OponentManager.currentoponent.OpponentInventory.GetItemCount(LootType.Rope);
			break;
		case PVPDrop.Wood:
			PVPDropCount = OponentManager.currentoponent.OpponentInventory.GetItemCount(LootType.Wood);
			break;
		}
		LootCount = PVPDropCount;
		PVPDropCount = OponentManager.currentoponent.GetCount(PVPDropCount, 0, IsFromMessage: false, isGold);
	}

	private MoneyDrop GetMoneyDrop(ref int ThisMoneyCount)
	{
		MoneyDrop moneyDrop = MoneyDrop.MoneyNone;
		int num = Game1.Rnd.Next(0, 100);
		moneyDrop = ((num >= 1) ? ((num < 30) ? MoneyDrop.MoneyLess : ((num >= 80) ? MoneyDrop.MoneyPlenty : MoneyDrop.MoneyMore)) : MoneyDrop.MoneyNone);
		ThisMoneyCount = getMoney(moneyDrop);
		return moneyDrop;
	}

	private int getMoney(MoneyDrop Thismoneydroptype)
	{
		int num = 0;
		return Thismoneydroptype switch
		{
			MoneyDrop.MoneyNone => Game1.Rnd.Next(50, 100), 
			MoneyDrop.MoneyLess => Game1.Rnd.Next(100, 150), 
			MoneyDrop.MoneyMore => Game1.Rnd.Next(200, 300), 
			_ => Game1.Rnd.Next(320, 400), 
		};
	}

	private RecruitDrop GetRecruitDrop(ref int ThisRecruitCount)
	{
		RecruitDrop recruitDrop = RecruitDrop.VikingLess;
		int num = Game1.Rnd.Next(0, 100);
		recruitDrop = ((num < 60) ? RecruitDrop.VikingLess : ((num >= 90) ? RecruitDrop.VikingPlenty : RecruitDrop.VikingMore));
		ThisRecruitCount = GetRecruits(recruitDrop);
		return recruitDrop;
	}

	private Weapon GetWeaponDrop(int TwonIndex, int Wave)
	{
		return WeaponData.GetWeaponDrop(TwonIndex, Wave);
	}

	private int GetRecruits(RecruitDrop recruitdroptype)
	{
		int result = 0;
		switch (recruitdroptype)
		{
		case RecruitDrop.VikingLess:
			result = Game1.Rnd.Next(1, 2);
			break;
		case RecruitDrop.VikingMore:
			result = Game1.Rnd.Next(2, 3);
			break;
		case RecruitDrop.VikingPlenty:
			result = Game1.Rnd.Next(3, 4);
			break;
		}
		return result;
	}
}
