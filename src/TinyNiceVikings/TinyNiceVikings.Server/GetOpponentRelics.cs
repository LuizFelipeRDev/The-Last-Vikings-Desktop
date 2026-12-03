using Android.Runtime;
using Spring.Comms;

namespace TinyNiceVikings.Server;

[Preserve(AllMembers = true)]
public class GetOpponentRelics : DataPacket
{
	public string PID { get; set; }
}
