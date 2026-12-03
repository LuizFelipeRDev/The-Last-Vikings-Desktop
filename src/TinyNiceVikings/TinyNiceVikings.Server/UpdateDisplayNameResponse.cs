using Android.Runtime;
using Spring.Comms;

namespace TinyNiceVikings.Server;

[Preserve(AllMembers = true)]
public class UpdateDisplayNameResponse : DataPacket
{
	public bool SUCCED { get; set; }
}
