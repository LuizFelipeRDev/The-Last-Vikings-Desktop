using Android.Runtime;
using Spring.Comms;

namespace TinyNiceVikings.Server;

[Preserve(AllMembers = true)]
internal class UpdateEventFromServerResponse : DataPacket
{
	public bool SUCCED { get; set; }

	public int FULL_SCORE { get; set; }
}
