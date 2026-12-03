using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Objects;
using TinyNiceVikings.Boats;
using TinyNiceVikings.Game.AttackButton;
using TinyNiceVikings.Game.RowBar.Balancing;
using TinyNiceVikings.Game.RowBar.Chain;
using TinyNiceVikings.Game.RowBar.DrawableBar;
using TinyNiceVikings.Game.Tutorial;
using TinyNiceVikings.LandBattles.LandBattleTutorials;

namespace TinyNiceVikings.Game.RowBar;

internal class RowBarManager
{
	public RowButton rowbutton;

	private BoatType CurrentBoatType;

	public BarGameplayProgressRecord progressrecord;

	public BarBackground barbackground;

	private SweepPointerManager sweepbarmanager;

	public RowBarOffsetController rowbaroffsetcontreoller;

	public ChainManager chainmanager;

	private BarParticleManager particlemanager;

	public bool newbuttontouch;

	public Player m_player;

	internal static List<RowBarTargetZoneInfo> rowbartargets;

	private bool IsForLandBattle;

	private DualSinOscillator missshaker;

	private float SinMult;

	public RowBarManager(Player player, bool _IsForLandBattle = false)
	{
		missshaker = new DualSinOscillator(18f, 14f, 0.5f);
		SinMult = 0f;
		IsForLandBattle = _IsForLandBattle;
		RowBarTargetZoneInfo.SetUpRowBarTargets(ref rowbartargets, player, IsForLandBattle);
		particlemanager = new BarParticleManager();
		rowbutton = new RowButton(_IsForLandBattle);
		PlayerBoatData mostRecentlySelectedBoatData = player.GetMostRecentlySelectedBoatData();
		CurrentBoatType = mostRecentlySelectedBoatData.ThisBoatType;
		progressrecord = new BarGameplayProgressRecord(mostRecentlySelectedBoatData.ThisBoatType);
		barbackground = new BarBackground(CurrentBoatType, progressrecord, IsForLandBattle);
		sweepbarmanager = new SweepPointerManager(barbackground.MainOffset.X + RowBarData.FullBarLength, barbackground.MainOffset.Y, mostRecentlySelectedBoatData.ThisBoatType, IsForLandBattle, player);
		rowbaroffsetcontreoller = new RowBarOffsetController(IsForLandBattle);
		chainmanager = new ChainManager();
		newbuttontouch = false;
		m_player = player;
	}

	public void LandBattleRunComplete_LerpOff()
	{
		rowbaroffsetcontreoller.LerpOffRowBar();
	}

	public void SetGameOver()
	{
		rowbaroffsetcontreoller.LerpOffRowBar();
	}

	public TargetZone UpdateRowBarManager(Player player, float DeltaTime)
	{
		TargetZone targetZone = TargetZone.None;
		rowbaroffsetcontreoller.UpdateRowBarOffsetController(DeltaTime);
		bool Untouch = false;
		newbuttontouch = rowbutton.UpdateRowButton(player.player.touchinput, out Untouch, DeltaTime, rowbaroffsetcontreoller.OffsetForBar, barbackground.CanFillBar, IsForLandBattle);
		if (Untouch && GameTutorialChecker.GameTutorialState == GameTutorialState.TeachRowing)
		{
			HoldTheButtonTutorial.CheckCanReleaseButton(ref Untouch, barbackground, sweepbarmanager.CurrentXOffset, player);
		}
		barbackground.UpdatBarBackground(DeltaTime, newbuttontouch, Untouch, CurrentBoatType, progressrecord, rowbutton.ButtonIsHeld, out var SetUpNewBar, player.player.touchinput, out var BarWasTapped_ForGolgSwingMode, rowbaroffsetcontreoller.OffsetForBar, m_player, IsForLandBattle);
		if (!landBattkleTutorialManager.BlockRowBarFromScrolling)
		{
			sweepbarmanager.UpdateSweepPointerManager(DeltaTime, newbuttontouch, ref Untouch, SetUpNewBar, progressrecord, rowbaroffsetcontreoller.OffsetForBar, BarWasTapped_ForGolgSwingMode, IsForLandBattle);
		}
		particlemanager.UpdateBarParticleManager(sweepbarmanager.CurrentXOffset, rowbutton.ButtonIsHeld, DeltaTime);
		if (Untouch)
		{
			targetZone = barbackground.CompleteRow(sweepbarmanager.CurrentXOffset, out var TargetZonePowerLevel, player);
			if (targetZone == TargetZone.Miss)
			{
				barbackground.DoMiss();
				SinMult = 1f;
			}
			particlemanager.DoEvent(targetZone, sweepbarmanager.CurrentXOffset - 52f, TargetZonePowerLevel);
			barbackground.PlayerCompletedStroke(targetZone);
		}
		chainmanager.UpdateChainManager(DeltaTime, targetZone);
		if (SinMult > 0f)
		{
			SinMult -= 3f * DeltaTime;
			missshaker.UpdateDualSinOscillator(DeltaTime);
		}
		return targetZone;
	}

	public void DrawRowBarManager(SpriteBatch pointspritebatch, AttackButtonManager attackbuttonmanager)
	{
		Vector2 vector = Vector2.Zero;
		if (SinMult > 0f)
		{
			vector = missshaker.CurrentOffset * 10f * SinMult;
		}
		barbackground.DrawBarBackground(pointspritebatch, rowbaroffsetcontreoller.OffsetForBar + vector, attackbuttonmanager, IsForLandBattle);
		if (!landBattkleTutorialManager.BlockRowBarFromScrolling)
		{
			sweepbarmanager.DawSweepPointerManager(pointspritebatch, rowbaroffsetcontreoller.OffsetForBar + vector);
		}
		if (!IsForLandBattle)
		{
			rowbutton.DrawRowButton(pointspritebatch, rowbaroffsetcontreoller.OffsetForBar + vector);
			chainmanager.DrawChainManager(pointspritebatch);
		}
		particlemanager.DrawBarParticleManager(pointspritebatch);
	}
}
