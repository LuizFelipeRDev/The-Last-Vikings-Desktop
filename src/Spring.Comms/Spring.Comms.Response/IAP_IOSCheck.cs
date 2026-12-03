using Android.Runtime;

namespace Spring.Comms.Response;

[Preserve(AllMembers = true)]
public class IAP_IOSCheck : DataPacket
{
	public string RCP = "";

	public string UID = "";
}
