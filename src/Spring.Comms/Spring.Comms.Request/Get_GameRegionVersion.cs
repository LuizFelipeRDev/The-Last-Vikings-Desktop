using Android.Runtime;

namespace Spring.Comms.Request;

[Preserve(AllMembers = true)]
public class Get_GameRegionVersion : DataPacket
{
	public string GC { get; set; }

	public string RC { get; set; }

	public string DC { get; set; }
}
