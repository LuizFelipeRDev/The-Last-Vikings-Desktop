using System.Globalization;
using Spring.Comms;

namespace TinyNiceVikings.Network.Messages;

internal class GetGameStateFromServerRequest
{
	public int VersionNumber;

	public string MainUID;

	public SocialType socialtype;

	public RegionInfo regioninfo;

	public CurrentPlatform currentplatform;

	public GetGameStateFromServerRequest(SocialType _socialtype, string _MainUID)
	{
		socialtype = _socialtype;
		MainUID = _MainUID;
		VersionNumber = Game1.VersionNumber;
	}
}
