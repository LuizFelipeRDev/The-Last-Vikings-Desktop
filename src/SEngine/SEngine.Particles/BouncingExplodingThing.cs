using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace SEngine.Particles;

public class BouncingExplodingThing : AnimatedGameObject
{
	private BounceController bouncer;

	private float FadeTime;

	private bool HasStartedFade;

	private bool UseStaticParticles;

	private float FadeDelay;

	public BouncingExplodingThing(Rectangle DrawRectangle)
	{
		DrawRect = DrawRectangle;
		bActive = false;
		SetDrawOriginToCentre();
		DrawOrigin.Y = DrawRect.Height;
		IsAnimating = false;
	}

	public void ForceGroundX(float NewFloor)
	{
		bouncer.ForceGroundY(NewFloor);
	}

	public void ForceSetMaxBounces(int NewMaxBounces)
	{
		bouncer.ForceSetMaxBounces(NewMaxBounces);
	}

	public void ForceSetGravity(int NewGravity_Default500)
	{
		bouncer.ForceSetGravity(NewGravity_Default500);
	}

	public void ForceSetFadeTime(float NewFadeTime, float _FadeDelay = 0f)
	{
		FadeDelay = _FadeDelay;
		FadeTime = NewFadeTime;
		HasStartedFade = false;
	}

	public void SetUseStaticParticles(bool Use)
	{
		UseStaticParticles = Use;
		if (bouncer != null)
		{
			bouncer.UseStaticParticles_IfolliderNotNull = Use;
		}
	}

	public bool SpawnBouncingExploditingThing(Vector2 StartPosition, Random Rnd, float MinScale, float MaxScale, int StartVerticalMin = -250, int StartVerticalMax = -50, int MinHorizontal = -100, int MaxHorizontalDirection = 100, float GroundPos = 0f, float Gravity = 500f)
	{
		if (!bActive)
		{
			FadeTime = -1f;
			HasStartedFade = false;
			bActive = true;
			vLocation = StartPosition;
			scale = (float)Rnd.Next((int)(MinScale * 100f), (int)(MaxScale * 100f)) * 0.01f;
			bouncer = new BounceController(StartPosition, Rnd.Next(MinHorizontal, MaxHorizontalDirection), GroundPos, 0.3f, 0.5f, Rnd.Next(StartVerticalMin, StartVerticalMax), Gravity);
			bouncer.UseStaticParticles_IfolliderNotNull = UseStaticParticles;
			return true;
		}
		return false;
	}

	public bool AreAllBouncesComplete()
	{
		return !bouncer.IsActive;
	}

	public void UpdateBouncingExplodingThing(float DeltaTime)
	{
		if (bActive)
		{
			vLocation += bouncer.UpdateBounceController_GetChangeFromLastFrame(DeltaTime);
			if (!bouncer.IsActive && !HasStartedFade && FadeTime >= 0f)
			{
				HasStartedFade = true;
				SetAlpha(AlphaTargetOnly: true, FadeTime, 1f, 0f);
				SetColourDelay(FadeDelay);
			}
			UpdateColours(DeltaTime);
			if (fAlpha == 0f)
			{
				bActive = false;
			}
			if (IsAnimating)
			{
				UpdateAnimation(DeltaTime);
			}
		}
	}

	public void DrawBouncingExplodingThing(SpriteBatch pointspritebatch, Texture2D Sprite, bool WillWorldOffsetDraw = true)
	{
		if (bActive)
		{
			if (WillWorldOffsetDraw)
			{
				WorldOffsetDraw(pointspritebatch, Sprite);
			}
			else
			{
				Draw(pointspritebatch, Sprite);
			}
		}
	}
}
