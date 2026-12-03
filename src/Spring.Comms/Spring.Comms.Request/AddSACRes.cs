using Android.Runtime;

namespace Spring.Comms.Request;

[Preserve(AllMembers = true)]
public class AddSACRes : DataPacket
{
	public SACResponse SACRes;

	public string PID;

	public string Message;
}
