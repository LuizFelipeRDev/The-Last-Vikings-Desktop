using TinyNiceVikings.Network.Social;

namespace TinyNiceVikings.Network.PVP.PlayerStatus;

internal class GetOponentStatus_Response
{
	public OpponentDataPack opponentdata;

	public ServerRequestErrorType error;

	public Social_ID_Pair socialpair;
}
