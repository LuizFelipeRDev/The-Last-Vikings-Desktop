using SEngine.Localization;
using SEngine.Objects;
using TinyNiceVikings.Iap;
using TinyNiceVikings.LootUsage;
using TinyNiceVikings.TownMenu.CampFire;
using TinyNiceVikings.TownMenu.MainMenu;

namespace TinyNiceVikings.VikingCharacters.VillagePeople.TravellingMerchent.TravellingMerchantTextMaker;

internal class MerchantTextMaker
{
	private static RandomizeRepeatLimiter randomizerForGiftfferText;

	private static RandomizeRepeatLimiter randomizerForIAPOfferText;

	private static RandomizeRepeatLimiter randomizerForMonsterBoxText;

	private static RandomizeRepeatLimiter randomizerForNothingToSay;

	internal static string GetIAPText(TravellingGuyMessageDisplayHandler travellingmerchanttextboxhandler)
	{
		// Desktop: FTB packs are progress rewards, so the merchant does not
		// advertise a real-money discount for them.
		if (travellingmerchanttextboxhandler.apytype == VikingsPType.FirstTimeBuyerPack_t05)
		{
			return "YOU CLEARED 10 LEVELS! CLAIM YOUR REWARD!";
		}
		if (travellingmerchanttextboxhandler.apytype == VikingsPType.SecondTimeBuyerPack_t09)
		{
			return "YOU CLEARED 20 LEVELS! CLAIM YOUR REWARD!";
		}
		string text = Localization.GetText(2347);
		if (travellingmerchanttextboxhandler.PremiumCurrency > 0)
		{
			int num = 495;
			if (travellingmerchanttextboxhandler.apytype == VikingsPType.SecondTimeBuyerPack_t09)
			{
				num = 895;
			}
			int num2 = 0;
			if (travellingmerchanttextboxhandler.PremiumCurrency > 0)
			{
				float num3 = (float)travellingmerchanttextboxhandler.PremiumCurrency / (float)num;
				if (num3 >= 2f)
				{
					num2 = 100;
				}
				else if (num3 >= 1.5f)
				{
					num2 = 50;
				}
				else if (num3 >= 1.25f)
				{
					num2 = 25;
				}
				num2 = (int)(num3 * 100f - 100f);
			}
			text = string.Format(Localization.GetText(2348), num2);
			bool flag = true;
			for (int i = 0; i < travellingmerchanttextboxhandler.lootlist.lootentries.Count; i++)
			{
				if (travellingmerchanttextboxhandler.lootlist.lootentries[i].loottype == LootType.Pet && flag)
				{
					flag = false;
					text += Localization.GetText(2350);
				}
			}
			if (flag && travellingmerchanttextboxhandler.lootlist.lootentries.Count > 0)
			{
				text += Localization.GetText(2351);
			}
		}
		return text;
	}

	internal static string GetMonsterBoxText(TravellingGuyMessageDisplayHandler travellingmerchanttextboxhandler)
	{
		return Localization.GetText(2352);
	}

	internal static string GetRollString()
	{
		string text = Localization.GetText(2353);
		switch (Game1.Rnd.Next(0, 5))
		{
		case 0:
			text = Localization.GetText(2354);
			break;
		case 1:
			text = Localization.GetText(2355);
			break;
		case 2:
			text = Localization.GetText(2356);
			break;
		case 3:
			text = Localization.GetText(2357);
			break;
		}
		return text;
	}

	internal static string GetRollComplete()
	{
		return Localization.GetText(2358);
	}

	internal static string GetReRoll()
	{
		return Localization.GetText(2359);
	}

	internal static string GetAfterTutorialString()
	{
		return Localization.GetText(2360);
	}

	internal static string GetOffLineString()
	{
		string text = Localization.GetText(2361);
		switch (Game1.Rnd.Next(0, 5))
		{
		case 0:
			text = Localization.GetText(2362);
			break;
		case 1:
			text = Localization.GetText(2363);
			break;
		case 2:
			text = Localization.GetText(2364);
			break;
		case 3:
			text = Localization.GetText(2365);
			break;
		case 4:
			text = Localization.GetText(2366);
			break;
		}
		return text;
	}

	internal static string GetMerchecntTutorialRevealText()
	{
		return Localization.GetText(2367);
	}

	private static bool IsFtbpOfferAvailable(Player player)
	{
		if (!player.travellingmerchentData.HasPurchasedFTBP0)
		{
			return player.stats.LandBattlesWon >= TravellingSalesmanScheduler.FirstPackLevelRequirement;
		}
		return !player.petinventory.petstatuses[1].GetUnlcoked()
			&& player.stats.LandBattlesWon >= TravellingSalesmanScheduler.SecondPackLevelRequirement;
	}

