using Android.Runtime;
using Spring.Comms;

namespace TinyNiceVikings.Server;

[Preserve(AllMembers = true)]
public class GetCloudSaveFromServerResponse : DataPacket
{
	public string CLOUDDATA { get; set; }
}
