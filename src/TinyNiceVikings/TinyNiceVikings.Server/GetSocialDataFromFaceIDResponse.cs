using System.Collections.Generic;
using Android.Runtime;
using Spring.Comms;

namespace TinyNiceVikings.Server;

[Preserve(AllMembers = true)]
public class GetSocialDataFromFaceIDResponse : DataPacket
{
	public List<Dictionary<SocialType, string>> RETURNMAP { get; set; }
}