	internal static string GetText(SalesmanMessageType salesman_wares_Type, Player player)
	{
		if (randomizerForGiftfferText == null)
		{
			randomizerForGiftfferText = new RandomizeRepeatLimiter(21, 21);
			randomizerForIAPOfferText = new RandomizeRepeatLimiter(10, 10);
			randomizerForMonsterBoxText = new RandomizeRepeatLimiter(15, 15);
			randomizerForNothingToSay = new RandomizeRepeatLimiter(4, 4);
		}
		string result = Localization.GetText(2369);
		if (TravellingMerchantRevealManager.CanNotRevealAnythingDueToInternet)
		{
			result = GetOffLineString();
		}
		else if (MainMenuManager.merchantreveal.merchantshop != null && MainMenuManager.merchantreveal.merchantshop.freestuff.IsFreeStuffAvailable)
		{
			result = randomizerForGiftfferText.GetNextIndex(Game1.Rnd) switch
			{
				0 => Localization.GetText(2373), 
				1 => Localization.GetText(2374), 
				2 => Localization.GetText(2375), 
				3 => Localization.GetText(2376), 
				4 => Localization.GetText(2377), 
				5 => Localization.GetText(2378), 
				6 => Localization.GetText(2379), 
				7 => Localization.GetText(2380), 
				8 => Localization.GetText(2381), 
				9 => Localization.GetText(2382), 
				10 => Localization.GetText(2383), 
				11 => Localization.GetText(2384), 
				12 => Localization.GetText(2385), 
				13 => Localization.GetText(2386), 
				14 => Localization.GetText(2387), 
				15 => Localization.GetText(2388), 
				16 => Localization.GetText(2389), 
				17 => Localization.GetText(2390), 
				18 => Localization.GetText(2391), 
				19 => Localization.GetText(2392), 
				_ => Localization.GetText(2393), 
			};
		}
		else if (IsFtbpOfferAvailable(player))
		{
			switch (randomizerForIAPOfferText.GetNextIndex(Game1.Rnd))
			{
			case 0:
				result = Localization.GetText(2394);
				break;
			case 1:
				result = Localization.GetText(2395);
				break;
			case 2:
				result = Localization.GetText(2396);
				break;
			case 3:
				result = Localization.GetText(2397);
				break;
			case 4:
				result = Localization.GetText(2398);
				break;
			case 5:
				result = Localization.GetText(2399);
				break;
			case 6:
				result = Localization.GetText(2400);
				break;
			case 7:
				result = Localization.GetText(2401);
				break;
			case 8:
				result = Localization.GetText(2402);
				break;
			case 9:
				result = Localization.GetText(2403);
				break;
			case 10:
				result = Localization.GetText(2404);
				break;
			}
		}
		else if (TravellingMerchantGuy.scheduler.mbox != null && TravellingMerchantGuy.scheduler.mbox.MboxIsAvailable)
		{
			switch (randomizerForMonsterBoxText.GetNextIndex(Game1.Rnd))
			{
			case 0:
				result = Localization.GetText(2405);
				break;
			case 1:
				result = Localization.GetText(2406);
				break;
			case 2:
				result = Localization.GetText(2407);
				break;
			case 3:
				result = Localization.GetText(2408);
				break;
			case 4:
				result = Localization.GetText(2409);
				break;
			case 5:
				result = Localization.GetText(2410);
				break;
			case 6:
				result = Localization.GetText(2411);
				break;
			case 7:
				result = Localization.GetText(2412);
				break;
			case 8:
				result = Localization.GetText(2413);
				break;
			case 9:
				result = Localization.GetText(2414);
				break;
			case 10:
				result = Localization.GetText(2415);
				break;
			case 11:
				result = Localization.GetText(2416);
				break;
			case 12:
				result = Localization.GetText(2417);
				break;
			case 13:
				result = Localization.GetText(2418);
				break;
			}
		}
		else if (!player.travellingmerchentData.HasPurchasedFTBP0)
		{
			int remaining = TravellingSalesmanScheduler.FirstPackLevelRequirement - player.stats.LandBattlesWon;
			result = "Win " + remaining + " more land battles to claim my first pack!";
		}
		else if (!player.petinventory.petstatuses[1].GetUnlcoked())
		{
			int remaining = TravellingSalesmanScheduler.SecondPackLevelRequirement - player.stats.LandBattlesWon;
			result = "Win " + remaining + " more land battles to claim my next pack!";
		}
		else
		{
			switch (randomizerForNothingToSay.GetNextIndex(Game1.Rnd))
			{
			case 0:
				result = Localization.GetText(2369);
				break;
			case 1:
				result = Localization.GetText(2370);
				break;
			case 2:
				result = Localization.GetText(2371);
				break;
			case 3:
				result = Localization.GetText(2372);
				break;
			}
		}
		return result;
	}
}
