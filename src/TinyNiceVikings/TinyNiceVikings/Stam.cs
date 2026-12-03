using System;
using SEngine;
using SEngine.Localization;
using SEngine.Objects;
using TinyNiceVikings.Boats;
using TinyNiceVikings.Economy;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.Pets.InGame;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings;

internal class Stam
{
	public int StaminaRemaining;

	public int StaminaCap;

	private NumberObfiscatorV1 nbt;

	private NumberObfiscatorV1 nbcap;

	private long Last_UnvallidatedTimeSaminaCapBreached;

	private long Last_OutOfDatesServerTimeWhenTimeSaminaCapBreached;

	private long LastStimainaGivenTime;

	private long LastStaminaSpentTime;

	private bool WaitingForServerTimeToHardSetStamina;

	private int UsedLocalTimeCounter;

	internal static bool MustConnectToTheInternetForStamina;

	private int minutes;

	public Stam(int Mins, int StartStam = 0)
	{
		minutes = Mins;
		MustConnectToTheInternetForStamina = false;
		WaitingForServerTimeToHardSetStamina = false;
		Last_UnvallidatedTimeSaminaCapBreached = -1L;
		LastStimainaGivenTime = -1L;
		nbcap = new NumberObfiscatorV1(Game1.Rnd);
		StaminaRemaining = StartStam;
		nbcap.SetNewValue(StaminaRemaining);
		nbt = new NumberObfiscatorV1(Game1.Rnd);
		StaminaCap = nbcap.GetUnvallidatedValue();
		nbt.SetNewValue(StaminaCap);
		bool flag = false;
	}

	public int AddStaminaFromAd(Player player, out int AmmountToGoveWithoutCap)
	{
		bool VallidationSucceeded = true;
		StaminaRemaining = nbt.GetvallidateValue(ref VallidationSucceeded);
		int num = nbcap.GetvallidateValue(ref VallidationSucceeded);
		int num2 = num - StaminaRemaining;
		AmmountToGoveWithoutCap = (int)Math.Ceiling((float)num / 4f);
		int num3 = AmmountToGoveWithoutCap;
		if (num3 > num2)
		{
			num3 = num2;
		}
		if (num3 < 10)
		{
			num3 = 10;
		}
		nbt.SetNewValue(StaminaRemaining + num3);
		return num3;
	}

	public string GetNextStaminaString(out bool StminaShouldChange)
	{
		StminaShouldChange = false;
		string text = " ";
		if (StaminaRemaining >= StaminaCap)
		{
			text = "";
		}
		else if (!MustConnectToTheInternetForStamina)
		{
			bool WasServerTime;
			DateTime dateTimeNow = Game1.timemanager.GetDateTimeNow(out WasServerTime);
			DateTime dateTime = new DateTime(LastStimainaGivenTime).AddMinutes(minutes * 2);
			text = Localization.GetText(1316) + TimeUtils.GetDifferenceInTimeAsString(new DateTime(LastStimainaGivenTime).AddMinutes(minutes * 2), dateTimeNow);
			if (dateTimeNow >= dateTime)
			{
				StminaShouldChange = true;
			}
		}
		else
		{
			text = "NEEDS SERVER";
		}
		return text;
	}

	public void VallidateGameStam(Player player)
	{
		BoatType boattypeforseabattle = BoatType.None;
		Weapon weaponforlandbattle = Weapon.None;
		HEROTYPE Heroforlandbattle = HEROTYPE.None;
		int HeroStones = 0;
		int PetTokens = 0;
		PETTYPE pettype = PETTYPE.None;
		int AdditionalStminaNibblets = 0;
		int num = 0;
		for (int i = 0; i < TargetRewards.MaxRewards; i++)
		{
			TargetRewards.GetRewardToLevel(i, out var TownID, out var Wave);
			if (player.trophy_andworldprogress.trophiesandprogress_FullWave.Count > Wave && player.trophy_andworldprogress.trophiesandprogress_FullWave[Wave].relicstatuses.Length > TownID && player.trophy_andworldprogress.trophiesandprogress_FullWave[Wave].relicstatuses[TownID].Thisrelicstatus != RELICSTATUS.NOTHELD)
			{
				TargetRewards.GetRewardIndexToReward(i, ref boattypeforseabattle, ref weaponforlandbattle, ref Heroforlandbattle, ref HeroStones, ref PetTokens, ref pettype, ref AdditionalStminaNibblets);
				num += AdditionalStminaNibblets;
				AdditionalStminaNibblets = 0;
			}
		}
		num += StaminaCosts.StartingStamina;
		if (nbcap.GetUnvallidatedValue() != num)
		{
			StaminaCap = num;
			nbcap.ForceSetNewValue(Game1.Rnd, num);
			nbt.ForceSetNewValue(Game1.Rnd, StaminaCap);
			StaminaRemaining = StaminaCap;
		}
	}

