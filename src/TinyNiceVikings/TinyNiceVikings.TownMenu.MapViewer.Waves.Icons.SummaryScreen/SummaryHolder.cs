using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.Economy;
using TinyNiceVikings.Game.World.Data;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.PremiumCurrency;
using TinyNiceVikings.PremiumCurrency.Layout;
using TinyNiceVikings.TownMenu.MapViewer.Waves.Icons.SummaryScreen.Generic;
using TinyNiceVikings.TownMenu.MapViewer.Waves.Icons.SummaryScreen.Guardian;
using TinyNiceVikings.TownMenu.MapViewer.Waves.Icons.SummaryScreen.LandS;
using TinyNiceVikings.TownMenu.MapViewer.Waves.Icons.SummaryScreen.NotFoundS;
using TinyNiceVikings.TownMenu.MapViewer.Waves.Icons.SummaryScreen.SeaS;
using TinyNiceVikings.TownMenu.RoutePicker;

namespace TinyNiceVikings.TownMenu.MapViewer.Waves.Icons.SummaryScreen;

internal class SummaryHolder
{
	private SummaryFrameHolder frameholder;

	private SummaryButtons summarybuttons;

	private LandSideManager landsidemanager;

	private SeaSideManager seasidemanager;

	private RELICSTATUS relicstatus;

	private TOWNSTATUS townstatus;

	private RelicStatus relicstatus_REF;

	private bool IsSeaCheckPoint;

	private bool ChainIsBroken;

	private StaminaBar staminabar;

	private NotFoundManager notfoundmanager;

	private bool IsBlockingLandBattleDraw;

	private GuardianView guardianview;

	private bool UsingGuardianView;

	public bool IsDoingLandBattleReveal;

	private LerpHandler_Float reveallerper;

	private float RevealTimer;

	private LerpHandler_Float Landreveallerper;

	private Vector2 RevealOffset;

	private Vector2 RevealOffsetForLand;

	private static bool HasDoneReveal = false;

	private bool IsWaitingForHackSIlverSpend;

	internal static bool PremiumCurrencyJustExited = true;

	private StaminaCosts st;

	private bool ResetNowFromStaminaCountChange;

