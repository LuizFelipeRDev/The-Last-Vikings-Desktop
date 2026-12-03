using TinyNiceVikings.Network.Social;

namespace TinyNiceVikings.Network.PVP.PlayerStatus;

internal class GetOponentStatus_Request
{
	public Social_ID_Pair socialIDPairOfPersonWhoseDataIWant;

	public GetOponentStatus_Request(Social_ID_Pair _socialIDPair)
	{
		socialIDPairOfPersonWhoseDataIWant = _socialIDPair;
	}
}
