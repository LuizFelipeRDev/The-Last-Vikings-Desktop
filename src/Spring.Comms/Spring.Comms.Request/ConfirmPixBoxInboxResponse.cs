using Android.Runtime;

namespace Spring.Comms.Request;

[Preserve(AllMembers = true)]
public class ConfirmPixBoxInboxResponse : DataPacket
{
	public bool SUCCED { get; set; }
}
