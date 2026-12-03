using TinyNiceVikings.Network.PVP_Manager.PVP_Events.PVPDataHandling;

namespace TinyNiceVikings.Network.PVP_Manager;

internal class UpdateBattleResultsRequest
{
	public string UIDToUpdate;

	public PVP_INVENTORYORDER[] pvpinventorycategory;

	public int[] ModByThis;

	public UpdateBattleResultsRequest(PVP_INVENTORYORDER[] _inventoryCategory, string _UIDToUpdate, int[] _ModByThis)
	{
		pvpinventorycategory = _inventoryCategory;
		UIDToUpdate = _UIDToUpdate;
		ModByThis = _ModByThis;
	}
}
