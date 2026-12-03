using System;
using TinyNiceVikings.Gashapon.BlackHandGachaGenerator;
using TinyNiceVikings.LootUsage;
using TinyNiceVikings.TutorialSystem.TownMenuTutorial;

namespace TinyNiceVikings.MerchantShop;

internal class FreeStuff
{
	public bool IsFreeStuffAvailable;

	public FreeStuff(Player player)
	{
		IsFreeStuffAvailable = false;
		if (Game1.timemanager.IsCurrentlyUsingServerTime)
		{
			bool WasServerTime = false;
			DateTime dateTimeNow = Game1.timemanager.GetDateTimeNow(out WasServerTime);
			if (WasServerTime)
			{
				DateTime dateTime = new DateTime(player.travellingmerchentData.TimeOfLastGift.Ticks);
				if (dateTime > dateTimeNow.AddHours(2.0))
				{
					dateTime = dateTimeNow.AddHours(2.0);
					player.travellingmerchentData.TimeOfLastGift = dateTime;
					player.SaveThisPlayer();
				}
				dateTime = dateTime.AddHours(8.0);
				if (dateTime < dateTimeNow)
				{
					IsFreeStuffAvailable = true;
				}
			}
		}
		if (TownTutorialManager.activetowntutorial == ActiveTownTutorial.ShowMerchantForFirstTime)
		{
			IsFreeStuffAvailable = true;
		}
	}

	public GachaPair GiveFreeStuff()
	{
		LootList lootList = new LootList(UseCon: true);
		GachaPair gachaPair = new GachaPair();
		gachaPair.SetGachaType(GACHATYPE.Resource);
		gachaPair.rarity_droptype = RarityDropType.Normal;
		switch (Game1.Rnd.Next(0, 6))
		{
		case 0:
			gachaPair.loottype = LootType.Wood;
			gachaPair.CountOrIndex = Game1.Rnd.Next(1, 3);
			break;
		case 1:
			gachaPair.loottype = LootType.Rope;
			gachaPair.CountOrIndex = Game1.Rnd.Next(1, 3);
			break;
		case 2:
			gachaPair.loottype = LootType.Nails;
			gachaPair.CountOrIndex = Game1.Rnd.Next(1, 3);
			break;
		case 3:
			gachaPair.loottype = LootType.Cloth;
			gachaPair.CountOrIndex = Game1.Rnd.Next(1, 3);
			break;
		default:
			gachaPair.SetGachaType(GACHATYPE.Gold);
			gachaPair.loottype = LootType.Gold;
			gachaPair.CountOrIndex = Game1.Rnd.Next(150, 200);
			break;
		}
		return gachaPair;
	}
}
