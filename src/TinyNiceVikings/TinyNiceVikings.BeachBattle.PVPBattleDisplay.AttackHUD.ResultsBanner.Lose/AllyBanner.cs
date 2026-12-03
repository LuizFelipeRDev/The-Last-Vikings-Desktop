using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.BeachBattle.PVPBattleDisplay.AttackHUD.ResultsBanner.Lose;

internal class AllyBanner : GameObject
{
	private CrashLerper crashlerper;

	private bool LerpingOn;

	public AllyBanner()
	{
		DrawRect = ResultsBannerData.GetAllyRect();
		SetDrawOriginToCentre();
		vLocation = new Vector2(512f, 250f);
		crashlerper = new CrashLerper();
		crashlerper.SetCrashLerper(SetStartingPosition: true, 50f, 1f, 0f);
		scale = SceneData.PixelScale;
		LerpingOn = true;
	}

	public void UpdateAllyBanner(float DeltaTime, bool BeginExit)
	{
		crashlerper.UpdateCrashLerper(DeltaTime);
		ColourCycle(0.1f, 1f, 1f, 1f, 0.5f, 1f, 0.5f);
		UpdateColours(DeltaTime);
		if (BeginExit)
		{
			crashlerper.SetCrashLerper(SetStartingPosition: false, 50f, 0f, -1f);
		}
		if (LerpingOn && crashlerper.CurrentValue == crashlerper.TargetValue)
		{
			LerpingOn = false;
			CameraShake.BeginCameraShake(Game1.Rnd);
		}
	}

	public void DrawAllyBanner(SpriteBatch pointspritebatch, Vector2 ExtraOffset)
	{
		Draw(pointspritebatch, AssetContainer.UISheet, new Vector2(crashlerper.CurrentValue * 1024f, 0f) + ExtraOffset);
	}
}
