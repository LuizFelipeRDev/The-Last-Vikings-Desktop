using Microsoft.Xna.Framework;

namespace SEngine.Camera;

public class CameraSnapShot
{
	private Vector3 TargetLocationAndScale;

	private Vector3 LocationAndScale;

	private Vector2 ZoomOrigin;

	private Vector2 ZoomOriginDrawOffset;

	private bool HasBeenSet;

	public void TakeSnapShot()
	{
		HasBeenSet = true;
		TargetLocationAndScale = Sengine.TargetWorldOriginandScale;
		LocationAndScale = Sengine.WorldOriginandScale;
		ZoomOrigin = Sengine.ZoomOrigin;
		ZoomOriginDrawOffset = Sengine.ZoomOriginDrawOffset;
	}

	public void SetToSavedSnapShot()
	{
		Sengine.TargetWorldOriginandScale = TargetLocationAndScale;
		Sengine.WorldOriginandScale = LocationAndScale;
		Sengine.ZoomOrigin = ZoomOrigin;
		Sengine.ZoomOriginDrawOffset = ZoomOriginDrawOffset;
	}
}
