using TinyNiceVikings.MerchantShop;
using TinyNiceVikings.PremiumCurrency;
using TinyNiceVikings.TownMenu.Options;
using TinyNiceVikings.TownMenu.RoutePicker;
using TinyNiceVikings.TownMenu.ShortCuts;
using TinyNiceVikings.VikingCharacters.VillagePeople.TravellingMerchent;

namespace TinyNiceVikings.TownMenu;

internal class TownShortcut_OverrideManager
{
	internal static bool ForceToFaceBook;

	private static SHORTCUT LastTapped;

	internal static MenuState ForceToThisMenuState = MenuState.None;

	internal static SHOPTYPE ForceOpenThisSubMenu = SHOPTYPE.None;

	internal static bool ForceOpenNomad = false;

	internal static ShopIconType ForceThisNomadSubMenu = ShopIconType.Count;

	internal static void ShortCutWasTapped(SHORTCUT shortcut, Player player)
	{
		LastTapped = shortcut;
		switch (LastTapped)
		{
		case SHORTCUT.BuySeat:
			ForceToThisMenuState = MenuState.BoatYard;
			break;
		case SHORTCUT.BuyBoat:
			ForceToThisMenuState = MenuState.BoatYard;
			break;
		case SHORTCUT.NewWeapon:
			ForceToThisMenuState = MenuState.TownHub;
			break;
		case SHORTCUT.UpgradeWeapon:
			ForceToThisMenuState = MenuState.TownHub;
			break;
		case SHORTCUT.NewHero:
			ForceToThisMenuState = MenuState.TownHub;
			break;
		case SHORTCUT.UpgradeHero:
			ForceToThisMenuState = MenuState.TownHub;
			break;
		case SHORTCUT.WeaponFix:
			ForceToThisMenuState = MenuState.TownHub;
			break;
		case SHORTCUT.IAP_Sale:
			PremiumCurrencyManager.ActivatePremiumCurrencyManager(IAPType.IAPOnly);
			break;
		case SHORTCUT.TunnelOfTime:
			ForceToThisMenuState = MenuState.Options;
			OptionsManager.ForceActivateTunnelOfTume = true;
			break;
		case SHORTCUT.LootVault:
			ForceToThisMenuState = MenuState.Vault;
			break;
		case SHORTCUT.Pier:
			ForceToThisMenuState = MenuState.Pier;
			break;
		case SHORTCUT.Merchant:
			ForceToThisMenuState = MenuState.CampFire;
			break;
		case SHORTCUT.BarryGhostShipGacha:
			ForceToThisMenuState = MenuState.Mercenaries;
			break;
		case SHORTCUT.Nomad_Gift:
			ForceToThisMenuState = MenuState.CampFire;
			ForceOpenNomad = true;
			ForceThisNomadSubMenu = ShopIconType.FreeThing;
			break;
		case SHORTCUT.Nomad_IAP:
			ForceToThisMenuState = MenuState.CampFire;
			ForceOpenNomad = false;
			if (!player.travellingmerchentData.HasPurchasedFTBP0
				&& player.stats.LandBattlesWon >= TravellingSalesmanScheduler.FirstPackLevelRequirement)
			{
				ForceOpenNomad = true;
				ForceThisNomadSubMenu = ShopIconType.FTBP01;
			}
			else if (player.travellingmerchentData.HasPurchasedFTBP0
				&& !player.travellingmerchentData.IAPIndexesPurchased.Contains(1)
				&& player.stats.LandBattlesWon >= TravellingSalesmanScheduler.SecondPackLevelRequirement)
			{
				ForceOpenNomad = true;
				ForceThisNomadSubMenu = ShopIconType.FTBP02;
			}
			break;
		case SHORTCUT.Nomad_MonsterBox:
			ForceToThisMenuState = MenuState.CampFire;
			ForceOpenNomad = true;
			ForceThisNomadSubMenu = ShopIconType.MonsterBox;
			break;
		case SHORTCUT.DailyCheckIn:
			ForceToThisMenuState = MenuState.Pier;
			ForceOpenThisSubMenu = SHOPTYPE.DailyCheckIn;
			break;
		case SHORTCUT.UpgradeRecruits:
		case SHORTCUT.NoMoreRecruits:
			break;
		}
	}

	internal static void ForceToBlackHandGhostMerchentMercenary()
	{
		StatusBar.ForceExit = true;
		ForceToThisMenuState = MenuState.MercenariesSetUp;
		PremiumCurrencyManager.PremiumOverlayactive = false;
		PremiumCurrencyManager.ActivatePremiumSpendNow = false;
		RouteSelectionManager.currentlyselectedRoute = Route.Mercenaries;
	}
}
