using System.Collections.Generic;
using Android.Runtime;

namespace Spring.Comms.Request;

[Preserve(AllMembers = true)]
public class CheckPixBoxOutboxResponse : DataPacket
{
	public List<PixPackage> PMSG { get; set; }
}
