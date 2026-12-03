using Android.Runtime;
using Spring.Comms;

namespace TinyNiceVikings.Server;

[Preserve(AllMembers = true)]
public class SmashRelics : DataPacket
{
	public string PID { get; set; }
}