	public void CheckStminaAgainstClock()
	{
		CheckForFirstPlay();
		bool TimeHasBeenSet = false;
		bool WasServerTime;
		DateTime dateTimeNow = Game1.timemanager.GetDateTimeNow(out WasServerTime);
		MustConnectToTheInternetForStamina = false;
		if (!WasServerTime)
		{
			DateTime lastServerTime = Game1.timemanager.GetLastServerTime(out TimeHasBeenSet);
			if (TimeHasBeenSet)
			{
				DateTime dateTime = lastServerTime.AddDays(2.0);
				if (dateTime < dateTimeNow)
				{
					MustConnectToTheInternetForStamina = true;
				}
			}
		}
		if (!MustConnectToTheInternetForStamina)
		{
			int num = GetCurrentStamina(QuickGet: true);
			int num2 = GetStamcap(QuickGet: true) - GetCurrentStamina(QuickGet: true);
			DateTime dateTime2 = new DateTime(LastStimainaGivenTime);
			for (int i = 0; i < num2; i++)
			{
				dateTime2 = dateTime2.AddMinutes(minutes * 2);
				if (dateTime2 < dateTimeNow)
				{
					num++;
					nbt.ForceSetNewValue(Game1.Rnd, num);
					StaminaRemaining = num;
					LastStimainaGivenTime = dateTime2.Ticks;
				}
			}
		}
		if (WasServerTime && dateTimeNow > new DateTime(LastStimainaGivenTime).AddDays(1.0))
		{
			DateTime dateTime3 = dateTimeNow;
			LastStimainaGivenTime = dateTime3.AddDays(1.0).Ticks;
		}
	}

	private void CheckForFirstPlay()
	{
		if (LastStimainaGivenTime != -1)
		{
			return;
		}
		LastStimainaGivenTime = Game1.timemanager.GetDateTimeNow(out var WasServerTime).Ticks;
		if (!WasServerTime)
		{
			bool TimeHasBeenSet;
			long ticks = Game1.timemanager.GetLastServerTime(out TimeHasBeenSet).Ticks;
			if (TimeHasBeenSet)
			{
				LastStimainaGivenTime = ticks;
			}
		}
	}

	public void CheckStminaAgainstClockDepricated()
	{
		CheckForFirstPlay();
		int num = 10;
		if (WaitingForServerTimeToHardSetStamina)
		{
			bool TimeHasBeenSet = false;
			bool WasServerTime;
			DateTime dateTime = Game1.timemanager.GetDateTimeNow(out WasServerTime);
			if (!WasServerTime)
			{
				dateTime = Game1.timemanager.GetLastServerTime(out TimeHasBeenSet);
			}
			if (WasServerTime || TimeHasBeenSet)
			{
				if (Last_UnvallidatedTimeSaminaCapBreached < dateTime.Ticks)
				{
					if (Last_UnvallidatedTimeSaminaCapBreached > -1)
					{
						LastStimainaGivenTime = Last_UnvallidatedTimeSaminaCapBreached;
					}
					else
					{
						LastStimainaGivenTime = Game1.timemanager.GetDateTimeNow(out WasServerTime).Ticks;
					}
					WaitingForServerTimeToHardSetStamina = false;
				}
				else
				{
					nbt.ForceSetNewValue(Game1.Rnd, 0);
					StaminaRemaining = 0;
				}
			}
			else
			{
				MustConnectToTheInternetForStamina = true;
			}
		}
		if (WaitingForServerTimeToHardSetStamina)
		{
			return;
		}
		DateTime dateTime2 = default(DateTime);
		dateTime2 = Game1.timemanager.GetDateTimeNow(out var WasServerTime2);
		if (WasServerTime2)
		{
		}
		if (!WasServerTime2)
		{
			dateTime2 = Game1.timemanager.GetLastServerTime(out WasServerTime2);
			bool WasServerTime3;
			DateTime dateTimeNow = Game1.timemanager.GetDateTimeNow(out WasServerTime3);
		}
		if (!WasServerTime2 || GetCurrentStamina(QuickGet: true) >= GetStamcap(QuickGet: true))
		{
			return;
		}
		int num2 = GetCurrentStamina(QuickGet: true);
		int num3 = GetStamcap(QuickGet: true) - GetCurrentStamina(QuickGet: true);
		DateTime dateTime3 = new DateTime(LastStimainaGivenTime);
		for (int i = 0; i < num3; i++)
		{
			dateTime3 = dateTime3.AddMinutes(num);
			if (dateTime3 < dateTime2)
			{
				num2++;
				nbt.ForceSetNewValue(Game1.Rnd, num2);
				StaminaRemaining = num2;
				LastStimainaGivenTime = dateTime3.Ticks;
			}
		}
	}

