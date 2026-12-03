using Android.Runtime;
using Spring.Comms.Core.GameEvents;

namespace Spring.Comms.Response;

[Preserve(AllMembers = true)]
public class Get_GameEventGetAllEventsIDsFromVersion : DataPacket
{
	public EventPlatforms P { get; set; }

	public int PVER { get; set; }
}
