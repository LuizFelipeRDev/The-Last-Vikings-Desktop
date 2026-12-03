using Android.Runtime;

namespace Spring.Comms.Response;

[Preserve(AllMembers = true)]
public class Get_GameEventGetEventMetaFromEventID_Response : DataPacket
{
	public string[] SEME { get; set; }
}
