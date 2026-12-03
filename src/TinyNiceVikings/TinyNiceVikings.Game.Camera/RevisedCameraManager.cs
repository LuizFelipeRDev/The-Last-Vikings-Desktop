using Microsoft.Xna.Framework;
using SEngine;
using SEngine.Camera;
using TinyNiceVikings.Boats;
using TinyNiceVikings.Game.GameBoat;
using TinyNiceVikings.Game.GameBoat.BoatArmy;
using TinyNiceVikings.Game.World.Data;
using TinyNiceVikings.TownMenu.RoutePicker;

namespace TinyNiceVikings.Game.Camera;

internal class RevisedCameraManager
{
	internal static float HopBackDistance = 1000f;

	private bool IsZoomedOutForTownIcon;

	private LerpHandler_Float LerperForZoom;

	private float WorldScaleZ;

	private Vector3 CameraPositionLastFrame;

	private bool IsZoomedOutForHeroSpecial;

	private bool IsZoomedOurForBoss;

	public RevisedCameraManager(Boat boat)
	{
		float num = 0f;
		if (RouteSelectionManager.GetIndexForTown() != 0)
		{
			int num2 = RouteSelectionManager.GetIndexForTown();
			if (FlagSettings.SkipBackToEarlierLevelFromCheckPoint)
			{
				num2--;
			}
			int num3 = 0;
			if (FlagSettings.UseSlightHopBackToCheckPoint && FlagSettings.SkipBackToEarlierLevelFromCheckPoint)
			{
				num3 = 1;
			}
			num = WorldLayoutData.GetTownLocation(num2 + num3);
			num -= 7000f;
			if (FlagSettings.UseSlightHopBackToCheckPoint)
			{
				num -= HopBackDistance;
			}
		}
		CameraManager.HardSetCameraPosition(new Vector3(num, -100f, 1f));
		CameraManager.SetZoomOriginToExactLocation(new Vector2(256f, 714f));
		LerperForZoom = new LerpHandler_Float();
		WorldScaleZ = 1f;
		CameraPositionLastFrame = Sengine.WorldOriginandScale;
		IsZoomedOurForBoss = false;
	}

	public void DoNewWaveNow(float ScrollDistance)
	{
		CameraPositionLastFrame.X -= ScrollDistance;
	}

	public void ZoomOutForBoss()
	{
		IsZoomedOurForBoss = true;
		DoZoom();
	}

	public void CancelZoomOutForBoss()
	{
		IsZoomedOurForBoss = false;
		if (!IsZoomedOutForTownIcon && !IsZoomedOutForHeroSpecial)
		{
			DoZoom(IsZoom: false);
		}
	}

	public void ZoomOutOfrheroSpcial()
	{
		IsZoomedOutForHeroSpecial = true;
		DoZoom();
	}

	public void CancelZoomOutOfrheroSpcial()
	{
		IsZoomedOutForHeroSpecial = false;
		if (!IsZoomedOutForTownIcon && !IsZoomedOurForBoss)
		{
			DoZoom(IsZoom: false);
		}
	}

	public void ZoomOutForTownIcon()
	{
		IsZoomedOutForTownIcon = true;
		DoZoom();
	}

	public void CancelZoomOutForTownIcon()
	{
		IsZoomedOutForTownIcon = false;
		if (!IsZoomedOutForHeroSpecial && !IsZoomedOurForBoss)
		{
			DoZoom(IsZoom: false);
		}
	}

	private void DoZoom(bool IsZoom = true)
	{
		if (IsZoom)
		{
			LerperForZoom.SetLerp(SetStartingSize: false, 0f, 1f, 1f);
		}
		else
		{
			LerperForZoom.SetLerp(SetStartingSize: false, 1f, 0f, 1f);
		}
	}

	public void UpdateCameraManager(ingame_BoatManager ingame_boatmanager, float DeltaTime)
	{
		LerperForZoom.UpdateLerpHandler(DeltaTime);
		float x = ingame_boatmanager.ingameboatpositioncontroller.boat.BoatPosition.X;
		x += SubSeatGroupManager_StaticContainer.XOffsetForSuads;
		float num = CameraPositionLastFrame.X + (x - Sengine.WorldOriginandScale.X) * DeltaTime * 3f;
		if (num < x - 500f)
		{
			num = x - 500f;
		}
		CameraManager.HardSetCameraPosition(new Vector3(num, Sengine.WorldOriginandScale.Y, WorldScaleZ - LerperForZoom.Value * (0.2f * Sengine.ScreenRatioUpwardsMultiplier.Y)), IncludeInWorldOriginMovementThisFrame: true);
		CameraPositionLastFrame = Sengine.WorldOriginandScale;
	}
}
