using System;
using System.Collections.Generic;
using SEngine;
using SEngine.Objects;
using TinyNiceVikings.Gashapon.BlackHandGachaGenerator;
using TinyNiceVikings.LootUsage;

namespace TinyNiceVikings;

internal class CheckInSystem
{
	public DateTime DayOfLastCheckIn;

	private NumberObfiscatorV1 cond;

	public int ConsecutiveDaysCheckedIn;

	public int TotalUniqueDaysCheckedIn;

	public bool TreasureTrackerHasBeenClaimedToday;

	public int WaveOfTresureTracks;

	public int LocationOfTreasureTracker;

	public bool HasClaimedDailyToday;

	public int DS;

	private bool SubscriptionActive;

	private NumberObfiscatorV1 Sub;

	public DateTime SubStartDate;

	private NumberObfiscatorV1 SubTwo;

	private bool SubHasBeenClaimedToday;

	private NumberObfiscatorV1 Subsclaimed;

	private List<int> TheFuture;

	public int TheFutureEventID_Offline;

	private DoubleBool[] bools_CntFromZero;

	public List<Bpredict> bpred_Gold;

	public List<Bpredict> bpred_Hero;

	public List<Bpredict> bpred_Res;

	public CheckInSystem()
	{
		HasClaimedDailyToday = false;
		LocationOfTreasureTracker = -1;
		WaveOfTresureTracks = -1;
		cond = new NumberObfiscatorV1(Game1.Rnd);
		Subsclaimed = new NumberObfiscatorV1(Game1.Rnd);
		Sub = new NumberObfiscatorV1(Game1.Rnd);
		SubTwo = new NumberObfiscatorV1(Game1.Rnd);
		SubHasBeenClaimedToday = true;
		SubscriptionActive = false;
		TheFutureEventID_Offline = -1;
		bools_CntFromZero = new DoubleBool[100];
		for (int i = 0; i < bools_CntFromZero.Length; i++)
		{
			bools_CntFromZero[i] = new DoubleBool(i);
		}
		bpred_Gold = new List<Bpredict>();
		bpred_Hero = new List<Bpredict>();
		bpred_Res = new List<Bpredict>();
	}

	public bool GetSubscription()
	{
		return SubscriptionActive;
	}

	public bool AllowTreasureTracker(Player player)
	{
		return player.stats.TotalRaidsAttempted > 4;
	}

	public GachaPair GetAndSetGacha(int Index)
	{
		return Index switch
		{
			0 => bpred_Res[0].Gac, 
			1 => bpred_Gold[0].Gac, 
			_ => bpred_Hero[0].Gac, 
		};
	}

	public void CheckForNewDay(Player player)
	{
		if (!Game1.timemanager.IsCurrentlyUsingServerTime || !AllowTreasureTracker(player))
		{
			return;
		}
		bool flag = false;
		int num = 0;
		DateTime dayOfLastCheckIn = DateTime.UtcNow;
		if (!FlagSettings.UseLocalTime_NotServer)
		{
			dayOfLastCheckIn = Game1.timemanager.TimeOfLastServerGet;
		}
		if (dayOfLastCheckIn.DayOfYear > DayOfLastCheckIn.DayOfYear)
		{
			flag = true;
			num = dayOfLastCheckIn.DayOfYear - DayOfLastCheckIn.DayOfYear;
		}
		else if (dayOfLastCheckIn.Year > DayOfLastCheckIn.Year)
		{
			flag = true;
			num = 365 - DayOfLastCheckIn.DayOfYear;
			if (num < 0)
			{
				num = 0;
			}
			num += dayOfLastCheckIn.DayOfYear;
		}
		else if (TotalUniqueDaysCheckedIn == 0 && player.stats.TotalRaidsAttempted <= 3)
		{
		}
		if (flag)
		{
			HasClaimedDailyToday = false;
			DayOfLastCheckIn = dayOfLastCheckIn;
			bool VallidationSucceeded = false;
			ConsecutiveDaysCheckedIn = cond.GetvallidateValue(ref VallidationSucceeded);
			if (VallidationSucceeded)
			{
				TotalUniqueDaysCheckedIn++;
			}
			if (num > 1)
			{
				ConsecutiveDaysCheckedIn = 0;
				cond.SetNewValue(ConsecutiveDaysCheckedIn);
				DS = TotalUniqueDaysCheckedIn * 5 + 3;
			}
			else if (num == 1)
			{
				ConsecutiveDaysCheckedIn++;
				cond.SetNewValue(ConsecutiveDaysCheckedIn);
				DS = TotalUniqueDaysCheckedIn * 5 + 3;
			}
			SetUpNewDay(player);
			player.SaveThisPlayer();
		}
	}

