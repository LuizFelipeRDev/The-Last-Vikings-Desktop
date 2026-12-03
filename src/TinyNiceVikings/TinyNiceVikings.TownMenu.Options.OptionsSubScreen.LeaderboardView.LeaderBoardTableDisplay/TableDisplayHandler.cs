using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using SEngine.Objects;
using Spring.Comms;
using TinyNiceVikings.Network;
using TinyNiceVikings.Network.Leaderboard;
using TinyNiceVikings.Processors;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.LeaderboardView.LeaderBoardTableDisplay;

internal class TableDisplayHandler
{
	private List<TableEntry> tableentries;

	private TableEntry HeaderEntry;

	private bool NoInternetError;

	public bool WAITING_ForleaderboardsToDownload;

	public TableDisplayHandler(Player player, LEADERBOARDTYPE leaderboardtype)
	{
		SetUp(leaderboardtype, player);
	}

	private void SetUp(LEADERBOARDTYPE leaderboardtype, Player player)
	{
		HeaderEntry = new TableEntry(ThisIsTheHeading: true);
		tableentries = new List<TableEntry>();
		switch (leaderboardtype)
		{
		case LEADERBOARDTYPE.Friends:
		{
			if (player.livestats.Friendleaderboardentries == null)
			{
				player.livestats.Friendleaderboardentries = new List<LeaderBoardEntry>();
			}
			bool HasThisID2;
			string thisUID2 = player.socialData.GetThisUID(SocialType.Vikings_UID, out HasThisID2);
			int num = 0;
			for (int num2 = player.livestats.Friendleaderboardentries.Count - 1; num2 > -1; num2--)
			{
				TableEntry tableEntry2 = new TableEntry(player.livestats.Friendleaderboardentries[num2], num);
				if (HasThisID2 && thisUID2 == player.livestats.Friendleaderboardentries[num2].UserID)
				{
					tableEntry2.entries[2].entrycontent.Text = player.socialData.GetMainDisplayName();
					tableEntry2.SetToPlayer();
				}
				tableentries.Add(tableEntry2);
				num++;
			}
			break;
		}
		case LEADERBOARDTYPE.AllPlayers:
		{
			if (player.livestats.GloballeaderboardentriesAroundMe == null)
			{
				WAITING_ForleaderboardsToDownload = true;
				player.livestats.WaitingForGlobalLeaderBoards = true;
				break;
			}
			bool HasThisID3;
			string thisUID3 = player.socialData.GetThisUID(SocialType.Vikings_UID, out HasThisID3);
			for (int j = 0; j < player.livestats.GloballeaderboardentriesAroundMe.Count; j++)
			{
				TableEntry tableEntry3 = new TableEntry(player.livestats.GloballeaderboardentriesAroundMe[j], j);
				if (HasThisID3 && thisUID3 == player.livestats.GloballeaderboardentriesAroundMe[j].UserID)
				{
					tableEntry3.entries[2].entrycontent.Text = player.socialData.GetMainDisplayName();
					tableEntry3.SetToPlayer();
				}
				tableentries.Add(tableEntry3);
			}
			break;
		}
		case LEADERBOARDTYPE.WorldBest:
		{
			if (player.livestats.WorldBestLeaderboards == null)
			{
				WAITING_ForleaderboardsToDownload = true;
				player.livestats.WaitingForWorldBestLeaderBoards = true;
				break;
			}
			bool HasThisID;
			string thisUID = player.socialData.GetThisUID(SocialType.Vikings_UID, out HasThisID);
			for (int i = 0; i < player.livestats.WorldBestLeaderboards.Count; i++)
			{
				TableEntry tableEntry = new TableEntry(player.livestats.WorldBestLeaderboards[i], i);
				if (HasThisID && thisUID == player.livestats.WorldBestLeaderboards[i].UserID)
				{
					tableEntry.entries[2].entrycontent.Text = player.socialData.GetMainDisplayName();
					tableEntry.SetToPlayer();
				}
				tableentries.Add(tableEntry);
			}
			break;
		}
		}
	}

