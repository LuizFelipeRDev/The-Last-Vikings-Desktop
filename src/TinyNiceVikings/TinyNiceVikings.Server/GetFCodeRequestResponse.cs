using Android.Runtime;
using Spring.Comms;

namespace TinyNiceVikings.Server;

[Preserve(AllMembers = true)]
public class GetFCodeRequestResponse : DataPacket
{
	public string FCOD { get; set; }
}
