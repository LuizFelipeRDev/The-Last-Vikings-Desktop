using Android.Runtime;
using Spring.Comms;

namespace TinyNiceVikings.Server;

[Preserve(AllMembers = true)]
public class UpdateDisplayNameRequest : DataPacket
{
	public string NAME;
}
