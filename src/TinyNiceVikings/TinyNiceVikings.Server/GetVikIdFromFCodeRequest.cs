using Android.Runtime;
using Spring.Comms;

namespace TinyNiceVikings.Server;

[Preserve(AllMembers = true)]
public class GetVikIdFromFCodeRequest : DataPacket
{
	public string FCOD = "";
}
