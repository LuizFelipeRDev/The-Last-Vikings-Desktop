using Android.Runtime;

namespace Spring.Comms.Request;

[Preserve(AllMembers = true)]
public class GetSpecialIDResponse : DataPacket
{
	public string PIXID { get; set; }

	public string SUBID { get; set; }
}
