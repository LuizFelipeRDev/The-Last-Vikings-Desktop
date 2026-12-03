using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Input;
using SEngine.Objects;
using TinyNiceVikings.Audio;
using TinyNiceVikings.Boats;
using TinyNiceVikings.Game.AttackButton;
using TinyNiceVikings.Game.RowBar.Balancing;
using TinyNiceVikings.LandBattles.BattleBar.BattleBarIcons;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.Game.RowBar.DrawableBar;

internal class BarBackground
{
	public bool CanFillBar;

	private List<BarTargetZone> TargetZonesToDraw;

	private DrawableBarBackground draawablebarbackground;

	public Vector2 MainOffset;

	private bool WaitingForNewBar;

	private float BarWaitTimer;

	private BarState barstate;

	private float GeneralTimer;

	private LerpHandler_Float LerperForAllZones;

	public Vector2 PositionOfArrowCollectable;

	internal static float BarHeight;

	public BarBackground(BoatType boattype, BarGameplayProgressRecord progressrecord, bool IsForLandBattle)
	{
		int num = 0;
		draawablebarbackground = new DrawableBarBackground();
		LerperForAllZones = new LerpHandler_Float();
		barstate = BarState.WaitingForNewBar;
		TargetZonesToDraw = new List<BarTargetZone>();
		for (int i = 0; i < RowBarManager.rowbartargets.Count; i++)
		{
			BarTargetZone item = new BarTargetZone(RowBarManager.rowbartargets[i].targetzone, RowBarManager.rowbartargets[i].PowerLevel, IsForLandBattle);
			TargetZonesToDraw.Add(item);
		}
		TargetZonesToDraw[0].SetTargetZone(num, RowBarData.FullBarLength);
		draawablebarbackground.SetZone(num);
		MainOffset = new Vector2(512f - RowBarData.FullBarLength * 0.5f, 637f);
		if (IsForLandBattle)
		{
			if (ButtonContainer.UseVerticalAllignment)
			{
				MainOffset.Y = 100f;
			}
			else
			{
				MainOffset.Y = 200f;
			}
			RowButton.BTNPos.Y = MainOffset.Y - 2f;
		}
		BarHeight = MainOffset.Y;
		WaitingForNewBar = false;
		BarWaitTimer = 0f;
		CanFillBar = false;
	}

	public void PlayerCompletedStroke(TargetZone targetzonebarlandedon)
	{
		foreach (BarTargetZone item in TargetZonesToDraw)
		{
			item.PlayerCompletedStroke(targetzonebarlandedon);
		}
	}

	public void SetNewBar(BoatType boattype, BarGameplayProgressRecord progressrecord, Player player, bool IsLandBattle)
	{
		for (int i = 0; i < TargetZonesToDraw.Count; i++)
		{
			if (i != 0)
			{
				TargetZonesToDraw[i].bActive = false;
			}
		}
		List<BarZoneDataEntry> nextBarData = BarGetter.GetNextBarData(boattype, progressrecord, player);
		foreach (BarZoneDataEntry item in nextBarData)
		{
			int index = (int)item.targetzonetype;
			if (IsLandBattle)
			{
				index = RowBarTargetZoneInfo.GetLandBattleZoneToIndex(item.targetzonetype);
			}
			TargetZonesToDraw[index].SetTargetZone(item.StartPoint, item.EndPoint);
			PositionOfArrowCollectable = new Vector2(-1000f, -1000f);
		}
	}

	public void DoMiss()
	{
		SoundEffectsManager.PlaySpecificSound(SoundEffectType.MissBoatBar);
		draawablebarbackground.DoMiss();
	}

