using Microsoft.Xna.Framework;
using TinyNiceVikings.Boats;

namespace TinyNiceVikings.Game.GameBoat;

internal class GameBoatMovementController
{
	private const float ACCELERATION_DRAG = -50f;

	private const float IDEAL_MAX_SPEED = 200f;

	private const float REAL_MAX_SPEED = 1200f;

	public const float MIN_BOAT_SPEED = 0f;

	public const float DISPLACEMENTTOPIXELRATIO = 1.25f;

	private Boat oBoatRef = null;

	private Vector2 vLocation = Vector2.Zero;

	private float fCurrAcceleration = 0f;

	private float fCurrSpeed = 0f;

	private float fAccelerationDrag = 0f;

	private float fMinDrag = 0f;

	private bool bIgnoreDrag = false;

	public Boat BoatObject => oBoatRef;

	public Vector2 Location => vLocation;

	public float Speed => fCurrSpeed;

	public float Acceleration => fCurrAcceleration;

	public GameBoatMovementController(Boat boat)
	{
		oBoatRef = boat;
	}

	public void SetPosition(float X, float Y)
	{
		vLocation.X = X;
		vLocation.Y = Y;
		MapBoatToLocation();
	}

	public void SetAcceleration(float accel)
	{
		float num = (1200f - fCurrSpeed) / 1200f;
		float num2 = 35f;
		float num3 = 20f;
		fCurrSpeed += accel / num2 * num3 * num;
		fCurrAcceleration = accel * num;
	}

	public void Update(float dt)
	{
		if (oBoatRef != null)
		{
			UpdateSpeed(dt);
			MapBoatToLocation();
			oBoatRef.UpdateBoat(dt);
		}
	}

	private void MapBoatToLocation()
	{
		if (oBoatRef != null)
		{
			oBoatRef.BoatPosition = vLocation;
		}
	}

	private void UpdateSpeed(float DeltaTime)
	{
		if (!bIgnoreDrag)
		{
			float num = 200f;
			float num2 = 0f;
			float num3 = ((fCurrSpeed > num) ? num : fCurrSpeed);
			float num4 = num - num2;
			fAccelerationDrag = (num - num3) / num4 * fMinDrag + (num3 - num2) / num4 * -50f;
		}
		fCurrAcceleration += fAccelerationDrag * DeltaTime;
		fCurrSpeed += fCurrAcceleration * DeltaTime;
		if (fCurrSpeed < 0f)
		{
			fCurrAcceleration = 0f;
			fCurrSpeed = 0f;
		}
		float num5 = fCurrSpeed * DeltaTime * 1.25f;
		vLocation.X += num5;
	}
}
