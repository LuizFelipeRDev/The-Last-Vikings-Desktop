using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.BeachBattle.PVPBattleDisplay.AttackHUD;
using TinyNiceVikings.Gashapon.GashaponCalculator;

namespace TinyNiceVikings.BeachBattle.PVPBattleDisplay;

internal class PVPBattleDisplayManager
{
	public AttackHUDManager attackHUDmanager;

	private bool ExitingBackToTown;

	public PVPBattleDisplayManager(Player player)
	{
		attackHUDmanager = new AttackHUDManager(player);
	}

	public bool UpdatePVPBattleDisplayManager(float DeltaTime, out bool BeginFireingAtEachOtherNow, bool FightComplete, bool PlayerWonBattle, bool WasDraw, Player player, out bool StartDetonatingLootNow, GachaGen gachagen)
	{
		bool flag = false;
		attackHUDmanager.UpdateAttackHUDManager(DeltaTime, out BeginFireingAtEachOtherNow, FightComplete, PlayerWonBattle, WasDraw, player, out var FullyExitNow, out StartDetonatingLootNow, gachagen, IsForLandBattle: false);
		if (FullyExitNow && !ExitingBackToTown)
		{
			ExitingBackToTown = true;
			return true;
		}
		return FullyExitNow;
	}

	public void DrawPVPBattleDisplayManager(SpriteBatch pointspritebatch)
	{
		attackHUDmanager.DrawAttackHUDManager(pointspritebatch, Vector2.Zero);
	}
}
