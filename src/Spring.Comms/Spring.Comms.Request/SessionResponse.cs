using Android.Runtime;

namespace Spring.Comms.Request;

[Preserve(AllMembers = true)]
public class SessionResponse : DataPacket
{
	public string SEX { get; set; }

	public string SMO { get; set; }
}
