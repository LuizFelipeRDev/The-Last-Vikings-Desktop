using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.LandBattles.SpecialAttack.AttackRender.PatternController;

namespace TinyNiceVikings.LandBattles.SpecialAttack.AttackRender;

internal class AttackParticle : AnimatedGameObject
{
	private Vector2 DriftDirection;

	private float Speed;

	private float Drag;

	private bool UsingSpeed;

	private AutoKillPosition autokillpos;

	private float RotationSpeed;

	private SpinDiection spindirection;

	private float LifeTime;

	private Rectangle DeathAnimBaseRect;

	private float DeathAnimFrameRate;

	private int DeathAnimFrames;

	private AfterLifeAction afterlifeeffect;

	private Life lifestate;

	public bool IsAlive;

	private float LifeRemaining;

	public Texture2D textureToDrawWith;

	private Pattern_Base pattern_reference;

	private float Targetscale;

	private float Original_Birth_ScaleTime;

	private float Birth_ScaleTimer;

	private float DeathAlphaTime;

	private float DeathScaletime;

	private float DeathScaleTimer;

	public bool FlipSprite;

	private Vector2 ExtraToAddToLocationOnFirstUpadate;

	public AttackParticle()
	{
		spindirection = SpinDiection.None;
		FlipSprite = false;
		ExtraToAddToLocationOnFirstUpadate = Vector2.Zero;
		autokillpos = AutoKillPosition.None;
	}

	public void PairWithPattern(Pattern_Base newpattern)
	{
		pattern_reference = newpattern;
	}

	public void SetAutoKillPosition(AutoKillPosition killposition)
	{
		autokillpos = killposition;
	}

	public void SetBirth_CallAfterSettingScaleAndAlpha(float AlphaUpTime, float ScaleUpTime)
	{
		lifestate = Life.Birth;
		if (AlphaUpTime > 0f)
		{
			SetAlpha(AlphaTargetOnly: false, AlphaUpTime, 0f, fAlpha);
		}
		if (ScaleUpTime > 0f)
		{
			Original_Birth_ScaleTime = ScaleUpTime;
			Birth_ScaleTimer = 0f;
		}
		Targetscale = scale;
	}

	public void Reset()
	{
		PlayOnlyOnce = false;
		lifestate = Life.Dead;
		pattern_reference = null;
		spindirection = SpinDiection.None;
		SetAlpha(1f);
		autokillpos = AutoKillPosition.None;
		Rotation = 0f;
		RotationSpeed = 0f;
	}

	public void SetUpRandomStart(float XOffset, float YOffset, Random Rnd)
	{
		ExtraToAddToLocationOnFirstUpadate = new Vector2(MathStuff.getRandomFloat(XOffset * -0.5f, XOffset * 0.5f, Rnd), MathStuff.getRandomFloat(YOffset * -0.5f, YOffset * 0.5f, Rnd));
	}

	public void SetUpRandomMovement(int AngleInDegrees, int WidthOfSpreadInDegrees, float SpeedMin, float SpeedMax, float Drag, Random Rnd)
	{
		UsingSpeed = true;
		AngleInDegrees -= 90;
		if (WidthOfSpreadInDegrees > 0)
		{
			AngleInDegrees += Game1.Rnd.Next(-WidthOfSpreadInDegrees / 2, WidthOfSpreadInDegrees / 2);
		}
		DriftDirection = MathStuff.GetRadianToVector(MathStuff.GetDegreesToRadians(AngleInDegrees));
		Speed = MathStuff.getRandomFloat(SpeedMax, SpeedMax, Rnd);
	}

	public void SetRotationBehaviour(SpinDiection _spindirection, Random Rnd, float MinSpeed, float MaxSpeed, bool SetToRandomRotationAtStart = true)
	{
		spindirection = _spindirection;
		float num = Rnd.Next((int)(MinSpeed * 1000f), (int)(MinSpeed * 1000f));
		num *= 0.01f;
		if (spindirection == SpinDiection.Backwards && num > 0f)
		{
			num = 0f - num;
		}
		else if (spindirection == SpinDiection.Random && Rnd.Next(0, 2) == 0)
		{
			num = 0f - num;
		}
		RotationSpeed = num;
		if (SetToRandomRotationAtStart)
		{
			Rotation = MathStuff.GetRandomRadian_From360Degrees(Rnd);
		}
	}

