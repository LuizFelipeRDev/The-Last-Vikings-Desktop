using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.BeachBattle.PVPBattleDisplay.AttackHUD.ResultsBanner;

internal class ResultsBanner : GameObject
{
	private CrashLerper crashlerper;

	private bool LerpingOn;

	private float Timer;

	private bool LerpingOff;

	public ResultsBanner(bool Won, bool Draw)
	{
		DrawRect = ResultsBannerData.GetBannerRect(Won, Draw);
		scale = SceneData.PixelScale;
		SetDrawOriginToCentre();
		vLocation = new Vector2(512f, 200f);
		crashlerper = new CrashLerper();
		crashlerper.SetCrashLerper(SetStartingPosition: true, 50f, 1f, 0f);
		LerpingOn = true;
	}

	public void SetComplete()
	{
	}

	public void LerpOff()
	{
		if (!LerpingOff)
		{
			LerpingOff = true;
			crashlerper.SetCrashLerper();
		}
	}

	public bool UpdateResultsBanner(float DeltaTime)
	{
		bool result = false;
		bool flag = crashlerper.UpdateCrashLerper(DeltaTime);
		if (LerpingOn && flag)
		{
			LerpingOn = false;
			CameraShake.BeginCameraShake(Game1.Rnd);
			Timer = 0.5f;
		}
		if (!LerpingOn && Timer > 0f)
		{
			Timer -= DeltaTime;
			if (Timer <= 0f)
			{
				result = true;
			}
		}
		return result;
	}

	public void DrawResultsBanner(SpriteBatch pointspritebatch, Vector2 ExtraOffset)
	{
		Draw(pointspritebatch, AssetContainer.UISheet, new Vector2(0f, -512f * crashlerper.CurrentValue) + ExtraOffset);
	}
}
