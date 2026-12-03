using Android.Runtime;
using Spring.Comms;

namespace TinyNiceVikings.Server;

[Preserve(AllMembers = true)]
public class GhostAccountResponse : DataPacket
{
	public bool SUCCED { get; set; }
}
