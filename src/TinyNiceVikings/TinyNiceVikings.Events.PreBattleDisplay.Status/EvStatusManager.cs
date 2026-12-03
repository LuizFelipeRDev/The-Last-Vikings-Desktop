using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Localization;
using SEngine.Objects;
using TinyNiceVikings.Events.CurrentEvent;
using TinyNiceVikings.Network;

namespace TinyNiceVikings.Events.PreBattleDisplay.Status;

internal class EvStatusManager
{
	private StatusEntryBar LocalPlayersScore;

	private StatusEntryBar PartyScore;

	private StatusEntryBar Rank;

	private StatusEntryBar Time;

	private StatusEntryBar Progress;

	private StatusEntryBar TopWave;

	private int EventID;

	private bool WaitingForServerRank;

	private bool UsingRank;

	private bool UsingTime;

	private bool UsingTopWave;

	private bool UsingCountDown;

	private DateTime endtime;

	private float WaitTimer;

	private DateTime LastPolledRefreshEvents;

	private bool HasRecord;

	public EvStatusManager(int EventID, Player player, int Page, bool FirstLoadOfPage)
	{
		WaitTimer = 10f;
		LastPolledRefreshEvents = default(DateTime);
		int num = 0;
		Progress = new StatusEntryBar(num, Localization.GetText(252), Heading: true);
		num++;
		HasRecord = false;
		if (Page < 1)
		{
			if (player.worldbossstatus.HasPlayerPlayedThisEvent(EventID))
			{
				HasRecord = true;
			}
			int score = player.worldbossstatus.getScore(EventID);
			score = player.worldbossstatus.GetCoOpScore(EventID, QuickGet: true);
			PartyScore = new StatusEntryBar(num, Localization.GetText(253) + score);
			num++;
			if (Page == 0 && FirstLoadOfPage)
			{
				Rank = new StatusEntryBar(num, Localization.GetText(254));
				WaitingForServerRank = true;
				PartyScore.Text = Localization.GetText(255);
			}
			else
			{
				WaitingForServerRank = false;
				Rank = new StatusEntryBar(num, Localization.GetText(256));
			}
			num++;
			UsingRank = true;
			if (Page == 0)
			{
				if (CurrentEventStaticHolder.HasCurrentlyActiveEvent)
				{
					endtime = CurrentEventStaticHolder.QuickGet_CURRENTLYACTIVE_CheckFirst(QuickGet: true).EventEndTime;
					UsingCountDown = true;
				}
				Time = new StatusEntryBar(num, Localization.GetText(257));
				num++;
			}
			else
			{
				Time = new StatusEntryBar(num, Localization.GetText(1315));
				num++;
			}
			UsingTime = true;
			TopWave = new StatusEntryBar(num, Localization.GetText(259) + player.worldbossstatus.GetMaxWaveReached(EventID));
			UsingTopWave = true;
		}
		else
		{
			PartyScore = new StatusEntryBar(num, Localization.GetText(238));
			num++;
		}
	}

	public void UpdateEvStatusManager(float DeltaTime, int Page, Player player, PageStatusManager pagestatusmanager)
	{
		Progress.UpdateStatusEntryBar(DeltaTime);
		PartyScore.UpdateStatusEntryBar(DeltaTime);
		UpdateScoreAndRank(DeltaTime, pagestatusmanager, Page);
		UpdateTime(DeltaTime);
		if (UsingTopWave)
		{
			TopWave.UpdateStatusEntryBar(DeltaTime);
		}
	}

	private void UpdateScoreAndRank(float DeltaTime, PageStatusManager pagestatusmanager, int Page)
	{
		if (pagestatusmanager.IsPageWaiting(Page))
		{
			if (Page == 1)
			{
				PartyScore.Text = Localization.GetText(238);
			}
			else
			{
				PartyScore.Text = Localization.GetText(255);
				Rank.Text = Localization.GetText(254);
				Rank.TextAlphaMod = 0.2f + FlashingAlpha.Medium.fAlpha * 0.2f;
				PartyScore.TextAlphaMod = Rank.TextAlphaMod;
			}
		}
		else
		{
			PartyScore.Text = pagestatusmanager.GetPartyScore(Page, Localization.GetText(260));
			Rank.Text = pagestatusmanager.GetRank(Page, Localization.GetText(1711));
			Rank.TextAlphaMod = 1f;
			PartyScore.TextAlphaMod = 1f;
		}
		if (UsingRank)
		{
			Rank.UpdateStatusEntryBar(DeltaTime);
		}
	}

