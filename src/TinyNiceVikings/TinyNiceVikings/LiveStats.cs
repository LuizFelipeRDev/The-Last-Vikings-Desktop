using System;
using System.Collections.Generic;
using SEngine;
using SEngine.Localization;
using Spring.Comms;
using TinyNiceVikings.Events.CurrentEvent;
using TinyNiceVikings.Game.GameBoat;
using TinyNiceVikings.Game.GameBoat.BoatArmy;
using TinyNiceVikings.Game.TownAttackIcon;
using TinyNiceVikings.Game.World.Data;
using TinyNiceVikings.LandBattles.SpecialAttack;
using TinyNiceVikings.Network;
using TinyNiceVikings.Network.Leaderboard;
using TinyNiceVikings.Pets;
using TinyNiceVikings.Processors;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.Pixona;
using TinyNiceVikings.TownMenu.RoutePicker;
using TinyNiceVikings.WorldLayout;

namespace TinyNiceVikings;

internal class LiveStats
{
	public bool FindMyFriendWithACode = false;

	public string FriendCodeToFind;

	public bool HasShownUnassignedWeaponsReminder;

	public bool HasShownHeroreadyToAscend;

	public bool HasShownForgeReminder;

	public bool HasShownBuyBoat;

	public bool HasShownOdinTakeRelic;

	internal static bool BarricadeJustDestroyed = false;

	internal static bool PlayerHasEarnedOrUsedResources = true;

	internal static bool EventIDRetrievedFromServer;

	internal static int EventID;

	public bool WasPVPLoss;

	public bool WasPVPDraw;

	public bool WasNemesisLoss;

	public bool IsDownloadingLongestDistanceScore_ToOverwriteLocal;

	public float RunStartPoint;

	public int CurrentDistainceForRun;

	public int CurrentDistainceDoneInPreviousWaves_AddToCurrent;

	public float CurrentDistainceForRun_PreviousWvesAddToCurrent;

	public string csrun;

	public int TownsGonePast;

	public float UnmodifiedDistanceForRun;

	public bool LocalPlayerHasBestScore;

	public string cs;

	private TownName townname;

	public int PreviousBest;

	public bool getLocalPlayersScoreFromleaderboard;

	public bool HasGotScoreFromServer;

	public int PreviousUploadedBestScore_Unmultiplied;

	public DateTime NextAllowedLeaderBoardRequestForFriends;

	public bool WaitingForFriendsLeaderBoards;

	public List<LeaderBoardEntry> Friendleaderboardentries;

	public List<LeaderBoardEntry> LeaderboardFriendsJustBeaten;

	public DateTime NextAllowedLeaderBoardRequestForGlobal;

	public bool WaitingForGlobalLeaderBoards;

	internal static bool JustRecievedGlobalLeaderBoards;

	public List<LeaderBoardEntry> GloballeaderboardentriesAroundMe;

	public int CurrentEvLB;

	public int ELBID;

	public DateTime NextAllowedWorldBest;

	public bool WaitingForWorldBestLeaderBoards;

	internal static bool JustRecievedWorldBestLeaderBoards;

	public List<LeaderBoardEntry> WorldBestLeaderboards;

	public DateTime NextAllowedEventLEaderBoardRequest;

	public int TotalRelicsHeld;

	public int HighestLevelRelicHeld;

	public int TotalWeaponsHeld;

	public bool JustLostTrophyToOdin;

	private bool ForceSetNames;

	public bool HasRetrievedFriendsLeaderBoard;

	public bool HasTriedToSignInToSpringCentre;

	public bool LastestScoreHasBeenUploadedToSpringCenter;

	public bool WillTryToSignInToFacebook;

	public DateTime LastTimeNewNameRegistered;

	public bool HasTriedToResetPlayerServerBattleCounts;

	public bool TryToResetServerBattleCounts;

	internal static int TotalLandShieldsHeld;

	internal static int HighestLandBattleEverReached;

	public int PlayerHasReloadedThisManyTimes;

	public int CurrentEventScore;

	public float MV;

	private float Ev_Dist;

	private float ScrtEv_Dist;

	public int EvLev;

	public bool NewLevel;

	public int PreviousEvLvl;

	public bool IsOnHold;

