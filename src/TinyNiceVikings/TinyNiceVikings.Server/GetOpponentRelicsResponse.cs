using System.Collections.Generic;
using Android.Runtime;
using Spring.Comms;
using Spring.Comms.Request;

namespace TinyNiceVikings.Server;

[Preserve(AllMembers = true)]
public class GetOpponentRelicsResponse : DataPacket
{
	public List<PixPackage> PMSG { get; set; }

	public List<MSGStatus> MST { get; set; }
}
