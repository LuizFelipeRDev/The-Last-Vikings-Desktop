using System;
using System.Collections.Generic;
using SEngine;

namespace TinyNiceVikings;

internal class TravellingMerchentData
{
	public List<int> IAPIndexesPurchased;

	public DateTime TimeOfLastGift;

	public int NumberOfDaysSinceFirstPlay;

	public int NumberOfThingsShownToPlayerEver;

	public int NumberOfRaidsAttemptedOnLastPurchase;

	public int NumberOfLandBattlesWonOnLastPurchase;

	public bool HasPurchasedFTBP0;

	public TravellingMerchentData()
	{
		NumberOfRaidsAttemptedOnLastPurchase = 0;
		NumberOfLandBattlesWonOnLastPurchase = 0;
		TimeOfLastGift = default(DateTime);
		TimeOfLastGift = DateTime.UtcNow;
		IAPIndexesPurchased = new List<int>();
		TimeOfLastGift = TimeOfLastGift.AddDays(-1.0);
	}

	public void uypk(Player player)
	{
		NumberOfLandBattlesWonOnLastPurchase = player.stats.LandBattlesWon;
		NumberOfRaidsAttemptedOnLastPurchase = (int)player.stats.TotalRaidsAttempted;
	}

	// Desktop: v63 swapped the first FTB pack (now the Wolf pet pack) with the
	// repeatable supply pack. Normalise saves created before the swap so the
	// pet is kept and the supply pack counts from zero.
	public void MigrateToSwappedPacks()
	{
		bool petClaimed = IAPIndexesPurchased.Contains(1);
		IAPIndexesPurchased.Clear();
		HasPurchasedFTBP0 = petClaimed;
		if (petClaimed)
		{
			IAPIndexesPurchased.Add(0);
		}
	}

	public int GetNextIAPIndex()
	{
		bool flag = false;
		bool flag2 = false;
		for (int i = 0; i < IAPIndexesPurchased.Count; i++)
		{
			if (IAPIndexesPurchased[i] == 0)
			{
				flag = true;
			}
			else if (IAPIndexesPurchased[i] == 1)
			{
				flag2 = true;
			}
		}
		if (!flag2)
		{
			return 1;
		}
		if (!flag)
		{
			return 0;
		}
		return -1;
	}

	public void saveTravellingMerchentData(Writer writer)
	{
		writer.WriteInt("t", IAPIndexesPurchased.Count);
		for (int i = 0; i < IAPIndexesPurchased.Count; i++)
		{
			writer.WriteInt("t", IAPIndexesPurchased[i]);
		}
		writer.WriteLong("t", TimeOfLastGift.Ticks);
	}

	public void SetGiftGiven()
	{
		bool WasServerTime = false;
		DateTime dateTimeNow = Game1.timemanager.GetDateTimeNow(out WasServerTime);
		if (dateTimeNow > TimeOfLastGift)
		{
			TimeOfLastGift = dateTimeNow;
		}
		else
		{
			TimeOfLastGift = Game1.timemanager.TimeOfLastServerGet.AddDays(1.0);
		}
	}

	public void LoadTravellingMerchentData(Reader reader, int VersionNumber_ForLoad)
	{
		int _out = 0;
		reader.ReadInt("t", ref _out);
		IAPIndexesPurchased = new List<int>();
		for (int i = 0; i < _out; i++)
		{
			int _out2 = 0;
			reader.ReadInt("t", ref _out2);
			IAPIndexesPurchased.Add(_out2);
		}
		long _out3 = 0L;
		reader.ReadLong("t", ref _out3);
		TimeOfLastGift = new DateTime(_out3);
	}

	public void LoadTravellingMerchantData47(Reader reader)
	{
		reader.ReadInt("t", ref NumberOfRaidsAttemptedOnLastPurchase);
		reader.ReadInt("t", ref NumberOfLandBattlesWonOnLastPurchase);
	}

	public void SaveTravellingMerchantData47(Writer writer)
	{
		writer.WriteInt("t", NumberOfRaidsAttemptedOnLastPurchase);
		writer.WriteInt("t", NumberOfLandBattlesWonOnLastPurchase);
	}

	public void LoadTravellingMerchantData61(Reader reader)
	{
		reader.ReadBool("t", ref HasPurchasedFTBP0);
	}

	public void SaveTravellingMerchantData61(Writer writer)
	{
		writer.WriteBool("t", HasPurchasedFTBP0);
	}
}
