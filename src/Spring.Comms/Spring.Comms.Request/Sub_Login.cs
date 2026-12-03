using Android.Runtime;

namespace Spring.Comms.Request;

[Preserve(AllMembers = true)]
public class Sub_Login : DataPacket
{
	public SocialType SType = SocialType.None;

	public string ATokenID { get; set; }

	public string SubAccID { get; set; }

	public bool SubAcc { get; set; }

	public string PIXID { get; set; }

	public string REG { get; set; }
}
