using Android.Runtime;

namespace Spring.Comms.Request;

[Preserve(AllMembers = true)]
public class AddSAC : DataPacket
{
	public string PID { get; set; }

	public string SID { get; set; }

	public string SName { get; set; }

	public string SType { get; set; }
}
