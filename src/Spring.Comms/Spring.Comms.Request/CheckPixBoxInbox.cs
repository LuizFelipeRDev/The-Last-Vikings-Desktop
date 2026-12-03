using Android.Runtime;

namespace Spring.Comms.Request;

[Preserve(AllMembers = true)]
public class CheckPixBoxInbox : DataPacket
{
	public string PID { get; set; }
}
