using System;
using Android.Runtime;

namespace Spring.Comms.Request;

[Preserve(AllMembers = true)]
public class GetDateFromServer_Response : DataPacket
{
	public DateTime DTIME { get; set; }
}
