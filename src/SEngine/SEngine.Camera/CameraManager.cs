using Microsoft.Xna.Framework;
using SEngine.Lerp;

namespace SEngine.Camera;

public class CameraManager
{
	public static bool isCameraUpdateEnabled = true;

	public static bool UpdateCamShakeOnly = false;

	public static void UpdateCameraEdgesInWorldSpace()
	{
		GetScreenEdgesInWorldSpace(out Sengine.CamLeftRightInWorldSpace, out Sengine.CamTopBottomInWorldSpace);
	}

	internal static void UpdateCamera(float DeltaTime)
	{
		if (isCameraUpdateEnabled)
		{
			Sengine.WorldOriginMovementThisFrame = Vector2.Zero;
			if (Sengine.WorldOriginandScale != Sengine.TargetWorldOriginandScale)
			{
				Sengine.WorldOriginMovementThisFrame = new Vector2(Sengine.WorldOriginandScale.X, Sengine.WorldOriginandScale.Y);
				Sengine.CameraLerper.UpdateLerpHandler(DeltaTime);
				Sengine.WorldOriginandScale = Sengine.CameraLerper.Value;
				Sengine.WorldOriginMovementThisFrame = new Vector2(Sengine.WorldOriginandScale.X, Sengine.WorldOriginandScale.Y) - Sengine.WorldOriginMovementThisFrame;
			}
		}
	}

	public static void HardSetCameraPosition(Vector3 CamearPositionAndWorldScale, bool IncludeInWorldOriginMovementThisFrame = false)
	{
		Vector2 vector = new Vector2(Sengine.WorldOriginandScale.X, Sengine.WorldOriginandScale.Y);
		Sengine.WorldOriginandScale = CamearPositionAndWorldScale;
		Sengine.TargetWorldOriginandScale = Sengine.WorldOriginandScale;
		if (IncludeInWorldOriginMovementThisFrame)
		{
			vector = new Vector2(Sengine.WorldOriginandScale.X, Sengine.WorldOriginandScale.Y) - vector;
			Sengine.WorldOriginMovementThisFrame += vector;
		}
		Sengine.CameraLerper.SetLerp(SetStartingSize: true, CamearPositionAndWorldScale, CamearPositionAndWorldScale, Sengine.CameraLerper.MultiplySpeed);
	}

	public static void SetCameraPositionWithLerp(Vector3 TargetCamearPositionAndScale, float LerpSpeed, bool ResetLerp = true)
	{
		Sengine.TargetWorldOriginandScale = TargetCamearPositionAndScale;
		if (ResetLerp)
		{
			Sengine.CameraLerper = new LerpHandler_Vector3();
			Sengine.CameraLerper.SetLerp(SetStartingSize: true, Sengine.WorldOriginandScale, Sengine.TargetWorldOriginandScale, LerpSpeed);
		}
		else
		{
			Sengine.CameraLerper.TargetValue = Sengine.TargetWorldOriginandScale;
		}
	}

	public static void ResetZoomOriginToScreenCenter()
	{
		Sengine.ZoomOrigin = Sengine.ReferenceScreenRes * 0.5f;
		Sengine.ZoomOriginDrawOffset = Vector2.Zero;
	}

	public static void SetZoomOriginToScreenPercent(Vector2 ScreenPercent)
	{
		Sengine.ZoomOrigin = Sengine.ReferenceScreenRes * ScreenPercent;
		Sengine.ZoomOriginDrawOffset = Sengine.ZoomOrigin - Sengine.ReferenceScreenRes * 0.5f;
	}

	public static void SetZoomOriginToExactLocation(Vector2 NewZoomOrigin)
	{
		Sengine.ZoomOrigin = NewZoomOrigin;
		Sengine.ZoomOriginDrawOffset = Sengine.ZoomOrigin - Sengine.ReferenceScreenRes * 0.5f;
	}

	public static void GetScreenEdgesInWorldSpace(out Vector2 LeftRght, out Vector2 TopBottom)
	{
		GetScreenEdgesInWorldSpaceAtDepth(out LeftRght, out TopBottom, 1f);
	}

	public static void GetScreenEdgesInWorldSpaceAtDepth(out Vector2 LeftRght, out Vector2 TopBottom, float OneDividedByZDepth)
	{
		if (Sengine.ZoomOrigin.X == 512f)
		{
			float num = (Sengine.ReferenceScreenRes.X - Sengine.ZoomOrigin.X) / Sengine.WorldOriginandScale.Z;
			if (OneDividedByZDepth != 1f)
			{
				num *= OneDividedByZDepth;
			}
			LeftRght = new Vector2(Sengine.WorldOriginandScale.X - num, Sengine.WorldOriginandScale.X + num);
		}
		else
		{
			_ = 1f;
			LeftRght.X = Sengine.WorldOriginandScale.X + (Sengine.ReferenceScreenRes.X - Sengine.ZoomOrigin.X) / Sengine.WorldOriginandScale.Z;
			LeftRght.Y = Sengine.WorldOriginandScale.X - (Sengine.ReferenceScreenRes.X - (Sengine.ReferenceScreenRes.X - Sengine.ZoomOrigin.X)) / Sengine.WorldOriginandScale.Z;
		}
		if (Sengine.ZoomOrigin.X == 384f)
		{
			float num2 = (Sengine.ReferenceScreenRes.Y - Sengine.ZoomOrigin.Y) / Sengine.WorldOriginandScale.Z;
			if (OneDividedByZDepth != 1f)
			{
				num2 *= OneDividedByZDepth;
			}
			TopBottom = new Vector2(Sengine.WorldOriginandScale.Y - num2, Sengine.WorldOriginandScale.Y + num2);
		}
		else
		{
			_ = 1f;
			TopBottom.X = Sengine.WorldOriginandScale.Y + (Sengine.ReferenceScreenRes.Y - Sengine.ZoomOrigin.Y) / Sengine.WorldOriginandScale.Z * OneDividedByZDepth;
			TopBottom.Y = Sengine.WorldOriginandScale.Y - (Sengine.ReferenceScreenRes.Y - (Sengine.ReferenceScreenRes.Y - Sengine.ZoomOrigin.Y)) / Sengine.WorldOriginandScale.Z * OneDividedByZDepth;
		}
	}
}
