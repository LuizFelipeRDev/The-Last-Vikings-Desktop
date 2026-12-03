using TinyNiceVikings.PVPRaid.Oponent;

namespace TinyNiceVikings.Network.PVP.PlayerStatus;

internal class ArmyData
{
	private CurrentOponent playersarmy;

	public void SetUpArmyData(CurrentOponent _playersarmy)
	{
		playersarmy = _playersarmy;
	}
}
