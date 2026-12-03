using Android.Runtime;

namespace Spring.Comms.Response;

[Preserve(AllMembers = true)]
public class Set_GameEventSubmitEventRequest_Response : DataPacket
{
	public bool Updated { get; set; }
}
