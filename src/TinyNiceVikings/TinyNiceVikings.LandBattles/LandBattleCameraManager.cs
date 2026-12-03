using Microsoft.Xna.Framework;
using SEngine;
using SEngine.Camera;
using TinyNiceVikings.LandBattles.LandBattleEnvironmentData;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.TownMenu.World;

namespace TinyNiceVikings.LandBattles;

internal class LandBattleCameraManager
{
	private LerpHandler_Float LerperForZoom;

	private float XPosition;

	private float WorldScaleZ;

	private LerpHandler_Float lerper;

	private Vector2 StandardZoomOrigin;

	private Vector2 ZoomOriginDiffForSHowingButtons;

	private float DefaultCameraY;

	private float CameraYDiffForShowingButtons;

	private bool ForceUpdateToCamera;

	public LandBattleCameraManager()
	{
		ForceUpdateToCamera = false;
		XPosition = 0f;
		CameraManager.HardSetCameraPosition(new Vector3(XPosition, ScreenOriginData.DefaultY, 1f));
		float num = 64f;
		float num2 = (0f - Sengine.ReferenceScreenRes.Y) * 0.5f + num * SceneData.PixelScale;
		DefaultCameraY = ScreenOriginData.DefaultY;
		CameraYDiffForShowingButtons = num2 - DefaultCameraY;
		StandardZoomOrigin = new Vector2(512f, Sengine.ReferenceScreenRes.Y - SceneData.FloorHeight * SceneData.PixelScale);
		Vector2 zero = Vector2.Zero;
		zero.Y = 768f - num * 3f;
		zero.X = 512f;
		ZoomOriginDiffForSHowingButtons = zero - StandardZoomOrigin;
		MenuCameraManager.SetZoomOriginForMenu();
		LerperForZoom = new LerpHandler_Float();
		WorldScaleZ = 1f;
		lerper = new LerpHandler_Float();
	}

	public void PlayerStartedRun(Player player)
	{
		if (player.stats.LandBattlesWon == 0)
		{
			if (LandBattleLocationManager.CurrentStageInLandBattle == 1)
			{
				lerper.SetLerp(SetStartingSize: true, 0f, 1f, 1f);
			}
			else if (LandBattleLocationManager.CurrentStageInLandBattle > 1)
			{
				ForceUpdateToCamera = true;
				lerper.SetLerp(SetStartingSize: true, 1f, 1f, 3f);
			}
		}
		else if (LandBattleLocationManager.CurrentStageInLandBattle == 0)
		{
			lerper.SetLerp(SetStartingSize: true, 0f, 1f, 1f);
		}
		else
		{
			ForceUpdateToCamera = true;
			lerper.SetLerp(SetStartingSize: true, 1f, 1f, 3f);
		}
	}

	public void UpdateCameraManager(float DeltaTIme)
	{
		if (lerper.Value != lerper.TargetValue || ForceUpdateToCamera)
		{
			ForceUpdateToCamera = false;
			lerper.UpdateLerpHandler(DeltaTIme * 0.1f);
			Sengine.WorldOriginandScale.Y = DefaultCameraY + CameraYDiffForShowingButtons * lerper.Value;
			Sengine.TargetWorldOriginandScale.Y = DefaultCameraY + CameraYDiffForShowingButtons * lerper.Value;
			CameraManager.SetZoomOriginToExactLocation(StandardZoomOrigin + ZoomOriginDiffForSHowingButtons * lerper.Value);
		}
	}
}