	public string GetDifferenceInTimeAsString_TwoPrimeDigitOnly(DateTime End_Time, DateTime TimeNow)
	{
		try
		{
			TimeSpan timeSpan = End_Time.Subtract(TimeNow);
			if (timeSpan.Days >= 1)
			{
				return timeSpan.Days + "d " + timeSpan.Hours + "h " + timeSpan.Minutes + "m " + timeSpan.Seconds + "s ";
			}
			if (timeSpan.Hours >= 1)
			{
				return timeSpan.Hours + "h " + timeSpan.Minutes + "m " + timeSpan.Seconds + "s ";
			}
			if (timeSpan.Minutes >= 1)
			{
				return timeSpan.Minutes + "m " + timeSpan.Seconds + "s ";
			}
			if (timeSpan.Seconds >= 1)
			{
				return timeSpan.Seconds + "s ";
			}
			return timeSpan.Seconds + "s ";
		}
		catch
		{
			return "xx";
		}
	}

	private void UpdateTime(float DeltaTime)
	{
		if (!UsingTime)
		{
			return;
		}
		if (UsingCountDown)
		{
			bool WasServerTime;
			DateTime dateTimeNow = Game1.timemanager.GetDateTimeNow(out WasServerTime);
			if (dateTimeNow > endtime)
			{
				Time.Text = Localization.GetText(261);
				if (CurrentEventStaticHolder.HasCurrentlyActiveEvent && DateTime.Now > LastPolledRefreshEvents.AddMinutes(1.0))
				{
					LastPolledRefreshEvents = DateTime.Now;
					CurrentEventStaticHolder.RefreshActiveTimings();
					if (!CurrentEventStaticHolder.HasCurrentlyActiveEvent)
					{
						PersistentNetworkManager.GetEvent = true;
					}
				}
			}
			else
			{
				Time.Text = Localization.GetText(262) + GetDifferenceInTimeAsString_TwoPrimeDigitOnly(endtime, dateTimeNow);
			}
		}
		Time.UpdateStatusEntryBar(DeltaTime);
	}

	private int GetIDForPageOneOrMinuOne(int ThisPage)
	{
		int result = -1;
		switch (ThisPage)
		{
		case 0:
			if (CurrentEventStaticHolder.HasCurrentlyActiveEvent)
			{
				result = CurrentEventStaticHolder.QuickGet_CURRENTLYACTIVE_CheckFirst(QuickGet: true).Event_ID;
			}
			break;
		case -1:
			if (CurrentEventStaticHolder.HasCurrentlyActiveEvent)
			{
				result = CurrentEventStaticHolder.QuickGet_CURRENTLYACTIVE_CheckFirst(QuickGet: true).Event_ID;
			}
			break;
		}
		return result;
	}

	private void UpdateRank(int NewRank, int NewScore, Player player, int EventUID)
	{
		PartyScore.Text = Localization.GetText(253) + player.worldbossstatus.getScore(EventUID);
		if (NewScore == 0)
		{
			WaitingForServerRank = false;
			Rank.TextAlphaMod = 1f;
			Rank.Text = Localization.GetText(263);
		}
		else if (NewRank < 0)
		{
			WaitingForServerRank = true;
			Rank.Text = Localization.GetText(254);
			PartyScore.Text = Localization.GetText(255);
		}
	}

	public void StartExit()
	{
		PartyScore.Exit();
		if (UsingRank)
		{
			Rank.Exit();
		}
		if (UsingTime)
		{
			Time.Exit();
		}
		if (UsingTopWave)
		{
			TopWave.Exit();
		}
		Progress.Exit();
	}

	public void DrawEvStatusManager(SpriteBatch pointspritebatch)
	{
		Progress.DrawStatusEntryBar(pointspritebatch, Vector2.Zero);
		PartyScore.DrawStatusEntryBar(pointspritebatch, Vector2.Zero);
		if (UsingRank)
		{
			Rank.DrawStatusEntryBar(pointspritebatch, Vector2.Zero);
		}
		if (UsingTime)
		{
			Time.DrawStatusEntryBar(pointspritebatch, Vector2.Zero);
		}
		if (UsingTopWave)
		{
			TopWave.DrawStatusEntryBar(pointspritebatch, Vector2.Zero);
		}
	}
}
