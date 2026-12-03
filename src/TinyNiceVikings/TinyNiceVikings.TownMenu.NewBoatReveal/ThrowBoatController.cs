using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Objects;
using TinyNiceVikings.Audio;
using TinyNiceVikings.Boats;

namespace TinyNiceVikings.TownMenu.NewBoatReveal;

internal class ThrowBoatController
{
	private float Speed;

	private float Gravity;

	private float YPos;

	private bool Active = false;

	private bool IsInWater;

	private DualSinOscillator sinoscilla;

	private static float OscialtorHeight = 5f;

	private float TimeMultiplier;

	private float XSpeed;

	private BoatDropSplash myBoatDrop;

	public bool canDrawSplash;

	private bool SplashOnce;

	public ThrowBoatController()
	{
		YPos = 0f;
		Speed = -450f;
		Gravity = 1200f;
		IsInWater = false;
		sinoscilla = new DualSinOscillator(1f, 1f, 0f, OscialtorHeight);
		TimeMultiplier = 1f;
		XSpeed = 30f;
		myBoatDrop = new BoatDropSplash(this);
		canDrawSplash = false;
		SplashOnce = true;
	}

	public void ActivateBounce()
	{
		Active = true;
	}

	public float UpdatehrowBoatController(float DeltaTime, out float XDiff)
	{
		XDiff = 0f;
		myBoatDrop.UpdateBoatDropSplash(DeltaTime);
		if (Active)
		{
			if (!IsInWater)
			{
				XDiff = XSpeed * DeltaTime;
				YPos += Speed * DeltaTime;
				Speed += Gravity * DeltaTime;
				if (YPos > 40f)
				{
					IsInWater = true;
					SoundEffectsManager.PlaySpecificSound(SoundEffectType.BigSplash);
					YPos = 40f;
				}
			}
			else
			{
				if (XSpeed > 0f)
				{
					XSpeed -= XSpeed * 0.3f * DeltaTime;
					if (XSpeed < 5f)
					{
						XSpeed = 0f;
					}
					XDiff = XSpeed * DeltaTime;
				}
				if (SplashOnce)
				{
					canDrawSplash = true;
					SplashOnce = false;
				}
				if (TimeMultiplier < 0.3f)
				{
					TimeMultiplier = 0.3f;
				}
				sinoscilla.UpdateDualSinOscillator(DeltaTime * TimeMultiplier);
				TimeMultiplier -= DeltaTime * 0.06f;
				YPos = 40f + OscialtorHeight + sinoscilla.CurrentOffset.Y * TimeMultiplier;
			}
		}
		return YPos;
	}

	public void DrawBoatBounce(SpriteBatch pointspritebatch, Vector2 BoatPosition, Boat Newboat)
	{
		if (canDrawSplash)
		{
			myBoatDrop.DrawBoatDropSplash(pointspritebatch, BoatPosition, Newboat);
		}
	}
}
