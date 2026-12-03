using System;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Boats;
using TinyNiceVikings.TownMenu.RoutePicker;

namespace TinyNiceVikings.BeachBattle;

internal class BoatArrivalManager
{
	private Boat boat;

	private float Speed;

	private float TargetSpeed;

	private bool Departing;

	private bool BoatHasToldEveryoneItHasArrived;

	private bool BoatWaitingInOceanForCameraStartMovingDuringPVP;

	private bool IsPVPBattle;

	public BoatArrivalManager(Player player)
	{
		IsPVPBattle = false;
		BoatHasToldEveryoneItHasArrived = false;
		boat = new Boat(player.GetMostRecentlySelectedBoatData());
		boat.BoatPosition.X = -700f;
		boat.BoatPosition.Y = 40f;
		Speed = 200f;
		Departing = false;
		BoatWaitingInOceanForCameraStartMovingDuringPVP = false;
		if (RouteSelectionManager.currentlyselectedRoute == Route.MultiPlayer)
		{
			BoatWaitingInOceanForCameraStartMovingDuringPVP = true;
			boat.BoatPosition.X = -700f;
			Speed = 10f;
			TargetSpeed = 10f;
			IsPVPBattle = true;
		}
		else
		{
			Speed = 500f;
			TargetSpeed = 15f;
		}
	}

	public void StartPVPBattle(bool IsNemesis)
	{
		BoatWaitingInOceanForCameraStartMovingDuringPVP = false;
		if (!IsNemesis)
		{
			TargetSpeed = 200f;
			return;
		}
		TargetSpeed = 0f;
		Speed = 0f;
	}

	public void StartExiting()
	{
		Departing = true;
	}

	public Boat GetBoatFromArrival()
	{
		return boat;
	}

	public void UpdateBoatArrival_NemesisBattle(float DeltaTIme)
	{
	}

	public bool UpdateBoatArrivalManager(float DeltaTime)
	{
		bool result = false;
		boat.UpdateBoat(DeltaTime);
		if (Departing)
		{
			if (boat.BoatPosition.X > -10000f)
			{
				float num = 100f;
				if (boat.BoatPosition.X > -200f)
				{
					boat.BoatPosition.X -= Math.Max(1f * DeltaTime, num * DeltaTime * (boat.BoatPosition.X / -200f));
				}
				else
				{
					boat.BoatPosition.X -= num * DeltaTime;
				}
			}
		}
		else
		{
			if (IsPVPBattle && Speed != TargetSpeed)
			{
				float value = TargetSpeed - Speed;
				if (Math.Abs(value) > 1f)
				{
					Speed += TargetSpeed * 0.08f;
				}
			}
			float num2 = 0f;
			if (BoatWaitingInOceanForCameraStartMovingDuringPVP && IsPVPBattle)
			{
				num2 = -500f;
			}
			if (boat.BoatPosition.X < 0f)
			{
				if (boat.BoatPosition.X > -100f + num2)
				{
					boat.BoatPosition.X += Speed * DeltaTime * ((boat.BoatPosition.X - num2) / -100f);
				}
				else
				{
					boat.BoatPosition.X += Speed * DeltaTime;
				}
				if (boat.BoatPosition.X > -3f && !BoatHasToldEveryoneItHasArrived)
				{
					BoatHasToldEveryoneItHasArrived = true;
					result = true;
				}
			}
		}
		return result;
	}

	public void DrawBoatArrivalManager(SpriteBatch pointspritebatch)
	{
		boat.DrawBoat(pointspritebatch);
	}
}
