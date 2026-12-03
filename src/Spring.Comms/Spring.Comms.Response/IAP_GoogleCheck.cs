using Android.Runtime;

namespace Spring.Comms.Response;

[Preserve(AllMembers = true)]
public class IAP_GoogleCheck : DataPacket
{
	public string PName = "";

	public string PToken = "";

	public string PID = "";

	public string UID = "";
}