	public SummaryHolder(Player player, ref HSData hsdata)
	{
		ResetNowFromStaminaCountChange = false;
		RevealOffset = Vector2.Zero;
		RevealOffsetForLand = Vector2.Zero;
		IsDoingLandBattleReveal = false;
		ChainIsBroken = false;
		int indexForTown = RouteSelectionManager.GetIndexForTown();
		for (int i = 0; i < player.trophy_andworldprogress.trophiesandprogress_FullWave.Count && i <= RouteSelectionManager.CurrentWave; i++)
		{
			for (int j = 0; j < player.trophy_andworldprogress.trophiesandprogress_FullWave[i].relicstatuses.Length; j++)
			{
				if (player.trophy_andworldprogress.trophiesandprogress_FullWave[i].relicstatuses[j].Thisrelicstatus != RELICSTATUS.HELDBYPLAYER && (j <= indexForTown || RouteSelectionManager.CurrentWave < i))
				{
					ChainIsBroken = true;
					break;
				}
			}
			if (ChainIsBroken)
			{
				break;
			}
		}
		IsSeaCheckPoint = CheckPoints.IsThisAcheckPoint(RouteSelectionManager.GetIndexForTown(), RouteSelectionManager.SelectedWaveFromMapScreen);
		staminabar = new StaminaBar(player);
		frameholder = new SummaryFrameHolder();
		summarybuttons = new SummaryButtons();
		st = new StaminaCosts();
		if (!RouteSelectionManager.SelectedIconIsGuardian)
		{
			relicstatus_REF = player.trophy_andworldprogress.trophiesandprogress_FullWave[RouteSelectionManager.SelectedWaveFromMapScreen].relicstatuses[RouteSelectionManager.GetIndexForTown()];
			relicstatus = player.trophy_andworldprogress.trophiesandprogress_FullWave[RouteSelectionManager.SelectedWaveFromMapScreen].relicstatuses[RouteSelectionManager.GetIndexForTown()].Thisrelicstatus;
			townstatus = player.trophy_andworldprogress.trophiesandprogress_FullWave[RouteSelectionManager.SelectedWaveFromMapScreen].relicstatuses[RouteSelectionManager.GetIndexForTown()].ThisTownStatus;
			if (player.stats.TotalRaidsAttempted == 0)
			{
				IsBlockingLandBattleDraw = true;
			}
			else
			{
				IsBlockingLandBattleDraw = false;
			}
		}
		UsingGuardianView = false;
		bool flag = false;
		if (relicstatus_REF != null)
		{
			flag = relicstatus_REF.Thisrelicstatus == RELICSTATUS.NOTHELD;
		}
		if (RouteSelectionManager.SelectedIconIsGuardian)
		{
			guardianview = new GuardianView(player, RouteSelectionManager.GetIndexForTown(), RouteSelectionManager.SelectedWaveFromMapScreen);
			UsingGuardianView = true;
			frameholder.genericframe.SetHeading(Localization.GetText(2064));
			flag = true;
		}
		else
		{
			if (player.stats.TotalRaidsAttempted == 1 && !HasDoneReveal)
			{
				HasDoneReveal = true;
				IsDoingLandBattleReveal = true;
				reveallerper = new LerpHandler_Float();
				reveallerper.SetLerp(SetStartingSize: true, -256f, 0f, 1f);
				Landreveallerper = new LerpHandler_Float();
				Landreveallerper.SetLerp(SetStartingSize: true, 1024f, 0f, 1f);
				RevealOffsetForLand.X = Landreveallerper.Value;
			}
			seasidemanager = new SeaSideManager(frameholder.genericframe.WidthWithoutPiintyBits, player, relicstatus, relicstatus_REF, IsSeaCheckPoint, ChainIsBroken, RouteSelectionManager.GetIndexForTown(), RouteSelectionManager.SelectedWaveFromMapScreen, st.GetCostForPlay(IsLandBattle: false, RouteSelectionManager.GetIndexForTown(), RouteSelectionManager.CurrentWave), IsBlockingLandBattleDraw, ref hsdata);
			landsidemanager = new LandSideManager(frameholder.genericframe.WidthWithoutPiintyBits, player, townstatus, relicstatus_REF, IsSeaCheckPoint, ChainIsBroken, RouteSelectionManager.GetIndexForTown(), RouteSelectionManager.SelectedWaveFromMapScreen, st.GetCostForPlay(IsLandBattle: true, RouteSelectionManager.GetIndexForTown(), RouteSelectionManager.CurrentWave), ref hsdata);
		}
		if (flag)
		{
			int num = TargetRewards.DoesThisLevelHaveASpecialTargetReward(RouteSelectionManager.SelectedWaveFromMapScreen, RouteSelectionManager.GetIndexForTown());
			if (num >= 0)
			{
				notfoundmanager = new NotFoundManager(num, (TownName)RouteSelectionManager.GetIndexForTown(), player, RouteSelectionManager.SelectedWaveFromMapScreen);
			}
		}
	}

	public void Exit()
	{
		frameholder.Exit();
	}

