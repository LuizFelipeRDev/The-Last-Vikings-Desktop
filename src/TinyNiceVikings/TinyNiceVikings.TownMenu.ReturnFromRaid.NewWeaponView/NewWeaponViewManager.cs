using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu.MapViewer;
using TinyNiceVikings.TownMenu.Recruitment.WeaponsAssignment.WeaponsRack.ReservedWepaonsGrid;

namespace TinyNiceVikings.TownMenu.ReturnFromRaid.NewWeaponView;

internal class NewWeaponViewManager
{
	private WeaponsInReserveManager weaponsreserve;

	private WavesFrame waveframe;

	private bool Exiting_Back;

	private float DragYMax;

	private Vector2 DragOffset;

	private Vector2 VerticalOffset;

	private LerpHandler_Float VerticalMasterLerper;

	private float Timer;

	private float StartY;

	private LerpHandler_Float lerperforcenteringOnNewWeapon;

	private bool LerpingToStartY;

	public NewWeaponViewManager(Player player)
	{
		waveframe = new WavesFrame(RETURNFROMRAID_STATE.Frame_NewWeapon, player);
		weaponsreserve = new WeaponsInReserveManager(player, 3f, _IsForPostRaid: true, out StartY);
		StartY = Math.Max(0f, StartY - 300f);
		if (StartY > 0f)
		{
			LerpingToStartY = true;
			lerperforcenteringOnNewWeapon = new LerpHandler_Float();
			lerperforcenteringOnNewWeapon.SetLerp(SetStartingSize: true, 0f, 0f - StartY, 3f);
		}
		VerticalMasterLerper = new LerpHandler_Float();
		VerticalMasterLerper.SetLerp(SetStartingSize: true, Sengine.ReferenceScreenRes.Y, 0f, 3f);
		Exiting_Back = false;
		DragYMax = 1000f;
		DragYMax -= Sengine.ReferenceScreenRes.Y;
		DragYMax = 0f - DragYMax;
		DragYMax *= Sengine.ScreenRatioUpwardsMultiplier.Y;
		Timer = 0f;
	}

	public bool UpdateNewWeaponViewManager(float DeltaTime, Player player)
	{
		bool result = false;
		if (LerpingToStartY)
		{
			lerperforcenteringOnNewWeapon.UpdateLerpHandler(DeltaTime);
			DragOffset.Y = lerperforcenteringOnNewWeapon.Value;
			if (lerperforcenteringOnNewWeapon.Value == lerperforcenteringOnNewWeapon.TargetValue)
			{
				LerpingToStartY = false;
			}
		}
		else if (DragYMax < 0f)
		{
			DragOffset.Y += SpringDrag.UpdateSpringyDrag(player.player.touchinput.DragActive, player.player.touchinput.DragVectorThisFrame.Y, 100f, -300f, 0f, DragOffset.Y);
		}
		VerticalMasterLerper.UpdateLerpHandler(DeltaTime);
		VerticalOffset = new Vector2(0f, VerticalMasterLerper.Value);
		bool IsTryingToDrag = false;
		int IndexOfDraggedIcon = -1;
		weaponsreserve.UpdateWeaponsInReserveManager(DeltaTime, IconIsBeingDragged: false, Vector2.Zero, player.player.touchinput, ref IsTryingToDrag, ref IndexOfDraggedIcon, FullScreenLerpIsActive: false, player, out var _, TouchIsInFrame: false);
		Timer += DeltaTime;
		if (Timer > 0.5f && (player.player.touchinput.MultiTouchTapArray[0].X >= 0f || player.inputmap.BackTapped) && !Exiting_Back)
		{
			Exiting_Back = true;
			VerticalMasterLerper.SetLerp(SetStartingSize: false, 0f, Sengine.ReferenceScreenRes.Y + 100f, 3f, ForceResetSpeed: true);
		}
		if (Exiting_Back && VerticalMasterLerper.Value > Sengine.ReferenceScreenRes.Y)
		{
			result = true;
		}
		return result;
	}

	public void DrawNewWeaponViewManager(SpriteBatch pointspritebatch)
	{
		waveframe.PreDrawWavesFrame(pointspritebatch, VerticalOffset);
		weaponsreserve.DrawWeaponsInReserveManager(pointspritebatch, VerticalOffset + DragOffset, BlockingDragBecauseIconIsBeingDragged: true);
		waveframe.DrawWavesFrame(pointspritebatch, VerticalOffset);
	}
}