	private bool WasOnHold;

	public bool EvCht;

	public int EvSubLvl;

	public int EnemyProjectilesDestroyed;

	public bool ZodIn;

	private bool ScorSub;

	private int Tkn;

	public int LastTriedEID;

	internal static bool CloudSaveFailedDidNotExist = false;

	public bool EventScoreNotSavedDueToTimeOutException;

	public int EventID_LastSTarted;

	public int ScoreLastEventRun;

	public bool ShowAutoFireHint;

	public LiveStats()
	{
		LastTimeNewNameRegistered = default(DateTime);
		WillTryToSignInToFacebook = false;
		HasGotScoreFromServer = false;
		getLocalPlayersScoreFromleaderboard = false;
		LastestScoreHasBeenUploadedToSpringCenter = true;
		TotalLandShieldsHeld = 0;
		Ev_Dist = 0f;
		EvLev = 0;
		IsOnHold = true;
		ScrtEv_Dist = 0f;
		EvCht = false;
		EnemyProjectilesDestroyed = 0;
		ZodIn = false;
	}

	public void StartGame(float StartPointForRun, Player player)
	{
		SpecialAttackManager.SpecialAttackLerperForAllUI = 0f;
		SpecialAttackManager.SpecialAttackIsActive = false;
		SpecialAttackManager.SpecialAttackJustFinished = false;
		SubSeatGroupManager.ResetOnBattleSTart();
		TownAttackIcon_O.ForceShowTapDueToCollosus = false;
		Tkn = 0;
		EnemyProjectilesDestroyed = 0;
		ScorSub = false;
		RunStartPoint = StartPointForRun;
		LeaderboardFriendsJustBeaten = new List<LeaderBoardEntry>();
		CurrentDistainceForRun_PreviousWvesAddToCurrent = 0f;
		CurrentDistainceDoneInPreviousWaves_AddToCurrent = 0;
		TownsGonePast = 0;
		UnmodifiedDistanceForRun = 0f;
		CurrentDistainceForRun = 0;
		PreviousBest = player.stats.GetBestDistance_DisplayInt();
		townname = EnemyProjectilesWaveData.currenttown;
		CurrentDistainceDoneInPreviousWaves_AddToCurrent = 0;
		BarricadeJustDestroyed = false;
		CurrentEventScore = 0;
		Tkn = 0;
		MV = 0f;
		ShowAutoFireHint = false;
		if (RouteSelectionManager.currentlyselectedRoute == Route.WorldBoss)
		{
			EventID_LastSTarted = -1;
			if (CurrentEventStaticHolder.HasCurrentlyActiveEvent)
			{
				EventID_LastSTarted = CurrentEventStaticHolder.QuickGet_CURRENTLYACTIVE_CheckFirst(QuickGet: true).Event_ID;
			}
		}
		else if (player.stats.IsUsingAutoFire)
		{
			player.stats.PlayerHasUsedAutoFire = true;
		}
	}

	public string GetFaceBookAccessToken()
	{
		return VikingFacebookHandler.FaceBookAccessToken;
	}

	public void DoNewxtWave()
	{
		CurrentDistainceForRun_PreviousWvesAddToCurrent += UnmodifiedDistanceForRun;
		CurrentDistainceDoneInPreviousWaves_AddToCurrent = (int)(CurrentDistainceForRun_PreviousWvesAddToCurrent * 0.01f);
		CurrentDistainceForRun = 0;
		UnmodifiedDistanceForRun = 0f;
		RunStartPoint = 0f;
	}

	public void AddTKN()
	{
		Tkn -= 2;
	}

	public int GetTKN()
	{
		return Tkn / 2 * -1;
	}

	public void AssignLeaderBoard(List<LeaderBoardEntry> leaderboardentries, LEADERBOARDTYPE leaderboardtype)
	{
		switch (leaderboardtype)
		{
		case LEADERBOARDTYPE.Friends:
			ForceSetNames = true;
			Friendleaderboardentries = leaderboardentries;
			HasRetrievedFriendsLeaderBoard = true;
			break;
		case LEADERBOARDTYPE.AllPlayers:
			JustRecievedGlobalLeaderBoards = true;
			GloballeaderboardentriesAroundMe = leaderboardentries;
			break;
		default:
			WorldBestLeaderboards = leaderboardentries;
			JustRecievedWorldBestLeaderBoards = true;
			break;
		}
	}

