using Android.Runtime;
using Spring.Comms;

namespace TinyNiceVikings.Server;

[Preserve(AllMembers = true)]
public class AddUpdateToLeaderBoard : DataPacket
{
	public string ID = "";

	public string NAME = "";

	public string CS = "";

	public int SCORE;
}
