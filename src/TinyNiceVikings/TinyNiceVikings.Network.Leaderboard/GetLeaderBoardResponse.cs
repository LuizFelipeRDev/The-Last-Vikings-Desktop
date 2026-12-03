using System.Collections.Generic;

namespace TinyNiceVikings.Network.Leaderboard;

internal class GetLeaderBoardResponse
{
	public ServerRequestErrorType errortype;

	public List<LeaderBoardEntry> leaderboardentries;

	public LEADERBOARDTYPE leaderboardtype;

	public GetLeaderBoardResponse(List<LeaderBoardEntry> _leaderboardentries)
	{
		errortype = ServerRequestErrorType.NoError_EverythingIsGreat;
		leaderboardentries = _leaderboardentries;
	}

	public GetLeaderBoardResponse(ServerRequestErrorType _errortype, LEADERBOARDTYPE _leaderboardtype)
	{
		errortype = _errortype;
		leaderboardtype = _leaderboardtype;
	}
}
