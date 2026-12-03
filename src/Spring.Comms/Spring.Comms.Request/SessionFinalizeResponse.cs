using Android.Runtime;

namespace Spring.Comms.Request;

[Preserve(AllMembers = true)]
public class SessionFinalizeResponse : DataPacket
{
	public bool SUCCED { get; set; }
}
