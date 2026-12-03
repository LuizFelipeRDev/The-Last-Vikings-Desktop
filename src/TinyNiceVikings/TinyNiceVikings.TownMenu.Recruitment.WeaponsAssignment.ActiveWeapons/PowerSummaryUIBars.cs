using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.BeachBattle.BattleSimulator;
using TinyNiceVikings.BeachBattle.PVPBattleDisplay.AttackHUD.AttackPanel;

namespace TinyNiceVikings.TownMenu.Recruitment.WeaponsAssignment.ActiveWeapons;

internal class PowerSummaryUIBars
{
	private AttackPanelBars attacpanelbars;

	public PowerSummaryUIBars(TinyNiceVikings.BeachBattle.BattleSimulator.Army army)
	{
		attacpanelbars = new AttackPanelBars(army);
	}

	public void NewWeaponAssignemntMade(Player player)
	{
		TinyNiceVikings.BeachBattle.BattleSimulator.Army army = new TinyNiceVikings.BeachBattle.BattleSimulator.Army();
		army.PrimaryUnit = player.playerarmy.GetWeaponStength(player);
		attacpanelbars = new AttackPanelBars(army);
	}

	public void UpdatePowerSummaryUIBars()
	{
		attacpanelbars.UpdateAttackPanelBars();
	}

	public void DrawPowerSummaryUIBars(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		attacpanelbars.DrawAttackPanelManager(pointspritebatch, Offset);
	}
}
