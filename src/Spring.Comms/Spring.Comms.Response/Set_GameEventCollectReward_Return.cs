using Android.Runtime;

namespace Spring.Comms.Response;

[Preserve(AllMembers = true)]
public class Set_GameEventCollectReward_Return : DataPacket
{
	public int TCOLLECTED { get; set; }
}