	public void Switch(LEADERBOARDTYPE nextleaderboardtoshow, Player player)
	{
		StartExit();
		switch (nextleaderboardtoshow)
		{
		case LEADERBOARDTYPE.AllPlayers:
		{
			bool flag2 = true;
			WAITING_ForleaderboardsToDownload = true;
			player.livestats.WaitingForGlobalLeaderBoards = true;
			break;
		}
		case LEADERBOARDTYPE.Friends:
			SetUp(nextleaderboardtoshow, player);
			break;
		case LEADERBOARDTYPE.WorldBest:
		{
			bool flag = true;
			WAITING_ForleaderboardsToDownload = true;
			player.livestats.WaitingForWorldBestLeaderBoards = true;
			break;
		}
		}
	}

	public void StartExit()
	{
		HeaderEntry.Exit();
		for (int i = 0; i < tableentries.Count; i++)
		{
			tableentries[i].Exit();
		}
	}

	public void UpdateTableDisplayHandler(float DeltaTime, LEADERBOARDTYPE leaderboardtype, Player player)
	{
		HeaderEntry.UpdateTableEntry(DeltaTime);
		for (int i = 0; i < tableentries.Count; i++)
		{
			tableentries[i].UpdateTableEntry(DeltaTime);
		}
		if (!WAITING_ForleaderboardsToDownload)
		{
			return;
		}
		if (LeaderBoardEvents.ResetAllTimes_InternetWasDisconnected)
		{
			player.livestats.NextAllowedLeaderBoardRequestForGlobal = DateTime.UtcNow;
			player.livestats.NextAllowedLeaderBoardRequestForGlobal = DateTime.UtcNow;
			player.livestats.NextAllowedWorldBest = DateTime.UtcNow;
			NoInternetError = true;
			LeaderBoardEvents.ResetAllTimes_InternetWasDisconnected = false;
		}
		switch (leaderboardtype)
		{
		case LEADERBOARDTYPE.AllPlayers:
			if (player.livestats.GloballeaderboardentriesAroundMe != null)
			{
				NoInternetError = false;
				WAITING_ForleaderboardsToDownload = false;
				SetUp(leaderboardtype, player);
			}
			break;
		case LEADERBOARDTYPE.Friends:
			if (player.livestats.Friendleaderboardentries.Count > 0 || player.livestats.HasRetrievedFriendsLeaderBoard)
			{
				player.livestats.HasRetrievedFriendsLeaderBoard = false;
				LeaderBoardSorter.SortLeaderboardEntriesToFindPlayer_ServerFresh(player, player.livestats.Friendleaderboardentries, LEADERBOARDTYPE.Friends);
				NoInternetError = false;
				WAITING_ForleaderboardsToDownload = false;
				SetUp(leaderboardtype, player);
			}
			break;
		case LEADERBOARDTYPE.WorldBest:
			if (player.livestats.WorldBestLeaderboards != null && player.livestats.WorldBestLeaderboards.Count > 0)
			{
				NoInternetError = false;
				WAITING_ForleaderboardsToDownload = false;
				SetUp(leaderboardtype, player);
			}
			break;
		}
	}

	public void DrawTableDisplayHandler(SpriteBatch pointspritebatch)
	{
		if (WAITING_ForleaderboardsToDownload)
		{
			string text = Localization.GetText(1707);
			if (NoInternetError)
			{
				text = Localization.GetText(1708);
			}
			TextFunctions.DrawJustifiedText(text, AssetContainer.TextScaleFour, new Vector2(512f, 300f), Color.White, 0.2f + 0.6f * FlashingAlpha.Medium.fAlpha, AssetContainer.PixelFont, pointspritebatch);
		}
		HeaderEntry.DrawTableEntry(pointspritebatch);
		for (int i = 0; i < tableentries.Count; i++)
		{
			tableentries[i].DrawTableEntry(pointspritebatch);
		}
	}
}