	public void UpdateAttackParticle(float DeltaTime, ref bool _isActive)
	{
		if (!IsAlive)
		{
			return;
		}
		if (lifestate == Life.Birth)
		{
			if (Birth_ScaleTimer < Original_Birth_ScaleTime)
			{
				Birth_ScaleTimer += DeltaTime;
				scale = Birth_ScaleTimer / Original_Birth_ScaleTime * Targetscale;
			}
			else
			{
				scale = Targetscale;
			}
			if (fTargetAlpha == fAlpha && scale == Targetscale)
			{
				lifestate = Life.Alive;
			}
		}
		if (spindirection != SpinDiection.None)
		{
			Rotation += RotationSpeed * DeltaTime;
		}
		if (Speed > 0f)
		{
			vLocation += Speed * DeltaTime * DriftDirection;
			Speed -= Drag * DeltaTime;
		}
		if (LifeRemaining >= 0f && lifestate != Life.Birth)
		{
			LifeRemaining -= DeltaTime;
			if (LifeRemaining < 0f)
			{
				lifestate = Life.Dying;
				SetDying();
			}
		}
		if (lifestate == Life.Dying)
		{
			if (DeathScaletime > 0f)
			{
				if (DeathScaleTimer > 0f)
				{
					DeathScaleTimer -= DeltaTime;
					scale = DeathScaleTimer / DeathScaletime * Targetscale;
				}
				else
				{
					scale = 0f;
					KillParticle();
				}
			}
			if (fAlpha == 0f)
			{
				KillParticle();
			}
		}
		if (UpdateAnimation(DeltaTime) && PlayOnlyOnce)
		{
			KillParticle();
		}
		if (pattern_reference != null)
		{
			vLocation = pattern_reference.vLocation;
			if (!pattern_reference.IsActive)
			{
				KillParticle();
				lifestate = Life.Dead;
			}
		}
		UpdateColours(DeltaTime);
		CheckPositionCull();
		if (lifestate != Life.Dead)
		{
			_isActive = true;
		}
	}

	private void CheckPositionCull()
	{
		if (autokillpos == AutoKillPosition.None)
		{
			return;
		}
		switch (autokillpos)
		{
		case AutoKillPosition.OffRight:
			if (vLocation.X > Sengine.ReferenceScreenRes.X && vLocation.X - (float)DrawRect.Width * scale > Sengine.ReferenceScreenRes.X)
			{
				KillParticle();
			}
			break;
		case AutoKillPosition.OffLeft:
			if (vLocation.X < 0f && vLocation.X + (float)DrawRect.Width * scale < 0f)
			{
				KillParticle();
			}
			break;
		case AutoKillPosition.OffTop:
			if (vLocation.Y < 0f && vLocation.Y + (float)DrawRect.Height * scale < 0f)
			{
				KillParticle();
			}
			break;
		case AutoKillPosition.OffBotton:
			if (vLocation.Y > Sengine.ReferenceScreenRes.Y && vLocation.Y - (float)DrawRect.Height * scale > Sengine.ReferenceScreenRes.Y)
			{
				KillParticle();
			}
			break;
		case AutoKillPosition.OffScreen:
			if (!MathStuff.CheckPointCollision(CollisionFromCentre: true, Sengine.ReferenceScreenRes * 0.5f, 1f, Sengine.ReferenceScreenRes.X + (float)DrawRect.Width * scale, Sengine.ReferenceScreenRes.Y + (float)DrawRect.Height * scale, vLocation))
			{
				KillParticle();
			}
			break;
		}
	}

	private void SetDying()
	{
		if (DeathAlphaTime > 0f)
		{
			SetAlpha(AlphaTargetOnly: true, DeathAlphaTime, fAlpha, 0f);
		}
		if (afterlifeeffect == AfterLifeAction.playanimation)
		{
			SetUpAnimation(DeathAnimBaseRect, DeathAnimFrames, StartOnRandomFrame: false, DeathAnimFrameRate, DeathAnimFrameRate, Game1.Rnd);
			PlayOnlyOnce = true;
		}
		else if (DeathAlphaTime == 0f && DeathScaletime == 0f)
		{
			KillParticle();
		}
	}

	public void KillParticle()
	{
		IsAlive = false;
		lifestate = Life.Dead;
		if (pattern_reference != null)
		{
			pattern_reference.DeactivatePattern_Base();
		}
	}

	public void DrawParticle(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		if (IsAlive)
		{
			if (ExtraToAddToLocationOnFirstUpadate != Vector2.Zero)
			{
				vLocation += ExtraToAddToLocationOnFirstUpadate;
				ExtraToAddToLocationOnFirstUpadate = Vector2.Zero;
			}
			if (FlipSprite)
			{
				Draw(pointspritebatch, textureToDrawWith, Offset, new Vector2(0f - scale, scale * Sengine.ScreenRatioUpwardsMultiplier.Y));
			}
			else
			{
				Draw(pointspritebatch, textureToDrawWith, Offset);
			}
		}
	}

	private void SetAlive()
	{
		if (lifestate == Life.Dead)
		{
			lifestate = Life.Alive;
		}
		IsAlive = true;
	}

	public void SetLife(float LifeTimer)
	{
		SetAlive();
		LifeRemaining = LifeTimer;
		afterlifeeffect = AfterLifeAction.None;
	}

	public void SetDeathAnimation(Rectangle BaseRect, int Frames, float MinFrameRate, float MaxFrameRate, Random Rnd)
	{
		SetAlive();
		afterlifeeffect = AfterLifeAction.playanimation;
		DeathAnimFrameRate = Rnd.Next((int)(MinFrameRate * 1000f), (int)(MaxFrameRate * 1000f));
		DeathAnimFrameRate *= 0.001f;
		DeathAnimFrames = Frames;
	}

	public void SetDeath(float _FadeOutTimeAFterLife, float _ScaleToZeroTimer)
	{
		Targetscale = scale;
		DeathAlphaTime = _FadeOutTimeAFterLife;
		DeathScaletime = _ScaleToZeroTimer;
		DeathScaleTimer = DeathScaletime;
	}
}
