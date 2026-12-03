using Android.Runtime;

namespace Spring.Comms.Request;

[Preserve(AllMembers = true)]
public class Get_GameRegionVersionResponse : DataPacket
{
	public string V { get; set; }
}
