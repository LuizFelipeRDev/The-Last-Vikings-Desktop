using Android.Runtime;
using Spring.Comms.Utils;

namespace Spring.Comms.Request;

[Preserve(AllMembers = true)]
public class SessionFinalizeRequest : DataPacket
{
	public string SCOMMKEY { get; set; }

	public string CSPK { get; set; }

	public void Encrypt(string asymMod, string asymExpo)
	{
		CSPK = AssymHelper.EncryptHashKeyWithAssymWithString(asymMod, asymExpo, CSPK);
	}
}
