using Android.Runtime;
using Spring.Comms;

namespace TinyNiceVikings.Server;

[Preserve(AllMembers = true)]
public class GetCloudSaveFromServer : DataPacket
{
	public string ID = "";
}
