using Android.Runtime;
using Spring.Comms;

namespace TinyNiceVikings.Server;

[Preserve(AllMembers = true)]
public class GetInbox : DataPacket
{
	public string PID { get; set; }
}
