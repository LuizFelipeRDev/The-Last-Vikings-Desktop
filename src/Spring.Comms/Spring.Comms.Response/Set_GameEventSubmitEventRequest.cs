using Android.Runtime;

namespace Spring.Comms.Response;

[Preserve(AllMembers = true)]
public class Set_GameEventSubmitEventRequest : DataPacket
{
	public string EID { get; set; }

	public int SCORE { get; set; }

	public string ID { get; set; }

	public string UNAME { get; set; }

	public string CID { get; set; }
}