	public bool GetRewards(out bool OK)
	{
		OK = false;
		bool result = false;
		if (DS == ConsecutiveDaysCheckedIn * 5 + 3)
		{
			bool VallidationSucceeded = false;
			if (ConsecutiveDaysCheckedIn == cond.GetvallidateValue(ref VallidationSucceeded) && VallidationSucceeded)
			{
				DS = 0;
				OK = true;
				result = true;
				HasClaimedDailyToday = true;
			}
		}
		return result;
	}

	public GachaPair getdaily(int DaysCheckIn)
	{
		GachaPair gachaPair = new GachaPair();
		DaysCheckIn %= 28;
		switch (DaysCheckIn)
		{
		case 0:
			gachaPair.SetGachaType(GACHATYPE.Gold);
			gachaPair.loottype = LootType.Gold;
			gachaPair.CountOrIndex = 100;
			break;
		case 1:
			gachaPair.SetGachaType(GACHATYPE.Resource);
			gachaPair.loottype = LootType.Rope;
			gachaPair.CountOrIndex = 5;
			break;
		case 2:
			gachaPair.SetGachaType(GACHATYPE.Resource);
			gachaPair.loottype = LootType.Wood;
			gachaPair.CountOrIndex = 5;
			break;
		case 3:
			gachaPair.SetGachaType(GACHATYPE.Resource);
			gachaPair.loottype = LootType.Cloth;
			gachaPair.CountOrIndex = 5;
			break;
		case 4:
			gachaPair.SetGachaType(GACHATYPE.Resource);
			gachaPair.loottype = LootType.Nails;
			gachaPair.CountOrIndex = 5;
			break;
		case 5:
			gachaPair.SetGachaType(GACHATYPE.Gold);
			gachaPair.loottype = LootType.Gold;
			gachaPair.CountOrIndex = 150;
			break;
		case 6:
			gachaPair.SetGachaType(GACHATYPE.PremiumCurrency);
			gachaPair.loottype = LootType.None;
			gachaPair.CountOrIndex = 10;
			break;
		case 7:
			gachaPair.SetGachaType(GACHATYPE.Gold);
			gachaPair.loottype = LootType.Gold;
			gachaPair.CountOrIndex = 200;
			break;
		case 8:
			gachaPair.SetGachaType(GACHATYPE.Resource);
			gachaPair.loottype = LootType.Rope;
			gachaPair.CountOrIndex = 8;
			break;
		case 9:
			gachaPair.SetGachaType(GACHATYPE.Resource);
			gachaPair.loottype = LootType.Wood;
			gachaPair.CountOrIndex = 8;
			break;
		case 10:
			gachaPair.SetGachaType(GACHATYPE.Resource);
			gachaPair.loottype = LootType.Cloth;
			gachaPair.CountOrIndex = 8;
			break;
		case 11:
			gachaPair.SetGachaType(GACHATYPE.Resource);
			gachaPair.loottype = LootType.Nails;
			gachaPair.CountOrIndex = 8;
			break;
		case 12:
			gachaPair.SetGachaType(GACHATYPE.Gold);
			gachaPair.loottype = LootType.Gold;
			gachaPair.CountOrIndex = 350;
			break;
		case 13:
			gachaPair.SetGachaType(GACHATYPE.PremiumCurrency);
			gachaPair.loottype = LootType.None;
			gachaPair.CountOrIndex = 15;
			break;
		case 14:
			gachaPair.SetGachaType(GACHATYPE.Gold);
			gachaPair.loottype = LootType.Gold;
			gachaPair.CountOrIndex = 450;
			break;
		case 15:
			gachaPair.SetGachaType(GACHATYPE.Resource);
			gachaPair.loottype = LootType.Rope;
			gachaPair.CountOrIndex = 10;
			break;
		case 16:
			gachaPair.SetGachaType(GACHATYPE.Resource);
			gachaPair.loottype = LootType.Wood;
			gachaPair.CountOrIndex = 10;
			break;
		case 17:
			gachaPair.SetGachaType(GACHATYPE.Resource);
			gachaPair.loottype = LootType.Cloth;
			gachaPair.CountOrIndex = 10;
			break;
		case 18:
			gachaPair.SetGachaType(GACHATYPE.Resource);
			gachaPair.loottype = LootType.Nails;
			gachaPair.CountOrIndex = 10;
			break;
		case 19:
			gachaPair.SetGachaType(GACHATYPE.Gold);
			gachaPair.loottype = LootType.Gold;
			gachaPair.CountOrIndex = 600;
			break;
		case 20:
			gachaPair.SetGachaType(GACHATYPE.PremiumCurrency);
			gachaPair.loottype = LootType.None;
			gachaPair.CountOrIndex = 25;
			break;
		case 21:
			gachaPair.SetGachaType(GACHATYPE.Gold);
			gachaPair.loottype = LootType.Gold;
			gachaPair.CountOrIndex = 850;
			break;
		case 22:
			gachaPair.SetGachaType(GACHATYPE.Resource);
			gachaPair.loottype = LootType.Rope;
			gachaPair.CountOrIndex = 15;
			break;
		case 23:
			gachaPair.SetGachaType(GACHATYPE.Resource);
			gachaPair.loottype = LootType.Wood;
			gachaPair.CountOrIndex = 15;
			break;
		case 24:
			gachaPair.SetGachaType(GACHATYPE.Resource);
			gachaPair.loottype = LootType.Cloth;
			gachaPair.CountOrIndex = 15;
			break;
		case 25:
			gachaPair.SetGachaType(GACHATYPE.Resource);
			gachaPair.loottype = LootType.Nails;
			gachaPair.CountOrIndex = 15;
			break;
		case 26:
			gachaPair.SetGachaType(GACHATYPE.Gold);
			gachaPair.loottype = LootType.Gold;
			gachaPair.CountOrIndex = 1000;
			break;
		case 27:
			gachaPair.SetGachaType(GACHATYPE.PremiumCurrency);
			gachaPair.loottype = LootType.None;
			gachaPair.CountOrIndex = 50;
			break;
		}
		return gachaPair;
	}

