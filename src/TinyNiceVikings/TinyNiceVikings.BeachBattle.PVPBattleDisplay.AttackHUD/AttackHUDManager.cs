using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.BeachBattle.BattleSimulator;
using TinyNiceVikings.BeachBattle.PVPBattleDisplay.AttackHUD.AttackPanel;
using TinyNiceVikings.BeachBattle.PVPBattleDisplay.AttackHUD.PlayerNameDisplay;
using TinyNiceVikings.BeachBattle.PVPBattleDisplay.AttackHUD.ResultsBanner;
using TinyNiceVikings.Gashapon.GashaponCalculator;
using TinyNiceVikings.LandBattles.LandBattleTutorials;
using TinyNiceVikings.PVPRaid.Oponent;

namespace TinyNiceVikings.BeachBattle.PVPBattleDisplay.AttackHUD;

internal class AttackHUDManager
{
	private AttackPowerPanel Playerattackpowerpanel;

	private AttackPowerPanel Enemyattackpowerpanel;

	private AttackPanelLerper Leftlerper;

	private AttackPanelLerper RightLerper;

	private VsLogo vsLogo;

	private DarkeBar darkbar;

	private float Timer;

	private int PhaseOfIntro;

	internal static float DelayBeforeNextPhase = 0.7f;

	private bool FightCompleteRegistered;

	public ResultsBannerManager resultsbannermanager;

	private bool StartedFight;

	private AllyDisplay allydisplay;

	private bool IsForLandBattle;

	private float YLocationForPanels;

	private float LandBattleTimer;

	private PlayerNameDisplayManager playernamedisplaymanager;

	private PlayerNameDisplayManager opponentNameDisplayManager;

	public AttackHUDManager(Player player, bool _IsLandBattle = false, Army CurrentLandBattlePlayerArmy = null, Army CurrentEnemyArmy = null, Army CurrentPlayerArmyForLandBattleWithBuffs = null)
	{
		LandBattleTimer = 0f;
		IsForLandBattle = _IsLandBattle;
		if (IsForLandBattle)
		{
			Playerattackpowerpanel = new AttackPowerPanel(CurrentLandBattlePlayerArmy, UsePVPArmy: true, CurrentPlayerArmyForLandBattleWithBuffs, CurrentLandBattlePlayerArmy.LANDBATTLE_TotalUnits_IncludingHeroes);
			Enemyattackpowerpanel = new AttackPowerPanel(CurrentEnemyArmy, UsePVPArmy: true, null, CurrentEnemyArmy.LANDBATTLE_TotalUnits_IncludingHeroes);
		}
		else
		{
			if (player.playerpvpinfo.HasAlly)
			{
				Army army = new Army();
				army.weaponsForArmy_WithLevels_AndEvolution = player.playerpvpinfo.AllyWeaponsAndLevels;
				army.VallidatePVP_Army(player.playerpvpinfo.AllyHeroesAndLevels, player.playerpvpinfo.AllyBoatSeats, player.playerpvpinfo.AllyStandardVikings, player.playerpvpinfo.GetAlly_BasicUnitStats_Float(), player.playerpvpinfo.GetAlly_BasicUnitStats_GenericAttackUnit());
				army.NumberOfStandardTroopsInArmy += player.playerarmy.PVParmy.NumberOfStandardTroopsInArmy;
				army.PVP_PrimaryUnit.Combine(player.playerarmy.PVParmy.PVP_PrimaryUnit);
				Playerattackpowerpanel = new AttackPowerPanel(army, UsePVPArmy: true);
				allydisplay = new AllyDisplay(player);
			}
			else
			{
				Playerattackpowerpanel = new AttackPowerPanel(player.playerarmy.PVParmy, UsePVPArmy: true);
			}
			Enemyattackpowerpanel = new AttackPowerPanel(OponentManager.currentoponent.OpponentBoatArmy, UsePVPArmy: true);
		}
		GenericSetUp();
		playernamedisplaymanager = new PlayerNameDisplayManager(IsForLandBattle);
		playernamedisplaymanager.SetUpForPlayer(player);
		opponentNameDisplayManager = new PlayerNameDisplayManager(IsForLandBattle);
		opponentNameDisplayManager.SetForOpponent();
		YLocationForPanels = 180f + 20f * Sengine.ScreenRatioUpwardsMultiplier.Y;
	}

	public void OverridePlayerArmyText(GenericAttackUnit attackunit, bool SetDamageToGreen, bool SetCriticalToGreem, bool SetEvadeToGreen, GenericAttackUnit PrimaryUnitWIthoutModifiers)
	{
		Playerattackpowerpanel.OverrideArmyText(attackunit, SetDamageToGreen, SetCriticalToGreem, SetEvadeToGreen, PrimaryUnitWIthoutModifiers);
	}