	public void UpdateLiveStats(Player player)
	{
		if (EventIDRetrievedFromServer)
		{
			EventIDRetrievedFromServer = false;
			if (EventID > -1)
			{
				if (player.worldbossstatus.CurrentEventUID != EventID)
				{
					PersistentNetworkManager.GetEvent = true;
				}
			}
			else if (player.worldbossstatus.CurrentEventUID > -1)
			{
				PersistentNetworkManager.GetEvent = true;
			}
		}
		if (WillTryToSignInToFacebook && Game1.gamestate == GameState.Menu)
		{
			bool flag = true;
			if (GetOS_VersionNumber.GetOSVersionNumber().X >= 6)
			{
			}
			WillTryToSignInToFacebook = false;
			if (!flag)
			{
			}
		}
		if (!ForceSetNames)
		{
			return;
		}
		ForceSetNames = false;
		for (int i = 0; i < player.friendslist.friends.Count; i++)
		{
			bool HasThisID;
			string thisUID = player.friendslist.friends[i].GetThisUID(SocialType.Vikings_UID, out HasThisID);
			if (!HasThisID)
			{
				continue;
			}
			for (int j = 0; j < Friendleaderboardentries.Count; j++)
			{
				if (Friendleaderboardentries[j].UserID == thisUID)
				{
					Friendleaderboardentries[j].PlayerDisplayName = player.friendslist.friends[i].CurrentDisplayName;
				}
			}
		}
	}

	public void UpdateLiveStatsDuringGame()
	{
		if (RouteSelectionManager.currentlyselectedRoute != Route.WorldBoss)
		{
			if (!InGamePetManager.SaviourIsActive)
			{
				int num = (int)(inGameBoatPositionController.CurrentBoatPosition - RunStartPoint);
				if ((float)num + CurrentDistainceForRun_PreviousWvesAddToCurrent > UnmodifiedDistanceForRun)
				{
					UnmodifiedDistanceForRun = num;
					CurrentDistainceForRun = (int)(UnmodifiedDistanceForRun * 0.01f) + CurrentDistainceDoneInPreviousWaves_AddToCurrent;
				}
			}
			if (townname == TownName.England1 && TownsGonePast == 0 && inGameBoatPositionController.CurrentBoatPosition > (float)WorldLayoutData.GetTownLocation(0))
			{
				TownsGonePast++;
			}
			if (townname != EnemyProjectilesWaveData.currenttown)
			{
				TownsGonePast++;
				townname = EnemyProjectilesWaveData.currenttown;
			}
		}
		else if (IsOnHold && WasOnHold)
		{
			WasOnHold = true;
		}
		else if (IsOnHold || EvLev != EvSubLvl || NewLevel)
		{
			int num2 = (int)(inGameBoatPositionController.CurrentBoatPosition - RunStartPoint);
			CurrentDistainceForRun_PreviousWvesAddToCurrent += num2 * EvLev;
			WasOnHold = true;
			if (Math.Abs(ScrtEv_Dist - RunStartPoint) > 10f)
			{
				EvCht = true;
			}
			UnmodifiedDistanceForRun = CurrentDistainceForRun_PreviousWvesAddToCurrent;
			if (NewLevel)
			{
				NewLevel = false;
				EvLev++;
			}
			if (EvLev != EvSubLvl)
			{
				ZodIn = true;
				EvLev = EvSubLvl;
			}
		}
		else
		{
			if (WasOnHold)
			{
				RunStartPoint = inGameBoatPositionController.CurrentBoatPosition;
				ScrtEv_Dist = RunStartPoint;
				WasOnHold = false;
			}
			int num3 = (int)(inGameBoatPositionController.CurrentBoatPosition - RunStartPoint);
			if ((float)(num3 * EvLev) + CurrentDistainceForRun_PreviousWvesAddToCurrent > UnmodifiedDistanceForRun)
			{
				UnmodifiedDistanceForRun = (float)(num3 * EvLev) + CurrentDistainceForRun_PreviousWvesAddToCurrent;
			}
			if ((float)(int)UnmodifiedDistanceForRun * 0.01f > (float)CurrentEventScore)
			{
				CurrentEventScore = (int)(UnmodifiedDistanceForRun * 0.01f);
			}
		}
	}

