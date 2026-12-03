using Android.Runtime;
using Spring.Comms;

namespace TinyNiceVikings.Server;

[Preserve(AllMembers = true)]
public class GetVikIdFromFCodeResponse : DataPacket
{
	public string VIKID { get; set; }

	public string PIXONA { get; set; }

	public string DNAME { get; set; }
}
