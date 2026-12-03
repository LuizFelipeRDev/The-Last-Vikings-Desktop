using Microsoft.Xna.Framework.Graphics;
using SEngine.Camera;
using SEngine.Objects;

namespace SEngine.Main;

public class Updates
{
	public static void UpdateEveryFrame(float DeltaTime, GraphicsDevice GraphicsDevice)
	{
		Sengine.NumberOfUpdates++;
		FlashingAlpha.updateFlashingApha(DeltaTime);
		CameraManager.UpdateCamera(DeltaTime);
		if (CameraManager.isCameraUpdateEnabled)
		{
			CameraShake.UpdateCameraShake(DeltaTime);
			CameraManager.UpdateCameraEdgesInWorldSpace();
		}
		else if (CameraManager.UpdateCamShakeOnly)
		{
			CameraShake.UpdateCameraShake(DeltaTime);
		}
		if (!Flags.BlockOrientationChange)
		{
			Orientation.UpdateRotation(GraphicsDevice);
		}
	}

	public static void UpdateAtTheSTartOfDraw()
	{
		Sengine.NumberOfUpdates = 0;
	}
}
