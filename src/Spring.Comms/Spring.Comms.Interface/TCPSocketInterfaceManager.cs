using System.Collections.Generic;
using System.Net;

namespace Spring.Comms.Interface;

internal class TCPSocketInterfaceManager
{
	public List<SpringTCPSocketInterface> SocketLists = new List<SpringTCPSocketInterface>();

	public TCPSocketInterfaceManager()
	{
		ServicePointManager.Expect100Continue = false;
	}

	public void AddInterface(SpringTCPSocketInterface inCEvent)
	{
		SocketLists.Add(inCEvent);
	}
}
