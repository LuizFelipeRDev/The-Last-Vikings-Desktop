using System.Collections.Generic;
using Android.Runtime;
using Spring.Comms.Core.GameEvents;

namespace Spring.Comms.Response;

[Preserve(AllMembers = true)]
public class Get_GameEventLeaderBoard : DataPacket
{
	public string ID;

	public int NOENT;

	public int START;

	public EVENTLEADERBOARDTYPE LTYPE;

	public List<string> IDSTOGET;

	public string EventID;

	public bool ISCLAN;
}
