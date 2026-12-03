using System;
using Microsoft.Xna.Framework;
using SEngine;
using SEngine.Camera;
using TinyNiceVikings.Game.GameBoat;

namespace TinyNiceVikings.Game.Camera;

internal class GameCameraManager
{
	private enum CAMERA_STATE
	{
		IDLE,
		CHASE_PLAYER
	}

	private float SPEED_REF_FOR_ZOOMING_OUT = 200f;

	private float INITIAL_ZOOM;

	private float ZOOMED_OUT_VALUE;

	private float fRightBound;

	private CAMERA_STATE eState;

	private GameBoatMovementController oFollowTarget;

	private Vector3 vCamPosZoom;

	private bool IsZoomedOutForTownIcon;

	private bool IsZoomedOutForHeroSpecial;

	public GameCameraManager(GameBoatMovementController target)
	{
		CameraManager.SetZoomOriginToExactLocation(new Vector2(512f, 714f));
		Init(target);
		vCamPosZoom = new Vector3(0f, 0f, INITIAL_ZOOM);
		fRightBound = 0.75f * Sengine.ReferenceScreenRes.X;
		eState = CAMERA_STATE.CHASE_PLAYER;
		UpdateCameraPosition();
	}

	public void Init(GameBoatMovementController target)
	{
		oFollowTarget = target;
		float val = 246f;
		float num = Math.Max(oFollowTarget.BoatObject.FullBoatLength, val);
		INITIAL_ZOOM = 1f - num / 288f * 0.14f;
		ZOOMED_OUT_VALUE = 0.9f * INITIAL_ZOOM;
		CameraManager.SetZoomOriginToExactLocation(new Vector2(target.Location.X, target.Location.Y));
	}

	public void ZoomOutForTownIcon()
	{
		IsZoomedOutForTownIcon = true;
	}

	public void CancelZoomOutForTownIcon()
	{
		IsZoomedOutForTownIcon = false;
	}

	private void UpdateCameraPosition()
	{
		Vector2 zoomOriginToExactLocation = RenderMath.TranslateWorldSpaceToScreenSpace(oFollowTarget.Location);
		CameraManager.SetZoomOriginToExactLocation(zoomOriginToExactLocation);
		float z = vCamPosZoom.Z;
		if (IsZoomedOutForTownIcon)
		{
			z = Math.Min(0.5f, vCamPosZoom.Z);
			CameraManager.SetZoomOriginToExactLocation(new Vector2(512f, 600f));
		}
		CameraManager.HardSetCameraPosition(new Vector3(vCamPosZoom.X, vCamPosZoom.Y, z), IncludeInWorldOriginMovementThisFrame: true);
	}

	public void Update(float dt)
	{
		if (eState == CAMERA_STATE.CHASE_PLAYER && oFollowTarget != null)
		{
			Vector2 vector = RenderMath.TranslateWorldSpaceToScreenSpace(oFollowTarget.Location);
			float num = INITIAL_ZOOM + oFollowTarget.Speed / SPEED_REF_FOR_ZOOMING_OUT * (ZOOMED_OUT_VALUE - INITIAL_ZOOM);
			float num2 = ((oFollowTarget.Acceleration > 0f) ? 2f : 1f);
			vCamPosZoom.Z += num2 * dt * (num - vCamPosZoom.Z);
			vCamPosZoom.X += dt * 2f * (oFollowTarget.Location.X - vCamPosZoom.X);
			if (vector.X > fRightBound)
			{
				vCamPosZoom.X += vector.X - fRightBound;
			}
			UpdateCameraPosition();
		}
	}
}
