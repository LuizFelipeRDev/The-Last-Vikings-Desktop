using Microsoft.Xna.Framework;
using SEngine;
using SEngine.Camera;
using TinyNiceVikings.Boats;
using TinyNiceVikings.TownMenu.World;

namespace TinyNiceVikings.TownMenu;

internal class MenuCameraManager
{
	internal static void SetCameraForLogoScreen()
	{
		Vector2 screenOriginForThisScreenType = ScreenOriginData.GetScreenOriginForThisScreenType(MenuState.Title);
		CameraManager.HardSetCameraPosition(new Vector3(screenOriginForThisScreenType.X, screenOriginForThisScreenType.Y, 1f));
	}

	internal static void SetCameraForMercenariesStart()
	{
		CameraManager.SetCameraPositionWithLerp(new Vector3(7600f, ScreenOriginData.GetScreenOriginForThisScreenType(MenuState.Pier).Y, 0.8f), 0.5f);
	}

	internal static void SetCameraForCredits(bool StartShowingCredits = true)
	{
		Vector2 screenOriginForThisScreenType = ScreenOriginData.GetScreenOriginForThisScreenType(MenuState.Options);
		float num = 0f;
		if (StartShowingCredits)
		{
			num = 768f;
		}
		CameraManager.SetCameraPositionWithLerp(new Vector3(screenOriginForThisScreenType.X, screenOriginForThisScreenType.Y - num, 1f), 1f);
	}

	internal static void SetCameraForSupport(bool isEnteringSupportScreen)
	{
		Vector2 screenOriginForThisScreenType = ScreenOriginData.GetScreenOriginForThisScreenType(MenuState.Options);
		float num = 0f;
		if (isEnteringSupportScreen)
		{
			num = 768f;
		}
		CameraManager.SetCameraPositionWithLerp(new Vector3(screenOriginForThisScreenType.X, screenOriginForThisScreenType.Y - num, 1f), 1f);
	}

	internal static void SetCameraZoomOutForMercenariesGacha()
	{
		CameraManager.SetCameraPositionWithLerp(new Vector3(8000f, ScreenOriginData.GetScreenOriginForThisScreenType(MenuState.Pier).Y, 0.5f), 1f);
	}

	internal static void SetCameraForVikingsReturningToPier()
	{
		Vector2 screenOriginForThisScreenType = ScreenOriginData.GetScreenOriginForThisScreenType(MenuState.Pier);
		CameraManager.HardSetCameraPosition(new Vector3(screenOriginForThisScreenType.X, screenOriginForThisScreenType.Y, 0.75f));
		CameraManager.SetCameraPositionWithLerp(new Vector3(screenOriginForThisScreenType.X, screenOriginForThisScreenType.Y, 1f), 0.3f);
	}

	internal static void ZoomOutForBoatLeavingForRaid(Boat boat)
	{
		float num = 0.5f;
		CameraManager.SetCameraPositionWithLerp(new Vector3(boat.BoatPosition.X - (Sengine.ReferenceScreenRes.X * 0.5f / num - 256f), Sengine.TargetWorldOriginandScale.Y, 0.5f), 1f);
	}

	internal static void SetZoomOriginForMenu()
	{
		CameraManager.SetZoomOriginToExactLocation(new Vector2(512f, Sengine.ReferenceScreenRes.Y - SceneData.FloorHeight * SceneData.PixelScale));
	}

	internal static void TransirionCameraFromLogoToCampFire()
	{
		Vector2 screenOriginForThisScreenType = ScreenOriginData.GetScreenOriginForThisScreenType(MenuState.CampFire);
		CameraManager.SetCameraPositionWithLerp(new Vector3(screenOriginForThisScreenType.X, screenOriginForThisScreenType.Y, 1f), 1f);
	}

	internal static void GoToState(MenuState menustate)
	{
		Vector2 screenOriginForThisScreenType = ScreenOriginData.GetScreenOriginForThisScreenType(menustate);
		CameraManager.SetCameraPositionWithLerp(new Vector3(screenOriginForThisScreenType.X, screenOriginForThisScreenType.Y, 1f), 2f);
	}
}