	public TargetZone CompleteRow(float XLocationAtEnd, out int TargetZonePowerLevel, Player player)
	{
		TargetZonePowerLevel = 0;
		XLocationAtEnd = RowBarData.FullBarLength + XLocationAtEnd;
		TargetZone targetZone = TargetZone.Miss;
		for (int i = 0; i < TargetZonesToDraw.Count; i++)
		{
			if (TargetZonesToDraw[i].tgtzonetype != TargetZone.Miss && TargetZonesToDraw[i].bActive && targetZone == TargetZone.Miss && XLocationAtEnd >= TargetZonesToDraw[i].vLocation.X && XLocationAtEnd <= TargetZonesToDraw[i].VScale.X + TargetZonesToDraw[i].vLocation.X)
			{
				targetZone = TargetZonesToDraw[i].tgtzonetype;
				TargetZonePowerLevel = TargetZonesToDraw[i].PowerLevel;
				if (targetZone == TargetZone.Arrows)
				{
					player.livestats.PlayerHasReloadedThisManyTimes++;
				}
			}
		}
		return targetZone;
	}

	public void UpdatBarBackground(float DeltaTime, bool NewButtonTouch, bool ButtonUntouched, BoatType boattype, BarGameplayProgressRecord progressrecord, bool BarButtonHeld, out bool SetUpNewBar, TouchInput touchinput, out bool BarWasTapped_ForGolgSwingMode, Vector2 Offset, Player player, bool IsForLandBattle)
	{
		BarWasTapped_ForGolgSwingMode = false;
		LerperForAllZones.UpdateLerpHandler(DeltaTime);
		SetUpNewBar = false;
		draawablebarbackground.UpdateDrawableBarBackground(DeltaTime);
		if (barstate == BarState.Active && ButtonUntouched)
		{
			barstate = BarState.WaitingForBarToLerpDownToZero;
			GeneralTimer = 0.3f;
			CanFillBar = false;
		}
		if (barstate == BarState.WaitingForBarToLerpDownToZero)
		{
			if (GeneralTimer > 0f)
			{
				GeneralTimer -= DeltaTime;
				if (GeneralTimer <= 0f)
				{
					LerperForAllZones.SetLerp(SetStartingSize: true, 1f, 0f, 3f, ForceResetSpeed: true);
				}
			}
			if (LerperForAllZones.Value == 0f)
			{
				barstate = BarState.WaitingForNewBar;
			}
		}
		if (barstate == BarState.WaitingForNewBar)
		{
			SetUpNewBar = true;
			CanFillBar = true;
			SetNewBar(boattype, progressrecord, player, IsForLandBattle);
			barstate = BarState.newBarSpawning;
			LerperForAllZones.SetLerp(SetStartingSize: true, 0f, 1f, 3f, ForceResetSpeed: true);
			barstate = BarState.WaitingForInput;
			if (IsForLandBattle)
			{
				barstate = BarState.Active;
			}
		}
		if (barstate == BarState.WaitingForInput && BarButtonHeld)
		{
			barstate = BarState.Active;
		}
	}

	public void DrawBarBackground(SpriteBatch pointspritebatch, Vector2 Offset, AttackButtonManager attackbuttonmanager, bool IsForLandBattle)
	{
		draawablebarbackground.DrawDrawableBarBackground(pointspritebatch, Offset + MainOffset, IsForLandBattle);
		for (int i = 0; i < TargetZonesToDraw.Count; i++)
		{
			float alphaMultiplier = 1f;
			if (PositionOfArrowCollectable.X < 0f && TargetZonesToDraw[i].tgtzonetype == TargetZone.Arrows)
			{
				PositionOfArrowCollectable = Offset + MainOffset;
				PositionOfArrowCollectable += TargetZonesToDraw[i].vLocation;
				PositionOfArrowCollectable.X += TargetZonesToDraw[i].rowbaricon.XPosition;
				PositionOfArrowCollectable.Y += 28f * SceneData.PixelScale;
			}
			if (attackbuttonmanager != null && TargetZonesToDraw[i].tgtzonetype == TargetZone.Arrows && attackbuttonmanager.attackbutton.numberlerp.CurrentTargetValue_DoNotDraw == 0)
			{
				alphaMultiplier = FlashingAlpha.Fast.fAlpha;
				TargetZonesToDraw[i].DrawBarTargetZone(pointspritebatch, Offset + MainOffset, LerperForAllZones.Value, alphaMultiplier);
			}
			TargetZonesToDraw[i].DrawBarTargetZone(pointspritebatch, Offset + MainOffset, LerperForAllZones.Value, alphaMultiplier);
		}
	}
}
