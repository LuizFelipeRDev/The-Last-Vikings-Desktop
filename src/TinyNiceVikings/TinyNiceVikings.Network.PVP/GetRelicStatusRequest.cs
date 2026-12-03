using Spring.Comms;

namespace TinyNiceVikings.Network.PVP;

internal class GetRelicStatusRequest
{
	public string UserID;

	public SocialType socialtype;

	public GetRelicStatusRequest(string UIDOfPlayerToGetRelicStatusFrom, SocialType _socialtype)
	{
		socialtype = _socialtype;
		UserID = UIDOfPlayerToGetRelicStatusFrom;
	}
}
