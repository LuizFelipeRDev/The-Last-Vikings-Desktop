using Android.Runtime;

namespace Spring.Comms.Response;

[Preserve(AllMembers = true)]
public class Set_GameEventParticipationRequest_Return : DataPacket
{
	public int SUCCSTATE { get; set; }
}
