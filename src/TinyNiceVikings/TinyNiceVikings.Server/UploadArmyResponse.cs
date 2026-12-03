using Android.Runtime;
using Spring.Comms;

namespace TinyNiceVikings.Server;

[Preserve(AllMembers = true)]
public class UploadArmyResponse : DataPacket
{
	public bool Succed;
}
