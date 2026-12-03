using Android.Runtime;
using Spring.Comms;

namespace TinyNiceVikings.Server;

[Preserve(AllMembers = true)]
public class GetOpponentResponse : DataPacket
{
	public int[] INV;

	public string NAME;

	public string ID;

	public string AD { get; set; }
}
