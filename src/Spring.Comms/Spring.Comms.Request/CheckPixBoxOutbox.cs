using Android.Runtime;

namespace Spring.Comms.Request;

[Preserve(AllMembers = true)]
public class CheckPixBoxOutbox : DataPacket
{
	public string PID { get; set; }
}
