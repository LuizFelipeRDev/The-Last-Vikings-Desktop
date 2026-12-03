using Android.Runtime;

namespace Spring.Comms.Request;

[Preserve(AllMembers = true)]
public class Sub_LoginResponse : DataPacket
{
	public SocialType SType = SocialType.None;

	public bool NEW { get; set; }

	public string PIXID { get; set; }

	public string ATOK { get; set; }
}
