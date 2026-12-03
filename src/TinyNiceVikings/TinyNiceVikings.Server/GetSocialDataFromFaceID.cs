using System.Collections.Generic;
using Android.Runtime;
using Spring.Comms;

namespace TinyNiceVikings.Server;

[Preserve(AllMembers = true)]
public class GetSocialDataFromFaceID : DataPacket
{
	public List<string> FACEID { get; set; }
}
