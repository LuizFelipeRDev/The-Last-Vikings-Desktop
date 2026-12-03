using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.PVPRaid.PVP_ArmyAssignmentScreen;

namespace TinyNiceVikings.LandBattles.SiegeTower.UpgadeSiegeTower.ManagerSiegeTowerView.HeroAssign;

internal class LandBattleHeroAssignManager
{
	private PVP_ArmyAssignmentManager pvpvarmyassignment;

	public LandBattleHeroAssignManager(Player player, ref HSData hsdata, bool IsBoatArmy = true)
	{
		pvpvarmyassignment = new PVP_ArmyAssignmentManager(player, IsBoatArmy, ref hsdata, IsForLandBattleSiegeTower: true);
	}

	public bool UpdateLandBattleHeroAssignManager(Player player, float DeltaTime, HSData hsdata)
	{
		pvpvarmyassignment.UpdatePVP_ArmyAssignmentManager(player, DeltaTime, hsdata, out var PressedBack, out var _);
		return PressedBack;
	}

	public void DrawLandBattleHeroAssignManager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		pvpvarmyassignment.DrawPVP_ArmyAssignmentManager(pointspritebatch);
	}
}
