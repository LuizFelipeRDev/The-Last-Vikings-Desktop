using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.BeachBattle.BattleSimulator;
using TinyNiceVikings.BeachBattle.PVPBattleDisplay.AttackHUD.AttackPanel;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.BeachBattle.PVPBattleDisplay.AttackHUD;

internal class AttackPowerPanel : GameObject
{
	private AttackPanelBars attackpanelbars;

	private AttackPanelBars buffattackpanelbars;

	private Vector2 BarOffsetFromFrame;

	private bool UsingBuffs;

	public AttackPowerPanel(Army army, bool UsePVPArmy = false, Army armywithbuffs = null, int ArmyUnitCount = -1)
	{
		UsingBuffs = false;
		if (armywithbuffs != null)
		{
			UsingBuffs = true;
			buffattackpanelbars = new AttackPanelBars(armywithbuffs, IfForPVPBattleScreen: true, -1, UsePVPArmy);
			buffattackpanelbars.SetForBonusGreen();
			buffattackpanelbars.DrawText = false;
		}
		DrawRect = new Rectangle(0, 584, 84, 48);
		scale = SceneData.PixelScale;
		SetDrawOriginToCentre();
		if (!Game1.IsPlayingLandBattle)
		{
			ArmyUnitCount = army.PVP_NumberOfUnitsInArmyIncludingHeroes_AfterSeatCull;
		}
		attackpanelbars = new AttackPanelBars(army, IfForPVPBattleScreen: true, ArmyUnitCount, UsePVPArmy, _DrawText: true, UsingBuffs);
		BarOffsetFromFrame = new Vector2(12f, -9f);
	}

	public void ReduceTroops(int NumberToRecuce)
	{
		attackpanelbars.Troops -= NumberToRecuce;
		if (attackpanelbars.Troops < 0)
		{
			attackpanelbars.Troops = 0;
		}
	}

	public void OverrideArmyText(GenericAttackUnit attackunit, bool SetDamageToGreen, bool SetCriticalToGreem, bool SetEvadeToGreen, GenericAttackUnit PrimaryUnitWIthoutModifiers)
	{
		attackpanelbars.OverrideArmyText(attackunit, SetDamageToGreen, SetCriticalToGreem, SetEvadeToGreen, PrimaryUnitWIthoutModifiers);
	}

	public void UpdateAttackPowerPanel(float DeltaTime)
	{
		attackpanelbars.UpdateAttackPanelBars();
	}

	public void DrawAttackPowerPanel(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, AssetContainer.UISheet, Offset);
		if (UsingBuffs)
		{
			buffattackpanelbars.DrawAttackPanelManager(pointspritebatch, Offset + BarOffsetFromFrame + vLocation + BarOffsetFromFrame);
		}
		attackpanelbars.DrawAttackPanelManager(pointspritebatch, Offset + BarOffsetFromFrame + vLocation + BarOffsetFromFrame);
	}
}
