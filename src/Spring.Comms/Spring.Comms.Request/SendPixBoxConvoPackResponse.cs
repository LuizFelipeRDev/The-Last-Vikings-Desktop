using System.Collections.Generic;
using Android.Runtime;

namespace Spring.Comms.Request;

[Preserve(AllMembers = true)]
public class SendPixBoxConvoPackResponse : DataPacket
{
	public List<MSGIDPair> IDPS { get; set; }

	public List<MSGStatus> MST { get; set; }
}
