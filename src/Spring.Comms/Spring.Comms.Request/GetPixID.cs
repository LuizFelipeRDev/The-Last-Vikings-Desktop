using Android.Runtime;

namespace Spring.Comms.Request;

[Preserve(AllMembers = true)]
public class GetPixID : DataPacket
{
	public string ATokenID { get; set; }

	public string PID { get; set; }
}
