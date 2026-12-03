using Android.Runtime;
using Spring.Comms;

namespace TinyNiceVikings.Server;

[Preserve(AllMembers = true)]
public class GetOpponent : DataPacket
{
	public string OPID { get; set; }
}
