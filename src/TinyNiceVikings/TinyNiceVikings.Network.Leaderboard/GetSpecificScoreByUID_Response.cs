using TinyNiceVikings.Network.Social;

namespace TinyNiceVikings.Network.Leaderboard;

internal class GetSpecificScoreByUID_Response
{
	public Social_ID_Pair socialUIDPair;

	public int Score;

	public string CS;

	public ServerRequestErrorType errortype;

	public GetSpecificScoreByUID_Response(Social_ID_Pair _socialUIDPair, string _CS, int _Score)
	{
		socialUIDPair = _socialUIDPair;
		CS = _CS;
		Score = _Score;
		errortype = ServerRequestErrorType.NoError_EverythingIsGreat;
	}

	public GetSpecificScoreByUID_Response(ServerRequestErrorType _errortype)
	{
		errortype = _errortype;
	}
}
