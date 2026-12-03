using Android.Runtime;
using Spring.Comms;

namespace TinyNiceVikings.Server;

[Preserve(AllMembers = true)]
public class CloudSaveOnServer : DataPacket
{
	public string ID = "";

	public string CLOUDDATA;
}
