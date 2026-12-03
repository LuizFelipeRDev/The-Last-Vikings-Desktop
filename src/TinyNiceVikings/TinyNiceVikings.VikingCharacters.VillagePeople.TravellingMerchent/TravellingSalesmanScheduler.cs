using TinyNiceVikings.Gashapon.BlackHandGachaGenerator;
using TinyNiceVikings.Iap;
using TinyNiceVikings.LootUsage;
using TinyNiceVikings.MerchantShop;
using TinyNiceVikings.TownMenu.CampFire;
using TinyNiceVikings.TutorialSystem.TownMenuTutorial;
using TinyNiceVikings.VikingCharacters.VillagePeople.TravellingMerchent.TravelCalculator;

namespace TinyNiceVikings.VikingCharacters.VillagePeople.TravellingMerchent;

internal class TravellingSalesmanScheduler
{
	internal static int Tm = 8;

	public bool ShowingTravelingSalesManGuy;

	public TarvellingMerchandCurrentGCPack datapack;

	public Mbox mbox;

	public TravellingSalesmanScheduler(Player player, ref TravellingGuyMessageDisplayHandler travellingguy_textbox_displayhandler)
	{
		ShowingTravelingSalesManGuy = false;
		bool flag = false;
		if (player.stats.TotalRaidsAttempted > 3)
		{
			ShowingTravelingSalesManGuy = true;
			travellingguy_textbox_displayhandler = new TravellingGuyMessageDisplayHandler();
			int nextIAPIndex = player.travellingmerchentData.GetNextIAPIndex();
			bool flag2 = false;
			if (player.travellingmerchentData.IAPIndexesPurchased.Count != 0 || nextIAPIndex == 1)
			{
			}
			bool flag3 = false;
			if (player.travellingmerchentData.IAPIndexesPurchased.Count <= 0 || nextIAPIndex != 0 || player.stats.LandBattlesWon < player.travellingmerchentData.NumberOfLandBattlesWonOnLastPurchase + 5)
			{
			}
			if (player.travellingmerchentData.IAPIndexesPurchased.Count == 0 && player.stats.TotalRaidsAttempted > 6 && !flag3)
			{
				ForceLootList(ShopIconType.FTBP01, player, ref travellingguy_textbox_displayhandler);
				flag = true;
			}
			else if (player.travellingmerchentData.IAPIndexesPurchased.Count == 1 && (flag2 || player.stats.LandBattlesWon > player.travellingmerchentData.NumberOfLandBattlesWonOnLastPurchase + 5))
			{
				ForceLootList(ShopIconType.FTBP02, player, ref travellingguy_textbox_displayhandler);
				flag = true;
			}
			bool flag4 = false;
			mbox = new Mbox(player);
			if (mbox.MboxIsAvailable && (!flag || player.checkInSystem.TotalUniqueDaysCheckedIn >= 15))
			{
				ShowingTravelingSalesManGuy = true;
				TravellingMerchantRevealManager.CanRevealSomething = true;
				travellingguy_textbox_displayhandler.SetLootList(null, 0, SalesmanMessageType.MonsterBox, null, VikingsPType.None);
			}
			if (TownTutorialManager.activetowntutorial == ActiveTownTutorial.ShowMerchantForFirstTime && !TownTutorialManager.MerchantTutorialFlag)
			{
				TravellingMerchantRevealManager.CanRevealSomething = true;
				TownTutorialManager.MerchantTutorialFlag = true;
				LootList lootlist = new LootList(UseCon: true);
				GachaPair gachaPair = new GachaPair();
				gachaPair.SetGachaType(GACHATYPE.Gold);
				gachaPair.loottype = LootType.Gold;
				gachaPair.CountOrIndex = 300;
				ShowingTravelingSalesManGuy = true;
				travellingguy_textbox_displayhandler.SetLootList(lootlist, 0, SalesmanMessageType.Gift, gachaPair, VikingsPType.None);
			}
		}
		if (!ShowingTravelingSalesManGuy)
		{
			travellingguy_textbox_displayhandler = new TravellingGuyMessageDisplayHandler();
			travellingguy_textbox_displayhandler.salesmanMessageType = SalesmanMessageType.NothingToGive;
			TravellingMerchantRevealManager.CanRevealSomething = false;
		}
		if (ShowingTravelingSalesManGuy && travellingguy_textbox_displayhandler != null)
		{
		}
	}

	public void ForceLootList(ShopIconType IAPType, Player player, ref TravellingGuyMessageDisplayHandler travellingguy_textbox_displayhandler)
	{
		switch (IAPType)
		{
		case ShopIconType.FTBP01:
		{
			tmcd tmcd2 = new tmcd();
			int pc = 0;
			LootList values = tmcd2.GetValues(0, ref pc);
			travellingguy_textbox_displayhandler = new TravellingGuyMessageDisplayHandler();
			travellingguy_textbox_displayhandler.SetLootList(values, pc, SalesmanMessageType.IAPOffer, null, VikingsPType.FirstTimeBuyerPack_t05);
			ShowingTravelingSalesManGuy = true;
			TravellingMerchantRevealManager.CanRevealSomething = true;
			break;
		}
		case ShopIconType.FTBP02:
		{
			tmcd tmcd3 = new tmcd();
			int pc2 = 0;
			LootList values2 = tmcd3.GetValues(1, ref pc2);
			travellingguy_textbox_displayhandler.SetLootList(values2, pc2, SalesmanMessageType.IAPOffer, null, VikingsPType.SecondTimeBuyerPack_t09);
			ShowingTravelingSalesManGuy = true;
			TravellingMerchantRevealManager.CanRevealSomething = true;
			break;
		}
		case ShopIconType.MonsterBox:
			mbox = new Mbox(player);
			if (mbox.MboxIsAvailable)
			{
				ShowingTravelingSalesManGuy = true;
				TravellingMerchantRevealManager.CanRevealSomething = true;
				travellingguy_textbox_displayhandler.SetLootList(null, 0, SalesmanMessageType.MonsterBox, null, VikingsPType.None);
			}
			break;
		}
	}
}
