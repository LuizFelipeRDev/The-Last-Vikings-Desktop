using Microsoft.Xna.Framework;
using SEngine;
using SEngine.Camera;
using SEngine.Input;

namespace PixelCharacter.Cutscenes;

public class CameraEvent : BaseEvent
{
	private Vector3 startLocation;

	private Vector3 endLocation;

	private float lerpSpeed;

	private bool UseCameraStart;

	private float threshold;

	private bool hasDoneInitialCameraSet;

	public CameraEvent()
	{
		startLocation = Vector3.Zero;
		endLocation = Vector3.Zero;
		lerpSpeed = 1f;
	}

	public CameraEvent(Vector3 _startLocationAndScale, Vector3 _endLocationAndScale, float _lerpSpeed, bool _canInterrupt, float _interruptDelay = 0f, float cameraEndTargetThreshold = 0f, bool _UseCameraStart = true)
	{
		UseCameraStart = _UseCameraStart;
		startLocation = _startLocationAndScale;
		endLocation = _endLocationAndScale;
		lerpSpeed = _lerpSpeed;
		threshold = cameraEndTargetThreshold;
		eventData.canInterrupt = _canInterrupt;
		eventData.interruptDelay = _interruptDelay;
	}

	public void HardSetStartLocation(Vector3 _startLocationAndScale)
	{
		startLocation = _startLocationAndScale;
		CameraManager.HardSetCameraPosition(startLocation);
	}

	public override void EndEvent()
	{
		base.EndEvent();
	}

	public override void PlayEvent()
	{
		base.PlayEvent();
	}

	public override void InterruptEvent()
	{
		base.InterruptEvent();
		CameraManager.SetCameraPositionWithLerp(endLocation, lerpSpeed * eventData.skipMultiplier);
	}

	public override void UpdateEvent(float DeltaTime, TouchInput touchInput)
	{
		base.UpdateEvent(DeltaTime, touchInput);
		if (!eventData.startEvent || eventData.eventFinished)
		{
			return;
		}
		if (!hasDoneInitialCameraSet)
		{
			hasDoneInitialCameraSet = true;
			if (UseCameraStart)
			{
				CameraManager.HardSetCameraPosition(startLocation);
			}
			CameraManager.SetCameraPositionWithLerp(endLocation, lerpSpeed);
		}
		if (eventData.canInterrupt && !eventData.eventInterrupted && touchInput.MultiTouchTapArray[0].X > 0f)
		{
			InterruptEvent();
			touchInput.EmptyTouchInput();
		}
		if (threshold > 0f)
		{
			if (Sengine.WorldOriginandScale.X <= endLocation.X + threshold || Sengine.WorldOriginandScale.X >= endLocation.X - threshold || Sengine.WorldOriginandScale.Y <= endLocation.Y + threshold || Sengine.WorldOriginandScale.Y >= endLocation.Y - threshold)
			{
				EndEvent();
			}
		}
		else if (Sengine.WorldOriginandScale == endLocation)
		{
			EndEvent();
		}
	}
}
