using System.Collections.Generic;
using Android.Runtime;

namespace Spring.Comms.Response;

[Preserve(AllMembers = true)]
public class Get_GameEventLeaderBoard_Response : DataPacket
{
	public List<LBE_Packet> LBES { get; set; }
}
