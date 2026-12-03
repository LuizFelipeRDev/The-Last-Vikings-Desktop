namespace TinyNiceVikings.Network.Leaderboard;

internal class SubmitToLeaderBoardResponse
{
	public ServerRequestErrorType errortype;

	public int Score;

	public SubmitToLeaderBoardResponse(ServerRequestErrorType _errorType, int _Score_ReturnValueISentToServer)
	{
		Score = _Score_ReturnValueISentToServer;
		errortype = _errorType;
	}
}
