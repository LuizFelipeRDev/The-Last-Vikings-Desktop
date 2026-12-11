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

	// Desktop: the FTB packs are progress rewards, not real-money purchases.
	// The first pack is the Wolf pet reward; the second is the repeatable
	// supply pack that unlocks every SupplyPackRepeatInterval land battles.
	internal const int FirstPackLevelRequirement = 10;

	internal const int SecondPackLevelRequirement = 20;

	internal const int SupplyPackRepeatInterval = 10;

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
			if (!IsPetPackClaimed(player) && player.stats.LandBattlesWon >= FirstPackLevelRequirement)
			{
				ForceLootList(ShopIconType.FTBP02, player, ref travellingguy_textbox_displayhandler);
				flag = true;
			}
			else if (IsSupplyPackReady(player))
			{
				ForceLootList(ShopIconType.FTBP01, player, ref travellingguy_textbox_displayhandler);
				flag = true;
			}
			mbox = new Mbox(player);
			if (mbox.MboxIsAvailable && !flag)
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
			// Desktop: keep the merchant shop open every day so the player can
			// check pack requirements and progress without waiting for the weekend.
			TravellingMerchantRevealManager.CanRevealSomething = true;
		}
	}

	internal static bool IsPetPackClaimed(Player player)
	{
		return player.travellingmerchentData.HasPurchasedFTBP0
			|| player.travellingmerchentData.IAPIndexesPurchased.Contains(0);
	}

	internal static int GetSupplyPacksClaimed(Player player)
	{
		int claimed = 0;
		for (int i = 0; i < player.travellingmerchentData.IAPIndexesPurchased.Count; i++)
		{
			if (player.travellingmerchentData.IAPIndexesPurchased[i] == 1)
			{
				claimed++;
			}
		}
		return claimed;
	}

	internal static int GetNextSupplyPackLevelRequirement(Player player)
	{
		return SecondPackLevelRequirement + SupplyPackRepeatInterval * GetSupplyPacksClaimed(player);
	}

	internal static bool IsSupplyPackReady(Player player)
	{
		return IsPetPackClaimed(player)
			&& player.stats.LandBattlesWon >= GetNextSupplyPackLevelRequirement(player);
	}

	public void ForceLootList(ShopIconType IAPType, Player player, ref TravellingGuyMessageDisplayHandler travellingguy_textbox_displayhandler)
	{
		switch (IAPType)
		{
		case ShopIconType.FTBP02:
		{
			// First pack: Wolf pet, unlocks at 10 land battles.
			tmcd tmcd2 = new tmcd();
			int pc = 0;
			LootList values = tmcd2.GetValues(0, ref pc);
			travellingguy_textbox_displayhandler = new TravellingGuyMessageDisplayHandler();
			travellingguy_textbox_displayhandler.SetLootList(values, pc, SalesmanMessageType.IAPOffer, null, VikingsPType.FirstTimeBuyerPack_t05);
			ShowingTravelingSalesManGuy = true;
			TravellingMerchantRevealManager.CanRevealSomething = true;
			break;
		}
		case ShopIconType.FTBP01:
		{
			// Repeatable supply pack, unlocks every 10 land battles from 20.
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