	public void CompleteEventRun(Player player)
	{
		if (ScorSub)
		{
			return;
		}
		ScorSub = true;
		if (LastTriedEID == -1 && CurrentEventStaticHolder.HasCurrentlyActiveEvent)
		{
			LastTriedEID = CurrentEventStaticHolder.QuickGet_CURRENTLYACTIVE_CheckFirst(QuickGet: true).Event_ID;
		}
		bool flag = false;
		EventScoreNotSavedDueToTimeOutException = false;
		if (RouteSelectionManager.currentlyselectedRoute == Route.WorldBoss && CurrentEventStaticHolder.HasCurrentlyActiveEvent)
		{
			int event_ID = CurrentEventStaticHolder.QuickGet_CURRENTLYACTIVE_CheckFirst(QuickGet: true).Event_ID;
			if (event_ID > 0 && EventID_LastSTarted == event_ID)
			{
				ScoreLastEventRun = (int)(UnmodifiedDistanceForRun * 0.01f);
				player.worldbossstatus.AddNewScore(LastTriedEID, (int)(UnmodifiedDistanceForRun * 0.01f), player, EvLev, Tkn);
				player.SaveThisPlayer();
				flag = true;
			}
		}
		if (!flag)
		{
			EventScoreNotSavedDueToTimeOutException = true;
		}
	}

	public void RunComplete(Player player)
	{
		if (player.stats.GetRawDistance_PreCalc_nondisplay() < (int)(UnmodifiedDistanceForRun + CurrentDistainceForRun_PreviousWvesAddToCurrent))
		{
			player.stats.SetBestDistance_flotPreClalc(SetRawAlso: true, (int)(UnmodifiedDistanceForRun + CurrentDistainceForRun_PreviousWvesAddToCurrent), DoCS: true, player);
			if (player.leaderboardevents == null)
			{
				player.leaderboardevents = new LeaderBoardEvents();
			}
			player.stats.BestScoreHasBeenSubmittedToLEaderboard = false;
			LeaderBoardSorter.ReSortLeaderboardForPlayersNewScore(Friendleaderboardentries, player);
			WaitingForFriendsLeaderBoards = true;
			LeaderBoardSorter.ReSortLeaderboardForPlayersNewScore(GloballeaderboardentriesAroundMe, player);
			player.livestats.LastestScoreHasBeenUploadedToSpringCenter = false;
		}
		else if (!LocalPlayerHasBestScore)
		{
		}
		if (!(MV > 0f))
		{
		}
	}

	public void JustBeatenThisriend_AddToLeaderboardLoasersList(int Index)
	{
		LeaderboardFriendsJustBeaten.Add(Friendleaderboardentries[Index]);
	}

	public void GetnextFriendForScoreDislay(ref string Name, ref int Value, int Index, out bool PlayerIsBest, out bool IsPlayer)
	{
		PlayerIsBest = false;
		IsPlayer = false;
		bool flag = false;
		if (Friendleaderboardentries != null)
		{
			if (Index < Friendleaderboardentries.Count && Index != -1)
			{
				Name = Friendleaderboardentries[Index].PlayerDisplayName;
				Value = Friendleaderboardentries[Index].Score;
				IsPlayer = Friendleaderboardentries[Index].IsPlayer;
			}
			else
			{
				flag = true;
			}
		}
		else
		{
			flag = true;
		}
		if (flag)
		{
			Name = Localization.GetText(1325);
			PlayerIsBest = true;
			IsPlayer = true;
		}
	}

	public void getNextBestFriendForScoreDislay(int CurrentPlayerScore, ref int index, int PlayersBestScore)
	{
		bool flag = false;
		if (Friendleaderboardentries == null)
		{
			return;
		}
		for (int i = 0; i < Friendleaderboardentries.Count; i++)
		{
			if (!flag && Friendleaderboardentries[i].Score >= CurrentPlayerScore && Friendleaderboardentries[i].Score > PlayersBestScore && !Friendleaderboardentries[i].IsPlayer)
			{
				flag = true;
				index = i;
			}
		}
	}
}
