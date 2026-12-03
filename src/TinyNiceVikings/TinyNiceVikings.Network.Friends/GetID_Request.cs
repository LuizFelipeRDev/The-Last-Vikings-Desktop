using System.Collections.Generic;
using Spring.Comms;

namespace TinyNiceVikings.Network.Friends;

internal class GetID_Request
{
	public List<string> FacebookIDentifiers;

	public List<SocialType> SocialIdentifiers;

	public GetID_Request()
	{
		FacebookIDentifiers = new List<string>();
		SocialIdentifiers = new List<SocialType>();
	}
}
