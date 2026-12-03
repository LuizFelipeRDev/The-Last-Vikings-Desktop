using System.Collections.Generic;
using Android.Runtime;
using Spring.Comms;

namespace TinyNiceVikings.Server;

[Preserve(AllMembers = true)]
internal class GetEventBoard_Response : DataPacket
{
	public List<LBE_Packet> LBES { get; set; }
}
