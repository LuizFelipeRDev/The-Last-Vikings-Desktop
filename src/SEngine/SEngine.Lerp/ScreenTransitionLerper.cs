using Microsoft.Xna.Framework;

namespace SEngine.Lerp;

public class ScreenTransitionLerper
{
	private Vector2 OffscreenLocationOffset;

	public Vector2 CurrentLerperOffset;

	private Vector2 CurrentTargetTargetLocation;

	public bool LerpIsActive;

	private float LerpTimer;

	public bool CloseEnoughForButtonPress;

	public ScreenTransitionLerper(ScreenTransitionLerpType transitiontype, Vector2 FinalRestingPlace)
	{
		CloseEnoughForButtonPress = false;
		Vector2 vector = FinalRestingPlace;
		vector -= Sengine.ReferenceScreenRes * 0.5f;
		vector.Normalize();
		LerpTimer = 0f;
		switch (transitiontype)
		{
		case ScreenTransitionLerpType.FromNearest:
			OffscreenLocationOffset = Sengine.ReferenceScreenRes * vector * 1.5f;
			break;
		case ScreenTransitionLerpType.FromHearestVerticalEdges:
			if (vector.Y > 0.5f)
			{
				OffscreenLocationOffset = new Vector2(0f, Sengine.ReferenceScreenRes.Y * 1.5f);
			}
			else
			{
				OffscreenLocationOffset = new Vector2(0f, Sengine.ReferenceScreenRes.Y * -1.5f);
			}
			break;
		case ScreenTransitionLerpType.FromNearestSide:
			if (vector.X > 0.5f)
			{
				OffscreenLocationOffset = new Vector2(Sengine.ReferenceScreenRes.X * 1.5f, 0f);
			}
			else
			{
				OffscreenLocationOffset = new Vector2(Sengine.ReferenceScreenRes.X * -1.5f, 0f);
			}
			break;
		case ScreenTransitionLerpType.FromLeft:
			OffscreenLocationOffset = new Vector2(Sengine.ReferenceScreenRes.X * -1.5f, 0f);
			break;
		case ScreenTransitionLerpType.FromRight:
			OffscreenLocationOffset = new Vector2(Sengine.ReferenceScreenRes.X * 1.5f, 0f);
			break;
		case ScreenTransitionLerpType.FromTop:
			OffscreenLocationOffset = new Vector2(0f, Sengine.ReferenceScreenRes.Y * -1.5f);
			break;
		case ScreenTransitionLerpType.FromBottom:
			OffscreenLocationOffset = new Vector2(0f, Sengine.ReferenceScreenRes.Y * 1.5f);
			break;
		}
		CurrentLerperOffset = OffscreenLocationOffset;
		CurrentTargetTargetLocation = Vector2.Zero;
		LerpIsActive = true;
		if (transitiontype == ScreenTransitionLerpType.None)
		{
			LerpIsActive = false;
			CloseEnoughForButtonPress = true;
		}
	}

	public void InitiateLerpOffScreen()
	{
		CloseEnoughForButtonPress = false;
		CurrentTargetTargetLocation = OffscreenLocationOffset;
		LerpTimer = 0f;
		LerpIsActive = true;
	}

	public void UpdateScreenTransitionlerper(float DeltaTime)
	{
		if (CurrentLerperOffset != CurrentTargetTargetLocation)
		{
			LerpMath.LerpVector(DeltaTime, 0.5f, 0.5f, ref LerpTimer, CurrentTargetTargetLocation, ref CurrentLerperOffset);
			if (CurrentTargetTargetLocation == Vector2.Zero && CurrentLerperOffset.Length() < 10f)
			{
				CloseEnoughForButtonPress = true;
			}
			if (CurrentLerperOffset == CurrentTargetTargetLocation)
			{
				LerpIsActive = false;
			}
		}
	}
}