	public bool ConfirmGachaPair(ref GachaPair gcor, Player player)
	{
		bool VallidationSucceeded = false;
		int daysCheckIn = cond.GetvallidateValue(ref VallidationSucceeded);
		GachaPair gachaPair = getdaily(daysCheckIn);
		if (gcor.loottype == gachaPair.loottype && gcor.CountOrIndex == gachaPair.CountOrIndex && gcor.GetGachaType() == gachaPair.GetGachaType() && !HasClaimedDailyToday)
		{
			HasClaimedDailyToday = true;
			return true;
		}
		gcor.loottype = LootType.Gold;
		gcor.CountOrIndex = 1;
		gcor.SetGachaType(GACHATYPE.Gold);
		player.stats.CheatIndex = CheatType.DailyRewardHack;
		player.stats.CheatCount++;
		return false;
	}

	public void SetUpNewDay(Player player)
	{
		HasClaimedDailyToday = false;
		TreasureTrackerHasBeenClaimedToday = false;
		int HighestWave;
		int highestTownIndexEvereReached = player.trophy_andworldprogress.GetHighestTownIndexEvereReached(getHighestTownFromAnyWaveForRelicDisplay: true, out HighestWave);
		if (highestTownIndexEvereReached <= 1)
		{
			LocationOfTreasureTracker = 0;
			WaveOfTresureTracks = 0;
		}
		else
		{
			LocationOfTreasureTracker = Game1.Rnd.Next(0, highestTownIndexEvereReached);
			WaveOfTresureTracks = player.trophy_andworldprogress.GetWhichWaveIsThisTownIndexFrom(LocationOfTreasureTracker);
		}
	}

