using System.Collections.Generic;

namespace TinyNiceVikings.Network.Friends;

internal class GetIDResponse
{
	public List<VikingUser> vikingusers;

	public ServerRequestErrorType errortype;
}
