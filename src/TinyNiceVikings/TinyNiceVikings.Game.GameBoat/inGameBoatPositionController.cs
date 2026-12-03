using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Boats;
using TinyNiceVikings.Game.Camera;
using TinyNiceVikings.Game.Colossus;
using TinyNiceVikings.Game.RowBar.Balancing;
using TinyNiceVikings.Game.World.Data;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.TownMenu.RoutePicker;

namespace TinyNiceVikings.Game.GameBoat;

internal class inGameBoatPositionController
{
	internal static float CurrentBoatPosition;

	public Boat boat;

	public float velocity;

	private float DefaultAcceleration;

	private float DefaultDragPercent;

	private float DefaultAccelarationApplicationTimer;

	private float Drag;

	private float Acceleration;

	private float AccelerationTimer;

	private float BoostTimer;

	private float SinkingSpeed = -1f;

	internal static float boatY = 100f;

	public inGameBoatPositionController(Player player)
	{
		PlayerBoatData mostRecentlySelectedBoatData = player.GetMostRecentlySelectedBoatData();
		boat = new Boat(mostRecentlySelectedBoatData);
		boat.BoatPosition = new Vector2(0f, boatY);
		if (RouteSelectionManager.GetIndexForTown() != 0)
		{
			int num = RouteSelectionManager.GetIndexForTown();
			if (FlagSettings.SkipBackToEarlierLevelFromCheckPoint)
			{
				num--;
			}
			int num2 = 0;
			if (FlagSettings.UseSlightHopBackToCheckPoint && FlagSettings.SkipBackToEarlierLevelFromCheckPoint)
			{
				num2 = 1;
			}
			boat.BoatPosition.X = WorldLayoutData.GetTownLocation(num + num2);
			if (FlagSettings.UseSlightHopBackToCheckPoint)
			{
				boat.BoatPosition.X -= RevisedCameraManager.HopBackDistance;
			}
		}
		BoatData.GetBoatStats(mostRecentlySelectedBoatData.ThisBoatType, ref DefaultAcceleration, ref DefaultDragPercent, ref DefaultAccelarationApplicationTimer, ref velocity);
		if (HeroActiveSpecialsData.BoatStartingSpeed_Boost != 0f)
		{
			velocity += HeroActiveSpecialsData.BoatStartingSpeed_Boost * 0.01f * velocity;
		}
		CurrentBoatPosition = boat.BoatPosition.X;
		player.livestats.StartGame(CurrentBoatPosition, player);
	}

	public void DoNewWaveNow(float Offset)
	{
		boat.BoatPosition.X = 0f;
		CurrentBoatPosition = 0f;
	}

	public List<Vector2> getSeatPosaitions()
	{
		return boat.GetSeatPositions();
	}

	public void StartSinking()
	{
		if (!(SinkingSpeed > 0f))
		{
			SinkingSpeed = 4f;
			boat.boatsinkingmanager.StartSinking(SinkingSpeed);
		}
	}

	public void UpdateinGameBoatPositionController(float DeltaTime, Player player)
	{
		float num = 1f;
		if (ColosusManager.ColosusActive)
		{
			num = ColosusManager.ColosusBlockingMovementMultiplierier;
		}
		boat.UpdateBoat(DeltaTime);
		if (AccelerationTimer > 0f)
		{
			AccelerationTimer -= DeltaTime;
			velocity += Acceleration * DeltaTime;
		}
		if (num > 0.9f)
		{
			velocity -= DeltaTime * velocity * Drag;
		}
		if (velocity > player.livestats.MV)
		{
			player.livestats.MV = velocity;
		}
		boat.BoatPosition.X += velocity * DeltaTime * num;
		CurrentBoatPosition = boat.BoatPosition.X;
	}

	public void DoAction(TargetZone targetzone, BarGameplayProgressRecord preogressrecord, bool StartTheboost)
	{
		preogressrecord.DoAction(targetzone, StartTheboost);
		if (StartTheboost)
		{
		}
		switch (targetzone)
		{
		case TargetZone.Arrows:
			targetzone = TargetZone.NormalRow;
			break;
		case TargetZone.UpgradedNormalRow_NowPerfect:
			targetzone = TargetZone.PerfectRow;
			break;
		case TargetZone.UpgradedEasyRow_NowMedium:
			targetzone = TargetZone.NormalRow;
			break;
		}
		switch (targetzone)
		{
		case TargetZone.EasyRow:
			Drag = DefaultDragPercent;
			Acceleration = DefaultAcceleration;
			AccelerationTimer = DefaultAccelarationApplicationTimer;
			break;
		case TargetZone.NormalRow:
			Drag = DefaultDragPercent;
			Acceleration = DefaultAcceleration * 1.3f;
			AccelerationTimer = DefaultAccelarationApplicationTimer;
			break;
		case TargetZone.PerfectRow:
			Drag = DefaultDragPercent;
			Acceleration = DefaultAcceleration * 2f;
			AccelerationTimer = DefaultAccelarationApplicationTimer;
			if (StartTheboost)
			{
				Acceleration *= 2f;
				AccelerationTimer *= 1.5f;
			}
			break;
		}
	}

	public void PreDrawBoat(SpriteBatch pointspritebatch)
	{
		boat.PreDrawBoat(pointspritebatch);
	}

	public void DrawBoat(SpriteBatch pointspritebatch)
	{
		boat.DrawBoat(pointspritebatch);
	}
}
