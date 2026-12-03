using Microsoft.Xna.Framework;
using SEngine;
using SEngine.Camera;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.TownMenu.World;

namespace TinyNiceVikings.BeachBattle;

internal class BeachBattleCameraManager
{
	internal static void SetCameraAtStartOfBoatArrival()
	{
		Vector2 screenOriginForThisScreenType = ScreenOriginData.GetScreenOriginForThisScreenType(MenuState.Pier);
		CameraManager.HardSetCameraPosition(new Vector3(-200f, screenOriginForThisScreenType.Y, 0.75f));
		CameraManager.SetCameraPositionWithLerp(new Vector3(0f, screenOriginForThisScreenType.Y, 1f), 0.1f);
		MenuCameraManager.SetZoomOriginForMenu();
	}

	internal static void ZoomInToShowNewHero()
	{
		CameraManager.SetCameraPositionWithLerp(new Vector3(Sengine.TargetWorldOriginandScale.X, Sengine.TargetWorldOriginandScale.Y, 1.4f), 1f);
	}

	internal static void ZoomOutFromShowingNewHero()
	{
		CameraManager.SetCameraPositionWithLerp(new Vector3(Sengine.TargetWorldOriginandScale.X, Sengine.TargetWorldOriginandScale.Y, 1f), 1f);
	}

	internal static void BeginPanOverBattleField(bool BarricadeIsActive)
	{
		float lerpSpeed = 0.2f;
		if (BarricadeIsActive)
		{
			lerpSpeed = 0.8f;
		}
		CameraManager.SetCameraPositionWithLerp(new Vector3(400f, Sengine.TargetWorldOriginandScale.Y, Sengine.TargetWorldOriginandScale.Z), lerpSpeed);
	}

	internal static void BeginPanBAckToBoat()
	{
		CameraManager.SetCameraPositionWithLerp(new Vector3(-100f, Sengine.TargetWorldOriginandScale.Y, Sengine.TargetWorldOriginandScale.Z), 0.2f);
	}
}
