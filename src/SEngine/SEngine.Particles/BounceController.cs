using Microsoft.Xna.Framework;

namespace SEngine.Particles;

public class BounceController
{
	private float Gravity;

	private float HorizontalDirection;

	private float HorizontalMultiplierOnBouce;

	private float VerticalMultiplierOnBouce;

	private int MaxBounces;

	private float GroundY;

	private float VerticalVelocity;

	public Vector2 CurrentLoc;

	public bool IsActive;

	private float YFlip = 1f;

	public bool UseStaticParticles_IfolliderNotNull = true;

	public static SimpleParticleCollider simpleparticlecollider;

	private float Bounce_AirFriction;

	public BounceController(Vector2 StartPosition, float _HorizontalDirection, float _GroundY = 0f, float _VerticalMultiplierOnBouce = 0.3f, float _HorizontalMultiplierOnBouce = 0.5f, float ForceStartingVelocity = 150f, float _Gravity = 500f, int _MaxBounces = 5)
	{
		Reset(StartPosition, _HorizontalDirection, _GroundY, _VerticalMultiplierOnBouce, _HorizontalMultiplierOnBouce, ForceStartingVelocity, _Gravity, _MaxBounces);
	}

	public void InvertYForWorldOffset()
	{
		YFlip = -1f;
	}

	public void Reset(Vector2 StartPosition, float _HorizontalDirection, float _GroundY = 0f, float _VerticalMultiplierOnBouce = 0.3f, float _HorizontalMultiplierOnBouce = 0.5f, float ForceStartingVelocity = 150f, float _Gravity = 500f, int _MaxBounces = 5)
	{
		IsActive = true;
		CurrentLoc = StartPosition;
		Gravity = _Gravity;
		HorizontalDirection = _HorizontalDirection;
		HorizontalMultiplierOnBouce = _HorizontalMultiplierOnBouce;
		VerticalMultiplierOnBouce = _VerticalMultiplierOnBouce;
		MaxBounces = _MaxBounces;
		GroundY = _GroundY;
		VerticalVelocity = ForceStartingVelocity;
	}

	public void ForceGroundY(float NewGroundY)
	{
		GroundY = NewGroundY;
	}

	public void ForceSetMaxBounces(int NewMaxBounces)
	{
		MaxBounces = NewMaxBounces;
	}

	public void ForceSetGravity(int NewGravity_Default500)
	{
		Gravity = NewGravity_Default500;
	}

	public void SetAirFriction(float _Bounce_AirFriction)
	{
		Bounce_AirFriction = _Bounce_AirFriction;
	}

	public Vector2 UpdateBounceController_GetChangeFromLastFrame(float DeltaTIme)
	{
		if (IsActive)
		{
			Vector2 currentLoc = CurrentLoc;
			if (DeltaTIme > 0f)
			{
				if (Bounce_AirFriction != 0f)
				{
					VerticalVelocity -= VerticalVelocity * DeltaTIme * Bounce_AirFriction;
					HorizontalDirection -= HorizontalDirection * DeltaTIme * Bounce_AirFriction;
				}
				VerticalVelocity += Gravity * DeltaTIme;
				CurrentLoc.Y += VerticalVelocity * DeltaTIme * YFlip;
				CurrentLoc.X += HorizontalDirection * DeltaTIme;
				if (UseStaticParticles_IfolliderNotNull && simpleparticlecollider != null)
				{
					GroundY = simpleparticlecollider.GetFloorNow(CurrentLoc.X);
				}
				if ((CurrentLoc.Y > GroundY && YFlip == 1f) || (CurrentLoc.Y > GroundY && YFlip == -1f))
				{
					CurrentLoc.Y = GroundY;
					VerticalVelocity = 0f - VerticalVelocity;
					VerticalVelocity *= VerticalMultiplierOnBouce;
					HorizontalDirection *= HorizontalMultiplierOnBouce;
					if (MaxBounces == 0)
					{
						IsActive = false;
					}
					MaxBounces--;
				}
			}
			return CurrentLoc - currentLoc;
		}
		return Vector2.Zero;
	}
}
