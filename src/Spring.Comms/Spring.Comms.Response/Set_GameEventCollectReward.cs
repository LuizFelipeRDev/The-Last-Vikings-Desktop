using Android.Runtime;

namespace Spring.Comms.Response;

[Preserve(AllMembers = true)]
public class Set_GameEventCollectReward : DataPacket
{
	public string EID { get; set; }

	public string ID { get; set; }
}