	public void ReduceTroopCount(int NumberToRecuce, bool ReducePlayerCount)
	{
		if (ReducePlayerCount)
		{
			Playerattackpowerpanel.ReduceTroops(NumberToRecuce);
		}
		else
		{
			Enemyattackpowerpanel.ReduceTroops(NumberToRecuce);
		}
	}

	private void GenericSetUp()
	{
		Leftlerper = new AttackPanelLerper();
		RightLerper = new AttackPanelLerper();
		Timer = 0.5f;
		vsLogo = new VsLogo();
		darkbar = new DarkeBar();
		PhaseOfIntro = 0;
		FightCompleteRegistered = false;
		StartedFight = false;
	}

	public void UpdateAttackHUDManager(float DeltaTime, out bool StartFightNow, bool FightComplete, bool PlayerWon, bool WasADraw, Player player, out bool FullyExitNow, out bool StartDetonatingLootNow, GachaGen gachagen, bool IsForLandBattle)
	{
		if (IsForLandBattle && PhaseOfIntro < 4 && !landBattkleTutorialManager.TutorialActive)
		{
			DeltaTime *= 2f;
		}
		StartDetonatingLootNow = false;
		FullyExitNow = false;
		darkbar.UpdateDarkeBar(DeltaTime, ref PhaseOfIntro);
		StartFightNow = false;
		if (PhaseOfIntro > 0)
		{
			Leftlerper.UpdateAttackPanelLerper(DeltaTime, ref PhaseOfIntro);
			playernamedisplaymanager.UpdatePlayerNameDisplayManager(DeltaTime);
			if (allydisplay != null)
			{
				allydisplay.UpdateAllyDisplay(DeltaTime);
			}
		}
		if (PhaseOfIntro > 1)
		{
			vsLogo.UpdateVsLogo(DeltaTime, ref PhaseOfIntro);
		}
		if (PhaseOfIntro > 2)
		{
			opponentNameDisplayManager.UpdatePlayerNameDisplayManager(DeltaTime);
			RightLerper.UpdateAttackPanelLerper(DeltaTime, ref PhaseOfIntro);
			bool flag = true;
			if (IsForLandBattle && LandBattleTimer < 0.5f)
			{
				flag = false;
				LandBattleTimer += DeltaTime;
			}
			if (PhaseOfIntro == 4 && !StartedFight && flag)
			{
				StartedFight = true;
				StartFightNow = true;
			}
		}
		if (FightComplete && !FightCompleteRegistered)
		{
			PhaseOfIntro = 5;
			vsLogo.LerpOff();
			RightLerper.LerpOff();
			Leftlerper.LerpOff();
			FightCompleteRegistered = true;
			resultsbannermanager = new ResultsBannerManager(PlayerWon, WasADraw, IsForLandBattle);
		}
		if (PhaseOfIntro <= 4)
		{
			return;
		}
		resultsbannermanager.UpdateResultsBannerManager(DeltaTime, player, out FullyExitNow, darkbar, out StartDetonatingLootNow, gachagen);
		if (FullyExitNow)
		{
			if (darkbar.fAlpha > 0f)
			{
				FullyExitNow = false;
			}
			else
			{
				bool flag2 = true;
			}
		}
	}

	public void DrawAttackHUDManager(SpriteBatch pointspritebatch, Vector2 ExtraOffset)
	{
		darkbar.DrawDarkeBar(pointspritebatch, ExtraOffset);
		if (Leftlerper.lerper.CurrentValue > 0f)
		{
			Vector2 offset = new Vector2(300f - (1f - Leftlerper.lerper.CurrentValue) * 512f, YLocationForPanels) + ExtraOffset;
			Playerattackpowerpanel.DrawAttackPowerPanel(pointspritebatch, offset);
			playernamedisplaymanager.DrawPlayerNameDisplayManager(pointspritebatch, offset);
		}
		if (RightLerper.lerper.CurrentValue > 0f)
		{
			Vector2 offset2 = new Vector2(724f + (1f - RightLerper.lerper.CurrentValue) * 512f, YLocationForPanels) + ExtraOffset;
			Enemyattackpowerpanel.DrawAttackPowerPanel(pointspritebatch, offset2);
			opponentNameDisplayManager.DrawPlayerNameDisplayManager(pointspritebatch, offset2);
		}
		vsLogo.DrawVsLogo(pointspritebatch, ExtraOffset);
		if (allydisplay != null)
		{
			allydisplay.DrawAllyDisplay(pointspritebatch, ExtraOffset);
		}
		if (PhaseOfIntro > 4)
		{
			resultsbannermanager.DrawResultsBannerManager(pointspritebatch, ExtraOffset);
		}
	}
}
