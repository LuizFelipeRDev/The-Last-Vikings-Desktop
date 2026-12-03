using Spring.Comms;

namespace TinyNiceVikings.Network.PVP.PlayerStatus;

internal class SubmitMyGameStatus_Request
{
	private OpponentDataPack oponentdatapack;

	private string MyUID;

	private SocialType socialtype;

	public SubmitMyGameStatus_Request(OpponentDataPack _oponentdatapack, string LocalPlayerUID, SocialType _socialtype)
	{
		socialtype = _socialtype;
		oponentdatapack = _oponentdatapack;
		MyUID = LocalPlayerUID;
	}
}
