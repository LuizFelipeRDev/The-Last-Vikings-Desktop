using System;
using SEngine;
using SEngine.Localization;
using Spring.Comms;
using TinyNiceVikings.Economy;
using TinyNiceVikings.PVPRaid.Oponent;

namespace TinyNiceVikings;

internal class PVPTicketSystem
{
	private int MaxRaidTickets = 3;

	public int CurrentRaidTickets;

	public bool IsReadyForBattle;

	public bool IsNotReadyForBattleDueToError;

	public bool PlayerHasSeenReadyForBattle;

	private DateTime timeoflastRaid;

	private DateTime timeOfTicketReset;

	private int TicketsLeftAfterLastRaid;

	private bool TimeHasBeenSet;

	public string TimeRemainingSTring;

	public bool IsAllowedToBeClicked;

	public bool MustUploadInventory;

	public bool MustUploadArmy;

	public bool MustDoubleUploadInventory;

	public bool MustDoubleUploadArmy;

	public bool IsUploadingArmyNow;

	public bool IsUploadingInventoryNow;

	public string CurrentNemesis_Depricated;

	public PVPTicketSystem()
	{
		CurrentNemesis_Depricated = "?";
		TimeHasBeenSet = false;
		TimeRemainingSTring = "";
	}

	public void SetUploadArmy()
	{
		if (!IsUploadingArmyNow)
		{
			MustUploadArmy = true;
		}
		else
		{
			MustDoubleUploadArmy = true;
		}
	}

	public void SetUploadInventory()
	{
		if (!IsUploadingInventoryNow)
		{
			MustUploadInventory = true;
		}
		else
		{
			MustDoubleUploadArmy = true;
		}
	}

	public void UploadComplete(bool WasSuccess)
	{
		if (WasSuccess)
		{
			if (IsUploadingArmyNow)
			{
				IsUploadingArmyNow = false;
				MustUploadArmy = MustDoubleUploadArmy;
				MustDoubleUploadArmy = false;
			}
			if (IsUploadingInventoryNow)
			{
				IsUploadingInventoryNow = false;
				MustUploadInventory = MustDoubleUploadInventory;
				MustDoubleUploadInventory = false;
			}
		}
		else
		{
			IsUploadingInventoryNow = false;
			IsUploadingArmyNow = false;
			MustDoubleUploadInventory = false;
			MustDoubleUploadArmy = false;
		}
	}

	public void PVPBattleStarted_SetTime(bool PlayerWonButBotNothing, bool WasNemesis, bool WasDraw, Player player, bool IsPostBattle)
	{
		timeoflastRaid = Game1.timemanager.GetDateTimeNow(out var _);
		bool VallidationSucceeded = false;
		int num = player.playerpvpinfo.PvpStam.GetvallidateValue(ref VallidationSucceeded);
		if (VallidationSucceeded && !IsPostBattle)
		{
			player.playerpvpinfo.PvpStam.SetNewValue(num - 1);
			if (OponentManager.IsBattlingFriend)
			{
				player.playerpvpinfo.PvpStamVsFriendsRemain.SetNewValue(0);
			}
		}
		else if (!IsPostBattle)
		{
			player.playerpvpinfo.PvpStam.SetNewValue(0);
		}
		if (num - 1 <= 0)
		{
			timeOfTicketReset = timeoflastRaid.AddMinutes(EconomyData.GetTicketReset(PlayerWonButBotNothing, WasNemesis));
		}
	}

	public void UpdateCountDown(Player player)
	{
		IsNotReadyForBattleDueToError = false;
		if (!TimeHasBeenSet)
		{
			TimeHasBeenSet = true;
			bool WasServerTime;
			DateTime dateTimeNow = Game1.timemanager.GetDateTimeNow(out WasServerTime);
			if (WasServerTime)
			{
				int ticketReset = EconomyData.GetTicketReset(PlayerWonButBotNothing: false, WasNemesisBattle: false);
				timeoflastRaid = dateTimeNow.AddMinutes(-ticketReset);
				timeOfTicketReset = timeoflastRaid;
			}
			IsAllowedToBeClicked = WasServerTime;
		}
		bool flag = true;
		if (!player.socialData.HasPixonaID)
		{
			IsAllowedToBeClicked = false;
			TimeRemainingSTring = "SIGN IN";
			IsReadyForBattle = false;
			flag = true;
		}
		if (Game1.timemanager.GetDateTimeNow(out var WasServerTime2) > timeOfTicketReset || player.playerpvpinfo.PvpStam.GetUnvallidatedValue() > 0)
		{
			if (!WasServerTime2)
			{
				flag = true;
				IsAllowedToBeClicked = false;
			}
			else if (player.socialData.HasPixonaID && player.playerpvpinfo.PvpStam.GetUnvallidatedValue() > 0)
			{
				TimeRemainingSTring = player.playerpvpinfo.PvpStam.GetUnvallidatedValue() + " BATTLES READY!";
				IsReadyForBattle = true;
				flag = false;
				IsAllowedToBeClicked = true;
			}
			else if (player.socialData.HasPixonaID && player.playerpvpinfo.PvpStam.GetUnvallidatedValue() <= 0)
			{
				int num = 6;
				player.playerpvpinfo.PvpStam.SetNewValue(num / 2 + 1);
				player.playerpvpinfo.PvpStamVsFriendsRemain.SetNewValue(1);
			}
		}
		if (!WasServerTime2 || !SpringCommManager.Singleton.IsSessionConnected || !TimeHasBeenSet || flag)
		{
			IsAllowedToBeClicked = false;
			IsReadyForBattle = false;
			PlayerHasSeenReadyForBattle = false;
			TimeRemainingSTring = TextFunctions.GetTimeRemainingStatusString(new TimeSpan(Game1.timemanager.GetDateTimeNow(out WasServerTime2).Ticks), new TimeSpan(timeOfTicketReset.Ticks));
			if (!WasServerTime2 || !SpringCommManager.Singleton.IsSessionConnected || !TimeHasBeenSet)
			{
				IsNotReadyForBattleDueToError = true;
				TimeRemainingSTring = Localization.GetText(1320);
			}
		}
	}

	public void ActivateRouteIconView(Player player)
	{
	}

	public void SaveV7(Writer writer)
	{
		writer.WriteBool("p", MustUploadInventory);
		writer.WriteBool("p", MustUploadArmy);
		writer.WriteString("p", CurrentNemesis_Depricated);
	}

	public void SaveV13(Writer writer)
	{
		writer.WriteLong("p", timeoflastRaid.Ticks);
		writer.WriteLong("p", timeOfTicketReset.Ticks);
	}

	public void LoadV7(Reader reader)
	{
		reader.ReadBool("p", ref MustUploadInventory);
		reader.ReadBool("p", ref MustUploadArmy);
		reader.ReadString("p", ref CurrentNemesis_Depricated);
	}

	public void LoadV13(Reader reader)
	{
		long _out = 0L;
		reader.ReadLong("p", ref _out);
		timeoflastRaid = new DateTime(_out);
		if (_out > 0)
		{
			TimeHasBeenSet = true;
		}
		_out = 0L;
		reader.ReadLong("p", ref _out);
		timeOfTicketReset = new DateTime(_out);
	}
}
