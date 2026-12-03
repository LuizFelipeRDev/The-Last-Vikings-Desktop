using System.Collections.Generic;
using Spring.Comms;
using TinyNiceVikings.Network.Leaderboard;
using TinyNiceVikings.Utility;

namespace TinyNiceVikings.Processors;

internal class LeaderBoardSorter
{
	internal static void SortLeaderboardEntriesToFindPlayer_ServerFresh(Player player, List<LeaderBoardEntry> _leaderboardentries, LEADERBOARDTYPE leaderboardtype)
	{
		switch (leaderboardtype)
		{
		case LEADERBOARDTYPE.Friends:
			SortFriendsListForPlayer(ref player.livestats.Friendleaderboardentries, player);
			SetPlayer(player.livestats.Friendleaderboardentries, player, AddTimeStamp: true);
			break;
		case LEADERBOARDTYPE.AllPlayers:
			player.livestats.GloballeaderboardentriesAroundMe = _leaderboardentries;
			SetPlayer(player.livestats.GloballeaderboardentriesAroundMe, player, AddTimeStamp: true);
			break;
		}
	}

	internal static void ReSortLeaderboardForPlayersNewScore(List<LeaderBoardEntry> _leaderboardentries, Player player)
	{
		if (_leaderboardentries == null)
		{
			return;
		}
		int bestDistance_DisplayInt = player.stats.GetBestDistance_DisplayInt();
		bool flag = false;
		int num = 0;
		for (int i = 0; i < _leaderboardentries.Count; i++)
		{
			if (_leaderboardentries[i].IsPlayer && bestDistance_DisplayInt != _leaderboardentries[i].Score)
			{
				flag = true;
				num = i;
			}
		}
		if (!flag)
		{
			return;
		}
		bool flag2 = false;
		while (!flag2)
		{
			if (num + 1 < _leaderboardentries.Count)
			{
				if (_leaderboardentries[num + 1].Score < bestDistance_DisplayInt)
				{
					UtilityFunction.SwapListElements(_leaderboardentries, num, num + 1);
					num++;
				}
				else
				{
					flag2 = true;
				}
			}
			else
			{
				flag2 = true;
			}
		}
	}

	private static void SortFriendsListForPlayer(ref List<LeaderBoardEntry> _leaderboardentries, Player player)
	{
		bool HasThisID;
		string thisUID = player.socialData.GetThisUID(SocialType.Vikings_UID, out HasThisID);
		for (int num = _leaderboardentries.Count - 1; num > -1; num--)
		{
			if (_leaderboardentries[num].UserID == thisUID)
			{
				_leaderboardentries.RemoveAt(num);
			}
		}
		bool flag = false;
		LeaderBoardEntry leaderBoardEntry = new LeaderBoardEntry(player.stats.GetBestDistance_DisplayInt(), player.socialData.GetMainDisplayName(), thisUID, SocialType.Vikings_UID);
		leaderBoardEntry.IsPlayer = true;
		_leaderboardentries.Add(leaderBoardEntry);
		_leaderboardentries.Sort(delegate(LeaderBoardEntry x, LeaderBoardEntry y)
		{
			if (x.Score < y.Score)
			{
				return -1;
			}
			return (x.Score > y.Score) ? 1 : 0;
		});
		int num2 = 1;
		for (int num3 = _leaderboardentries.Count - 1; num3 > -1; num3--)
		{
			_leaderboardentries[num3].GlobalPosition = num2;
			num2++;
		}
	}

	private static void SetPlayer(List<LeaderBoardEntry> _leaderboardentries, Player player, bool AddTimeStamp = false)
	{
		int num = 0;
		for (int i = 0; i < _leaderboardentries.Count; i++)
		{
			if (player.socialData.GetThisUID(_leaderboardentries[i].socialtype, out var _) == _leaderboardentries[i].UserID)
			{
				if (AddTimeStamp)
				{
					_leaderboardentries[i].TimeThisEntryWasRecieved = Game1.timemanager.GetDateTimeNow(out var _);
				}
				num++;
				_leaderboardentries[i].IsPlayer = true;
			}
		}
	}
}
