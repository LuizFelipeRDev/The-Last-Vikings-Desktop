using Android.Runtime;

namespace Spring.Comms.Response;

[Preserve(AllMembers = true)]
public class GameEvents_GetGameEventIDsFromCurrentVersion_Response : DataPacket
{
	public string[] IDS { get; set; }

	public int LATESTVER { get; set; }
}