	public bool UseStamina(int ValueToUse)
	{
		bool result = false;
		bool flag = false;
		int currentStamina = GetCurrentStamina(QuickGet: false);
		if (currentStamina >= ValueToUse)
		{
			int currentStamina2 = GetCurrentStamina(QuickGet: true);
			if (currentStamina > -currentStamina2)
			{
				bool WasServerTime = false;
				LastStimainaGivenTime = Game1.timemanager.GetDateTimeNow(out WasServerTime).Ticks;
			}
			nbt.SetNewValue(currentStamina - ValueToUse);
			StaminaRemaining = currentStamina - ValueToUse;
			result = true;
		}
		return result;
	}

	public bool UseStaminaDepricated(int ValueToUse)
	{
		bool flag = false;
		bool flag2 = false;
		int currentStamina = GetCurrentStamina(QuickGet: false);
		if (currentStamina >= ValueToUse)
		{
			if (currentStamina >= GetStamcap(QuickGet: false))
			{
				bool WasServerTime = false;
				DateTime dateTimeNow = Game1.timemanager.GetDateTimeNow(out WasServerTime);
				if (WasServerTime && !WaitingForServerTimeToHardSetStamina)
				{
					LastStimainaGivenTime = dateTimeNow.Ticks;
					Last_UnvallidatedTimeSaminaCapBreached = dateTimeNow.Ticks;
				}
				else if (!WaitingForServerTimeToHardSetStamina)
				{
					WaitingForServerTimeToHardSetStamina = true;
					bool TimeHasBeenSet;
					DateTime lastServerTime = Game1.timemanager.GetLastServerTime(out TimeHasBeenSet);
					if (TimeHasBeenSet && dateTimeNow > lastServerTime && dateTimeNow.Ticks > Last_UnvallidatedTimeSaminaCapBreached)
					{
						Last_UnvallidatedTimeSaminaCapBreached = dateTimeNow.Ticks;
					}
				}
			}
			nbt.SetNewValue(currentStamina - ValueToUse);
			StaminaRemaining = currentStamina - ValueToUse;
			return true;
		}
		return false;
	}

	public int GetStamcap(bool QuickGet)
	{
		if (!QuickGet)
		{
			bool VallidationSucceeded = false;
			StaminaCap = nbcap.GetvallidateValue(ref VallidationSucceeded);
			if (!VallidationSucceeded)
			{
				nbcap.ForceSetNewValue(Game1.Rnd, 10);
				StaminaCap = 10;
			}
		}
		return StaminaCap;
	}

	public void GiveStamina(int StmainaToGive)
	{
		bool VallidationSucceeded = false;
		StaminaRemaining = nbt.GetvallidateValue(ref VallidationSucceeded);
		StaminaRemaining += StmainaToGive;
		nbt.ForceSetNewValue(Game1.Rnd, StaminaRemaining);
	}

	public int GetCurrentStamina(bool QuickGet)
	{
		if (!FlagSettings.UseStamina)
		{
			return 5;
		}
		if (!QuickGet)
		{
			CheckStminaAgainstClock();
			bool VallidationSucceeded = false;
			StaminaRemaining = nbt.GetvallidateValue(ref VallidationSucceeded);
		}
		if (StaminaRemaining == 0)
		{
		}
		return StaminaRemaining;
	}

	public void Savestam(Writer writer)
	{
		nbcap.SaveObfiscator(writer);
		writer.WriteLong("s", LastStimainaGivenTime);
		nbt.SaveObfiscator(writer);
		writer.WriteLong("s", Last_UnvallidatedTimeSaminaCapBreached);
		writer.WriteBool("s", WaitingForServerTimeToHardSetStamina);
		writer.WriteLong("s", Last_OutOfDatesServerTimeWhenTimeSaminaCapBreached);
	}

	public void LoadStam(Reader reader, Player player, bool VallidateGameStamina)
	{
		bool VallidationSucceeded = false;
		nbcap.LoadObfiscatorValuesFromFile(Game1.Rnd, reader);
		StaminaCap = nbcap.GetvallidateValue(ref VallidationSucceeded);
		reader.ReadLong("s", ref LastStimainaGivenTime);
		nbt.LoadObfiscatorValuesFromFile(Game1.Rnd, reader);
		StaminaRemaining = nbt.GetvallidateValue(ref VallidationSucceeded);
		reader.ReadLong("s", ref Last_UnvallidatedTimeSaminaCapBreached);
		reader.ReadBool("s", ref WaitingForServerTimeToHardSetStamina);
		reader.ReadLong("s", ref Last_OutOfDatesServerTimeWhenTimeSaminaCapBreached);
		if (VallidateGameStamina)
		{
			VallidateGameStam(player);
		}
	}

	public void LoadStamAdd(Reader reader)
	{
		reader.ReadInt("s", ref UsedLocalTimeCounter);
	}

	public void SaveStamAdd(Writer writer)
	{
		writer.WriteInt("s", UsedLocalTimeCounter);
	}
}
