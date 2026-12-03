using System;
using Spring.Comms;

namespace TinyNiceVikings.Network.Leaderboard;

internal class LeaderBoardEntry
{
	public int Score;

	public string PlayerDisplayName;

	public string UserID;

	public SocialType socialtype;

	public int GlobalPosition;

	public bool IsPlayer;

	public DateTime TimeThisEntryWasRecieved;

	public LeaderBoardEntry(int _Score, string _PlayerDisplayName, string _UID, SocialType _socialtype)
	{
		Score = _Score;
		PlayerDisplayName = _PlayerDisplayName;
		UserID = _UID;
	}
}
