using System.Collections.Generic;
using TinyNiceVikings.Network.Social;

namespace TinyNiceVikings.Network.Leaderboard;

internal class GetLeaderBoardRequest
{
	public int NumberOfEntriesToGet;

	public LEADERBOARDTYPE leaderbaordtypeToGet;

	public Social_ID_Pair socialUIDPair;

	public int StartPointRelativeToMe;

	public List<string> FriendVikingIDs;

	public string EventID;

	public GetLeaderBoardRequest(int _NumberOfEntriesToGet, LEADERBOARDTYPE _leaderbaordtypeToGet, Social_ID_Pair _socialUIDPair, int _StartPointRelativeToMe, string EventLeaderBoardID = null)
	{
		NumberOfEntriesToGet = _NumberOfEntriesToGet;
		leaderbaordtypeToGet = _leaderbaordtypeToGet;
		socialUIDPair = _socialUIDPair;
		StartPointRelativeToMe = _StartPointRelativeToMe;
		EventID = EventLeaderBoardID;
	}

	public GetLeaderBoardRequest(Social_ID_Pair _socialUIDPair, List<string> FriendsVikingID)
	{
		leaderbaordtypeToGet = LEADERBOARDTYPE.Friends;
		FriendVikingIDs = FriendsVikingID;
	}
}
