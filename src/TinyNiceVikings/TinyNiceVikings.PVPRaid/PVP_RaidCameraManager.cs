using Microsoft.Xna.Framework;
using SEngine.Camera;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.TownMenu.World;

namespace TinyNiceVikings.PVPRaid;

internal class PVP_RaidCameraManager
{
	internal static void SetCameraForStartOfPVPOnOcean()
	{
		CameraManager.HardSetCameraPosition(new Vector3(-700f, ScreenOriginData.GetScreenOriginForThisScreenType(MenuState.Pier).Y, 1f));
		MenuCameraManager.SetZoomOriginForMenu();
	}

	internal static void SetCameraForStartOfBattle(bool IsNemesisBattle)
	{
		if (!IsNemesisBattle)
		{
			Vector2 screenOriginForThisScreenType = ScreenOriginData.GetScreenOriginForThisScreenType(MenuState.Pier);
			MenuCameraManager.SetZoomOriginForMenu();
			StartLerpForCamearAfterSignInAndBoatGoesToPier();
		}
	}

	internal static void StartLerpForCamearAfterSignInAndBoatGoesToPier()
	{
		CameraManager.SetCameraPositionWithLerp(new Vector3(600f, ScreenOriginData.GetScreenOriginForThisScreenType(MenuState.Pier).Y, 1f), 0.1f);
	}
}
