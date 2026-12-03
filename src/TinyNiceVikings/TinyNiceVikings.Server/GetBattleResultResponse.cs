using System.Collections.Generic;
using Android.Runtime;
using Spring.Comms;
using TinyNiceVikings.Network.PVP_Manager.PVP_Events.PVPDataHandling;

namespace TinyNiceVikings.Server;

[Preserve(AllMembers = true)]
public class GetBattleResultResponse : DataPacket
{
	public Dictionary<PVP_INVENTORYORDER, int> INVOR;
}
