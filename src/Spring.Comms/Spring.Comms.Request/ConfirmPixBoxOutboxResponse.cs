using System.Collections.Generic;
using Android.Runtime;

namespace Spring.Comms.Request;

[Preserve(AllMembers = true)]
public class ConfirmPixBoxOutboxResponse : DataPacket
{
	public List<PixPackage> PMSG { get; set; }
}
