using Android.Runtime;

namespace Spring.Comms.Response;

[Preserve(AllMembers = true)]
public class IAP_AmazonCheck : DataPacket
{
	public string PKG = "";

	public string PID = "";

	public string UID = "";

	public string RID = "";
}
