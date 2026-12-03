using System.Collections.Generic;
using Android.Runtime;
using Spring.Comms;

namespace TinyNiceVikings.Server;

[Preserve(AllMembers = true)]
public class GhostAccount : DataPacket
{
	public string GPID;

	public string EPID;

	public List<SocialType> ST;

	public List<string> ID;

	public List<string> ATOK;
}
