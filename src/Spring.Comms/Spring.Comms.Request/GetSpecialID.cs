using Android.Runtime;

namespace Spring.Comms.Request;

[Preserve(AllMembers = true)]
public class GetSpecialID : DataPacket
{
	public bool MSG { get; set; }

	public bool MSGID { get; set; }

	public string PID { get; set; }
}
