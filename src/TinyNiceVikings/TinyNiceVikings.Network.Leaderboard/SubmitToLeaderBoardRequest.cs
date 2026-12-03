using Spring.Comms;

namespace TinyNiceVikings.Network.Leaderboard;

internal class SubmitToLeaderBoardRequest
{
	public int LeaderBoardScore;

	public string CS;

	public SocialType socialtype;

	public string UID;

	public int LeaderboardID;

	public SubmitToLeaderBoardRequest(string _UID, SocialType _socialtype, int Score, string _cs, int _LeaderboardID)
	{
		LeaderboardID = _LeaderboardID;
		UID = _UID;
		socialtype = _socialtype;
		LeaderBoardScore = Score;
		CS = _cs;
	}
}