	public bool IsPlayerSubscribed(bool QuickCheck)
	{
		bool flag = true;
		if (!QuickCheck)
		{
			bool WasServerTime;
			DateTime dateTimeNow = Game1.timemanager.GetDateTimeNow(out WasServerTime);
			int num = (int)(dateTimeNow - SubStartDate).TotalDays;
			if (num > 30)
			{
				SubscriptionActive = false;
				flag = false;
			}
			else if (Game1.Rnd.Next(0, 3) == 0)
			{
				bool VallidationSucceeded = false;
				int num2 = SubTwo.GetvallidateValue(ref VallidationSucceeded);
				if (VallidationSucceeded)
				{
					if (num2 == SubStartDate.Day)
					{
						if (Game1.Rnd.Next(0, 2) == 0)
						{
							if (Sub.GetvallidateValue(ref VallidationSucceeded) == SubStartDate.Month)
							{
								if (!VallidationSucceeded)
								{
									flag = false;
								}
							}
							else
							{
								flag = false;
							}
						}
					}
					else
					{
						flag = false;
					}
				}
				else
				{
					flag = false;
				}
			}
		}
		return SubscriptionActive;
	}

	public void DoSub()
	{
	}

	public void CheckOfflineEventID(int ID)
	{
		if (ID == TheFutureEventID_Offline)
		{
			return;
		}
		TheFutureEventID_Offline = ID;
		TheFuture = new List<int>();
		int num = -1;
		for (int i = 0; i < 6; i++)
		{
			int num2;
			for (num2 = num; num2 == num; num2 = Game1.Rnd.Next(0, 6))
			{
			}
			num = num2;
			TheFuture.Add(num2);
		}
	}

	public int GetNextDrop(bool ReturnValue_DoNotConsume)
	{
		if (TheFuture == null)
		{
			TheFuture = new List<int>();
			int num = -1;
			for (int i = 0; i < 6; i++)
			{
				int num2;
				for (num2 = num; num2 == num; num2 = Game1.Rnd.Next(0, 6))
				{
				}
				num = num2;
				TheFuture.Add(num2);
			}
		}
		int result = TheFuture[0];
		if (!ReturnValue_DoNotConsume)
		{
			TheFuture.RemoveAt(0);
			TheFuture.Add(Game1.Rnd.Next(0, 6));
		}
		return result;
	}

	public void ClaimTreasuerTracker()
	{
		WaveOfTresureTracks = -1;
		LocationOfTreasureTracker = -1;
		TreasureTrackerHasBeenClaimedToday = true;
	}

	public bool GetM(int Percent)
	{
		return bools_CntFromZero[Percent].getThisDropResult();
	}

	public void SaveCheckInSystem(Writer writer)
	{
		writer.WriteLong("cc", DayOfLastCheckIn.Ticks);
		writer.WriteInt("cc", ConsecutiveDaysCheckedIn);
		writer.WriteInt("cc", TotalUniqueDaysCheckedIn);
		writer.WriteBool("cc", TreasureTrackerHasBeenClaimedToday);
		writer.WriteInt("cc", WaveOfTresureTracks);
		writer.WriteInt("cc", LocationOfTreasureTracker);
		writer.WriteBool("cc", HasClaimedDailyToday);
	}

