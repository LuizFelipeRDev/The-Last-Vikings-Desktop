using Android.Runtime;
using Spring.Comms;

namespace TinyNiceVikings.Server;

[Preserve(AllMembers = true)]
internal class AddUpdateToPVPBoardResponse : DataPacket
{
	public bool SUCCED { get; set; }
}
