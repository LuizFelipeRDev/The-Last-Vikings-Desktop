using TinyNiceVikings.Gashapon.BlackHandGachaGenerator;
using TinyNiceVikings.LootUsage;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.AchievementDisplay.AchievementsSubSCreen;

internal class AchievmentRewards
{
	public GachaPair getGachaReward(ACHIEVEMENT_TYPE achievementtype)
	{
		Weapon weapon = Weapon.None;
		RarityDropType raritytype = RarityDropType.Normal;
		GachaPair gachaPair = new GachaPair();
		switch (achievementtype)
		{
		case ACHIEVEMENT_TYPE.hasBuiltTheSecondBoat:
			gachaPair.SetGachaType(GACHATYPE.Resource);
			gachaPair.loottype = LootType.Nails;
			gachaPair.CountOrIndex = 5;
			break;
		case ACHIEVEMENT_TYPE.hasBuiltTheThirdBoat:
			gachaPair.SetGachaType(GACHATYPE.Resource);
			gachaPair.loottype = LootType.Cloth;
			gachaPair.CountOrIndex = 10;
			break;
		case ACHIEVEMENT_TYPE.hasBuiltTheFifthBoat:
			gachaPair.SetGachaType(GACHATYPE.Resource);
			gachaPair.loottype = LootType.Nails;
			gachaPair.CountOrIndex = 20;
			break;
		case ACHIEVEMENT_TYPE.hasBuiltTheTenthBoat:
			gachaPair.SetGachaType(GACHATYPE.Gold);
			gachaPair.loottype = LootType.Gold;
			gachaPair.CountOrIndex = 500;
			break;
		case ACHIEVEMENT_TYPE.HasMetMaria:
			gachaPair.SetGachaType(GACHATYPE.Gold);
			gachaPair.loottype = LootType.Gold;
			gachaPair.CountOrIndex = 150;
			break;
		case ACHIEVEMENT_TYPE.HasMetMariaFiftyTimes:
			gachaPair.SetGachaType(GACHATYPE.Gold);
			gachaPair.loottype = LootType.Gold;
			gachaPair.CountOrIndex = 1000;
			break;
		case ACHIEVEMENT_TYPE.HasCheckedInOn10DifferentDays:
			gachaPair.SetGachaType(GACHATYPE.PremiumCurrency);
			gachaPair.rarity_droptype = RarityDropType.UltraRare;
			gachaPair.CountOrIndex = 10;
			break;
		case ACHIEVEMENT_TYPE.HasCheckedInOn25DifferentDays:
			gachaPair.SetGachaType(GACHATYPE.PremiumCurrency);
			gachaPair.rarity_droptype = RarityDropType.UltraRare;
			gachaPair.CountOrIndex = 25;
			break;
		case ACHIEVEMENT_TYPE.hasCheckedInOn50DifferentDays:
			gachaPair.SetGachaType(GACHATYPE.PremiumCurrency);
			gachaPair.rarity_droptype = RarityDropType.UltraRare;
			gachaPair.CountOrIndex = 50;
			break;
		case ACHIEVEMENT_TYPE.hasCheckedInOn100DifferentDays:
			gachaPair.SetGachaType(GACHATYPE.PremiumCurrency);
			gachaPair.rarity_droptype = RarityDropType.UltraRare;
			gachaPair.CountOrIndex = 100;
			break;
		case ACHIEVEMENT_TYPE.hasBeatenWave5:
			gachaPair.SetGachaType(GACHATYPE.Resource);
			gachaPair.loottype = LootType.Wood;
			gachaPair.CountOrIndex = 5;
			break;
		case ACHIEVEMENT_TYPE.hasBeatenWave15:
			gachaPair.SetGachaType(GACHATYPE.Resource);
			gachaPair.loottype = LootType.Cloth;
			gachaPair.CountOrIndex = 5;
			break;
		case ACHIEVEMENT_TYPE.HasReachedTheSecondJourney:
			gachaPair.SetGachaType(GACHATYPE.Resource);
			gachaPair.loottype = LootType.Nails;
			gachaPair.CountOrIndex = 15;
			break;
		case ACHIEVEMENT_TYPE.HasReachedTheThrirdJourney:
			gachaPair.SetGachaType(GACHATYPE.Resource);
			gachaPair.loottype = LootType.Rope;
			gachaPair.CountOrIndex = 25;
			break;
		case ACHIEVEMENT_TYPE.HasReachedBuiltTheTownStatue:
			gachaPair.SetGachaType(GACHATYPE.Gold);
			gachaPair.loottype = LootType.Gold;
			gachaPair.CountOrIndex = 5000;
			break;
		case ACHIEVEMENT_TYPE.HasUnlocked10Heroes:
			gachaPair.SetGachaType(GACHATYPE.Gold);
			gachaPair.loottype = LootType.Gold;
			gachaPair.CountOrIndex = 1000;
			break;
		case ACHIEVEMENT_TYPE.HasUnlocked40Heroes:
			gachaPair.SetGachaType(GACHATYPE.Gold);
			gachaPair.loottype = LootType.Gold;
			gachaPair.CountOrIndex = 4000;
			break;
		case ACHIEVEMENT_TYPE.HasLevelledUpAHero:
			gachaPair.SetGachaType(GACHATYPE.Gold);
			gachaPair.loottype = LootType.Gold;
			gachaPair.CountOrIndex = 200;
			break;
		case ACHIEVEMENT_TYPE.HasLevelledUpAHeroToLevel5:
			gachaPair.SetGachaType(GACHATYPE.Gold);
			gachaPair.loottype = LootType.Gold;
			gachaPair.CountOrIndex = 500;
			break;
		case ACHIEVEMENT_TYPE.hasCollected10UniqueWeapons:
			gachaPair.SetGachaType(GACHATYPE.Weapon);
			while (weapon == Weapon.None)
			{
				weapon = WeaponGachaListt.getWeaponForPremiumGacha(RarityDropType.Rare, ref raritytype, ForceToJustThisRarity: true);
			}
			gachaPair.CountOrIndex = (int)weapon;
			gachaPair.rarity_droptype = RarityDropType.UltraRare;
			break;
		case ACHIEVEMENT_TYPE.hasCollected50UniqueWeapons:
			gachaPair.SetGachaType(GACHATYPE.Weapon);
			while (weapon == Weapon.None)
			{
				weapon = WeaponGachaListt.getWeaponForPremiumGacha(RarityDropType.UltraRare, ref raritytype, ForceToJustThisRarity: true);
			}
			gachaPair.CountOrIndex = (int)weapon;
			gachaPair.rarity_droptype = RarityDropType.UltraRare;
			break;
		case ACHIEVEMENT_TYPE.HasForgedAWeapon:
			gachaPair.SetGachaType(GACHATYPE.Weapon);
			while (weapon == Weapon.None)
			{
				weapon = WeaponGachaListt.getWeaponForPremiumGacha(RarityDropType.Normal, ref raritytype, ForceToJustThisRarity: true);
			}
			gachaPair.CountOrIndex = (int)weapon;
			gachaPair.rarity_droptype = RarityDropType.Normal;
			break;
		case ACHIEVEMENT_TYPE.HasForgedAweaponToMaximimLevel:
			gachaPair.SetGachaType(GACHATYPE.Weapon);
			while (weapon == Weapon.None)
			{
				weapon = WeaponGachaListt.getWeaponForPremiumGacha(RarityDropType.VeryRare, ref raritytype, ForceToJustThisRarity: true);
			}
			gachaPair.CountOrIndex = (int)weapon;
			gachaPair.rarity_droptype = RarityDropType.VeryRare;
			break;
		case ACHIEVEMENT_TYPE.HasForgedTenWeapons:
			gachaPair.SetGachaType(GACHATYPE.Weapon);
			while (weapon == Weapon.None)
			{
				weapon = WeaponGachaListt.getWeaponForPremiumGacha(RarityDropType.Rare, ref raritytype, ForceToJustThisRarity: true);
			}
			gachaPair.CountOrIndex = (int)weapon;
			gachaPair.rarity_droptype = RarityDropType.Rare;
			break;
		case ACHIEVEMENT_TYPE.HasForgedOneHundredWeapons:
			gachaPair.SetGachaType(GACHATYPE.Weapon);
			while (weapon == Weapon.None)
			{
				weapon = WeaponGachaListt.getWeaponForPremiumGacha(RarityDropType.UltraRare, ref raritytype, ForceToJustThisRarity: true);
			}
			gachaPair.CountOrIndex = (int)weapon;
			gachaPair.rarity_droptype = RarityDropType.UltraRare;
			break;
		case ACHIEVEMENT_TYPE.HasForgedOneThousandWeapons:
			gachaPair.SetGachaType(GACHATYPE.Weapon);
			while (weapon == Weapon.None)
			{
				weapon = WeaponGachaListt.getWeaponForPremiumGacha(RarityDropType.UltraRare, ref raritytype, ForceToJustThisRarity: true);
			}
			gachaPair.CountOrIndex = (int)weapon;
			gachaPair.rarity_droptype = RarityDropType.UltraRare;
			break;
		case ACHIEVEMENT_TYPE.HasDestroyedafriendsrelic:
			gachaPair.SetGachaType(GACHATYPE.PremiumCurrency);
			gachaPair.rarity_droptype = RarityDropType.UltraRare;
			gachaPair.CountOrIndex = 5;
			break;
		case ACHIEVEMENT_TYPE.HasDestroyedTenfriendsrelics:
			gachaPair.SetGachaType(GACHATYPE.PremiumCurrency);
			gachaPair.rarity_droptype = RarityDropType.UltraRare;
			gachaPair.CountOrIndex = 15;
			break;
		case ACHIEVEMENT_TYPE.Secret_HasShownMercy:
			gachaPair.SetGachaType(GACHATYPE.PremiumCurrency);
			gachaPair.rarity_droptype = RarityDropType.UltraRare;
			gachaPair.CountOrIndex = 5;
			break;
		}
		return gachaPair;
	}
}