	public void LoadCheckInSystem(Reader reader, int VersionNumber_ForLoad)
	{
		long _out = 0L;
		reader.ReadLong("cc", ref _out);
		DayOfLastCheckIn = new DateTime(_out);
		reader.ReadInt("cc", ref ConsecutiveDaysCheckedIn);
		reader.ReadInt("cc", ref TotalUniqueDaysCheckedIn);
		reader.ReadBool("cc", ref TreasureTrackerHasBeenClaimedToday);
		reader.ReadInt("cc", ref WaveOfTresureTracks);
		reader.ReadInt("cc", ref LocationOfTreasureTracker);
		reader.ReadBool("cc", ref HasClaimedDailyToday);
	}

	public void SaveV29(Writer writer)
	{
		writer.WriteInt("cc", DS);
		cond.SaveObfiscator(writer);
	}

	public void LoadV29(Reader reader)
	{
		reader.ReadInt("cc", ref DS);
		cond.LoadObfiscatorValuesFromFile(Game1.Rnd, reader);
	}

	public void LoadV31(Reader reader)
	{
		int _out = 0;
		TheFuture = new List<int>();
		reader.ReadInt("cc", ref _out);
		int _out2 = 0;
		for (int i = 0; i < _out; i++)
		{
			reader.ReadInt("cc", ref _out2);
			TheFuture.Add(_out2);
		}
		reader.ReadInt("cc", ref TheFutureEventID_Offline);
	}

	public void SaveV31(Writer writer)
	{
		if (TheFuture == null)
		{
			GetNextDrop(ReturnValue_DoNotConsume: true);
		}
		writer.WriteInt("cc", TheFuture.Count);
		for (int i = 0; i < TheFuture.Count; i++)
		{
			writer.WriteInt("cc", TheFuture[i]);
		}
		writer.WriteInt("cc", TheFutureEventID_Offline);
	}

	public void LoadV32(Reader reader)
	{
		for (int i = 0; i < bools_CntFromZero.Length; i++)
		{
			bools_CntFromZero[i].LoadDoubleBool(reader);
		}
	}

	public void SaveV32(Writer writer)
	{
		for (int i = 0; i < bools_CntFromZero.Length; i++)
		{
			bools_CntFromZero[i].SaveDoubleBool(writer);
		}
	}

	public void LoadV33(Reader reader, int VersionNumberForLoad)
	{
		int _out = 0;
		reader.ReadInt("cc", ref _out);
		bpred_Gold = new List<Bpredict>();
		for (int i = 0; i < _out; i++)
		{
			Bpredict bpredict = new Bpredict();
			bpredict.LoadThisBred(reader);
			bpred_Gold.Add(bpredict);
		}
		reader.ReadInt("cc", ref _out);
		bpred_Hero = new List<Bpredict>();
		for (int j = 0; j < _out; j++)
		{
			Bpredict bpredict = new Bpredict();
			bpredict.LoadThisBred(reader);
			bpred_Hero.Add(bpredict);
		}
		reader.ReadInt("cc", ref _out);
		bpred_Res = new List<Bpredict>();
		for (int k = 0; k < _out; k++)
		{
			Bpredict bpredict = new Bpredict();
			bpredict.LoadThisBred(reader);
			bpred_Res.Add(bpredict);
		}
		if (VersionNumberForLoad < 59)
		{
			bpred_Res = new List<Bpredict>();
			bpred_Hero = new List<Bpredict>();
			bpred_Gold = new List<Bpredict>();
		}
	}

	public void SaveV33(Writer writer)
	{
		writer.WriteInt("cc", bpred_Gold.Count);
		for (int i = 0; i < bpred_Gold.Count; i++)
		{
			bpred_Gold[i].SaveThisBpre(writer);
		}
		writer.WriteInt("cc", bpred_Hero.Count);
		for (int j = 0; j < bpred_Hero.Count; j++)
		{
			bpred_Hero[j].SaveThisBpre(writer);
		}
		writer.WriteInt("cc", bpred_Res.Count);
		for (int k = 0; k < bpred_Res.Count; k++)
		{
			bpred_Res[k].SaveThisBpre(writer);
		}
	}
}
