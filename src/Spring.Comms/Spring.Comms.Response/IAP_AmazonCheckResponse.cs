using Android.Runtime;

namespace Spring.Comms.Response;

[Preserve(AllMembers = true)]
public class IAP_AmazonCheckResponse : DataPacket
{
	public bool S { get; set; }
}
