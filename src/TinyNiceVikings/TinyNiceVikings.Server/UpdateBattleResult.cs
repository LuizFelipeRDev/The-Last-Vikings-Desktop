using Android.Runtime;
using Spring.Comms;
using TinyNiceVikings.Network.PVP_Manager.PVP_Events.PVPDataHandling;

namespace TinyNiceVikings.Server;

[Preserve(AllMembers = true)]
public class UpdateBattleResult : DataPacket
{
	public string VID { get; set; }

	public int[] MOD { get; set; }

	public PVP_INVENTORYORDER[] IVO { get; set; }
}