	public bool UpdateSummaryHolder(float DeltaTime, Player player, out bool PressedPlay, out bool PressedPlayLandBattle, out bool IsForAds, ref HSData hsdata)
	{
		IsForAds = false;
		bool IsForHackSilverStamins = false;
		if ((IsWaitingForHackSIlverSpend || ResetNowFromStaminaCountChange) && (HackSilverForStaminaLayout.StartedExit || ResetNowFromStaminaCountChange))
		{
			staminabar = new StaminaBar(player);
			HackSilverForStaminaLayout.StartedExit = false;
			IsWaitingForHackSIlverSpend = false;
			if (relicstatus_REF == null)
			{
				relicstatus_REF = player.trophy_andworldprogress.trophiesandprogress_FullWave[RouteSelectionManager.SelectedWaveFromMapScreen].relicstatuses[RouteSelectionManager.GetIndexForTown()];
			}
			seasidemanager = new SeaSideManager(frameholder.genericframe.WidthWithoutPiintyBits, player, relicstatus, relicstatus_REF, IsSeaCheckPoint, ChainIsBroken, RouteSelectionManager.GetIndexForTown(), RouteSelectionManager.SelectedWaveFromMapScreen, st.GetCostForPlay(IsLandBattle: false, RouteSelectionManager.GetIndexForTown(), RouteSelectionManager.CurrentWave), IsBlockingLandBattleDraw, ref hsdata);
			landsidemanager = new LandSideManager(frameholder.genericframe.WidthWithoutPiintyBits, player, townstatus, relicstatus_REF, IsSeaCheckPoint, ChainIsBroken, RouteSelectionManager.GetIndexForTown(), RouteSelectionManager.SelectedWaveFromMapScreen, st.GetCostForPlay(IsLandBattle: true, RouteSelectionManager.GetIndexForTown(), RouteSelectionManager.CurrentWave), ref hsdata);
			summarybuttons = new SummaryButtons();
		}
		if (IsDoingLandBattleReveal)
		{
			if (RevealTimer > 0.4f)
			{
				reveallerper.UpdateLerpHandler(DeltaTime);
			}
			RevealOffset.X = 0f - reveallerper.Value;
			RevealTimer += DeltaTime;
			if (RevealTimer > 1f)
			{
				Landreveallerper.UpdateLerpHandler(DeltaTime);
				RevealOffsetForLand.X = Landreveallerper.Value;
			}
			if (Landreveallerper.Value == 0f)
			{
				IsDoingLandBattleReveal = false;
			}
		}
		bool result = frameholder.UpdateSummaryFrameHolder(DeltaTime);
		if (notfoundmanager != null)
		{
			PressedPlay = false;
			PressedPlayLandBattle = false;
			notfoundmanager.UpdateNotFoundManager(DeltaTime, player);
		}
		else
		{
			if (UsingGuardianView)
			{
				PressedPlay = false;
				PressedPlayLandBattle = false;
				PressedPlay = guardianview.UpdateGuardianView(DeltaTime, frameholder.genericframe.Position, player);
			}
			else
			{
				summarybuttons.UpdateSummaryButtons(DeltaTime, player);
				seasidemanager.UpdateSeaSideManager(DeltaTime, frameholder.genericframe.Position, player, out PressedPlay, ref IsForAds);
				if (!IsBlockingLandBattleDraw)
				{
					if (landsidemanager.UpdateLandSideManager(DeltaTime, frameholder.genericframe.Position, player, out PressedPlayLandBattle, ref IsForAds, ref IsForHackSilverStamins))
					{
						StaminaCosts staminaCosts = new StaminaCosts();
						landsidemanager = new LandSideManager(frameholder.genericframe.WidthWithoutPiintyBits, player, townstatus, relicstatus_REF, IsSeaCheckPoint, ChainIsBroken, RouteSelectionManager.GetIndexForTown(), RouteSelectionManager.SelectedWaveFromMapScreen, staminaCosts.GetCostForPlay(IsLandBattle: true, RouteSelectionManager.GetIndexForTown(), RouteSelectionManager.CurrentWave), ref hsdata);
					}
				}
				else
				{
					PressedPlayLandBattle = false;
				}
			}
			if (IsDoingLandBattleReveal)
			{
				PressedPlay = false;
				PressedPlayLandBattle = false;
			}
			ResetNowFromStaminaCountChange = staminabar.UpdateStaminaBar(DeltaTime, player);
			// Desktop: both sea and land battles offer the hacksilver stamina refill.
			// There are no rewarded ads to send the player to.
			if (IsForAds || IsForHackSilverStamins)
			{
				PressedPlay = false;
				PressedPlayLandBattle = false;
				IsForAds = false;
				if (!IsWaitingForHackSIlverSpend)
				{
					IsWaitingForHackSIlverSpend = true;
					PremiumCurrencyManager.ActivatePremiumCurrencyManager(IAPType.ReclaimStaminaForHackSilver);
				}
			}
		}
		return result;
	}

	public void DrawSummaryHolder(SpriteBatch pointspritebatch)
	{
		frameholder.DrawSummaryFrameHolder(pointspritebatch);
		if (UsingGuardianView)
		{
			guardianview.DrawGuardianView(pointspritebatch, frameholder.genericframe.Position);
			return;
		}
		if (notfoundmanager != null)
		{
			notfoundmanager.DrawNotFoundManager(pointspritebatch, frameholder.genericframe.Position);
			return;
		}
		if (!IsBlockingLandBattleDraw)
		{
			landsidemanager.DrawLandSideManager(pointspritebatch, frameholder.genericframe.Position + RevealOffsetForLand);
		}
		summarybuttons.DrawSummaryButtons(pointspritebatch);
		seasidemanager.DRawSeaSideManager(pointspritebatch, frameholder.genericframe.Position + RevealOffset);
		staminabar.DrawStaminaBar(pointspritebatch, frameholder.genericframe.Position);
	}
}
