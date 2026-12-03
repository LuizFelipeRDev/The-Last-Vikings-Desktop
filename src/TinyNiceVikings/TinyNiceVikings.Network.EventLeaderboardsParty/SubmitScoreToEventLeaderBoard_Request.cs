using Spring.Comms;
using TinyNiceVikings.Network.Leaderboard;

namespace TinyNiceVikings.Network.EventLeaderboardsParty;

internal class SubmitScoreToEventLeaderBoard_Request
{
	public string PartyUID;

	public bool IsAtomic;

	public int EventID;

	public SubmitToLeaderBoardRequest scoresubmit_request;

	public SubmitScoreToEventLeaderBoard_Request(string _UID, SocialType _socialtype, int Score, string _cs, bool Atomic, string _PartyUID, int _EventID)
	{
		EventID = _EventID;
		IsAtomic = Atomic;
		PartyUID = _PartyUID;
		scoresubmit_request = new SubmitToLeaderBoardRequest(_UID, _socialtype, Score, _cs, _EventID);
	}
}
