using Android.Runtime;
using Spring.Comms;

namespace TinyNiceVikings.Server;

[Preserve(AllMembers = true)]
public class GetCurrentEventFromServer : DataPacket
{
	public string VERSION = "";
}
