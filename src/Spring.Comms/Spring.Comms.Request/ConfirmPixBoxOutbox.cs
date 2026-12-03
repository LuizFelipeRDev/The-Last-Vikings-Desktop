using System.Collections.Generic;
using Android.Runtime;

namespace Spring.Comms.Request;

[Preserve(AllMembers = true)]
public class ConfirmPixBoxOutbox : DataPacket
{
	public string PID { get; set; }

	public List<PixPackage> MSGRec { get; set; }
}
