using Android.Runtime;
using Spring.Comms;

namespace TinyNiceVikings.Server;

[Preserve(AllMembers = true)]
internal class AddUpdateToPVPBoard : DataPacket
{
	public string NAME;

	public int SCORE;

	public string CS = "";
}
