using TinyNiceVikings.Network.Social;

namespace TinyNiceVikings.Network.Leaderboard;

internal class GetSpecificScoreByUID_Request
{
	public Social_ID_Pair socialUIDPair;

	public GetSpecificScoreByUID_Request(Social_ID_Pair _socialUIDPair)
	{
		socialUIDPair = _socialUIDPair;
	}
}
