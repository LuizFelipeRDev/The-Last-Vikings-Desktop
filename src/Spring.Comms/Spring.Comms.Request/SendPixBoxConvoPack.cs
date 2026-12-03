using System.Collections.Generic;
using Android.Runtime;

namespace Spring.Comms.Request;

[Preserve(AllMembers = true)]
public class SendPixBoxConvoPack : DataPacket
{
	public string PID;

	public string CID;

	public List<string> MFOID;

	public List<PixPackage> PMSGS;

	public List<string> RECID { get; set; }

	public List<PixPackage> MST { get; set; }
}
