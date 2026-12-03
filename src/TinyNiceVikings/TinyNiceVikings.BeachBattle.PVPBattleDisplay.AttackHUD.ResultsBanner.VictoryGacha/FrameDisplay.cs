using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Input;
using TinyNiceVikings.Gashapon;
using TinyNiceVikings.Gashapon.GashaponCalculator;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.BeachBattle.PVPBattleDisplay.AttackHUD.ResultsBanner.VictoryGacha;

internal class FrameDisplay : GameObject
{
	private GashaponMiniFrame gashaframe;

	private LerpHandler_Float lerper;

	private Vector2 Origin;

	private Vector2 CurrentLerpOffset;

	private float Timer;

	private bool HasStoppedSpinner;

	private bool LerpingOff;

	public FrameDisplay(GachaGen gachagen, bool IsForLandBattle)
	{
		DrawRect = new Rectangle(0, 0, 184, 91);
		SetDrawOriginToCentre();
		scale = SceneData.PixelScale;
		LerpingOff = false;
		if (!IsForLandBattle)
		{
			gashaframe = new GashaponMiniFrame(GashaponCategories.PVPBattle, gachagen);
		}
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, 512f, 0f, 3f);
		Origin = new Vector2(512f, 400f);
		CurrentLerpOffset = new Vector2(0f, lerper.Value);
		HasStoppedSpinner = false;
	}

	public bool UpdateFrameDisplay(float DeltaTime, TouchInput touchinput, bool IsForLandBattle)
	{
		bool result = false;
		CurrentLerpOffset = new Vector2(0f, lerper.Value);
		lerper.UpdateLerpHandler(DeltaTime);
		bool overrideAndStopNow = false;
		Timer += DeltaTime;
		if (!HasStoppedSpinner && !IsForLandBattle)
		{
			if ((touchinput.ReleaseTapArray[0].X >= 0f || Timer > 3f) && !HasStoppedSpinner)
			{
				overrideAndStopNow = true;
				HasStoppedSpinner = true;
				Timer = 0f;
			}
		}
		else
		{
			Timer += DeltaTime;
			if (Timer > 1f && !LerpingOff)
			{
				LerpingOff = true;
				result = true;
				lerper.SetLerp(SetStartingSize: false, 512f, 512f, 3f, ForceResetSpeed: true);
			}
		}
		if (!IsForLandBattle)
		{
			gashaframe.UpdateMiniFrame(DeltaTime, Origin + CurrentLerpOffset, overrideAndStopNow);
		}
		return result;
	}

	public void DrawFrameDisplay(SpriteBatch pointspritebatch, Vector2 ExtraOffset)
	{
		Origin = new Vector2(512f, 520f);
		Draw(pointspritebatch, AssetContainer.UISheet, Origin + CurrentLerpOffset + ExtraOffset);
		vLocation = Vector2.Zero;
		gashaframe.DrawMiniFrame(pointspritebatch, Origin + CurrentLerpOffset + ExtraOffset);
		gashaframe.postdraw(pointspritebatch, Origin + CurrentLerpOffset + ExtraOffset);
	}
}
