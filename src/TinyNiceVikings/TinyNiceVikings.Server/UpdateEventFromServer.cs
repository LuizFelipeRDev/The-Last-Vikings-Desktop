using Android.Runtime;
using Spring.Comms;

namespace TinyNiceVikings.Server;

[Preserve(AllMembers = true)]
internal class UpdateEventFromServer : DataPacket
{
	public int SC;

	public string CS = "";

	public string NAME = "";

	public string EID;
}
