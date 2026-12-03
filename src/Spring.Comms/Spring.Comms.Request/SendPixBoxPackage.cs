using System.Collections.Generic;
using Android.Runtime;

namespace Spring.Comms.Request;

[Preserve(AllMembers = true)]
public class SendPixBoxPackage : DataPacket
{
	public PixPackage PPCKG;

	public List<string> RECID { get; set; }
}
