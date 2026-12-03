using Android.Runtime;
using Spring.Comms;

namespace TinyNiceVikings.Server;

[Preserve(AllMembers = true)]
public class AddUpdateToLeaderBoardResponse : DataPacket
{
	public string SUCCED { get; set; }
}
