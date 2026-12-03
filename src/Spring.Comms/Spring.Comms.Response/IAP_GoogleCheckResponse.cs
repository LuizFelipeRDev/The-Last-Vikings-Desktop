using Android.Runtime;

namespace Spring.Comms.Response;

[Preserve(AllMembers = true)]
public class IAP_GoogleCheckResponse : DataPacket
{
	public bool SUCCED { get; set; }
}
