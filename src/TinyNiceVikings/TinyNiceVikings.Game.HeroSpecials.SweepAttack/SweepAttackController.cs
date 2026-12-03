using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Game.Camera;
using TinyNiceVikings.Game.EnemyAttacks;
using TinyNiceVikings.Game.GameBoat;
using TinyNiceVikings.Game.PlayerProjectileSystem;
using TinyNiceVikings.HeroInfo;

namespace TinyNiceVikings.Game.HeroSpecials.SweepAttack;

internal class SweepAttackController
{
	private SweepObject sweepobject;

	private Vector2 LocationInWorldSpace;

	private Vector2 WorldPositionLastFrame;

	private HeroSpacial_AttackData heroattackdata;

	public bool Active;

	private bool UseAutoFire;

	private AutoFireSpecial autofirespecial;

	private Vector2 FireOrigin;

	private float HoldXPos;

	private bool WillHold;

	private bool IsHolding;

	private float HoldTime;

	private float DecelerationMultiplier;

	private float Damage;

	public SweepAttackController(HEROSKILL heroskill, int PowerLevel, RevisedCameraManager revisedcameramanager)
	{
		TryToActivate(heroskill, PowerLevel, revisedcameramanager);
	}

	public bool TryToActivate(HEROSKILL heroskill, int PowerLevel, RevisedCameraManager revisedcameramanager)
	{
		bool result = false;
		if (!Active)
		{
			Active = true;
			result = true;
			heroattackdata = SweepAttackData.GetHeroSkillAttackData(heroskill, PowerLevel);
			heroattackdata.Setup(PowerLevel);
			sweepobject = new SweepObject(heroskill, PowerLevel);
			if (heroattackdata.AutoFire)
			{
				autofirespecial = new AutoFireSpecial(heroattackdata.AutoFireRate, heroattackdata.Ammo);
			}
			UseAutoFire = heroattackdata.AutoFire;
			FireOrigin = heroattackdata.FireOrigin;
			LocationInWorldSpace = new Vector2(Sengine.WorldOriginandScale.X - 512f / Sengine.WorldOriginandScale.Z, 0f);
			WorldPositionLastFrame = new Vector2(Sengine.WorldOriginandScale.X, Sengine.WorldOriginandScale.Y);
			WillHold = false;
			Damage = heroattackdata.DamagePerEnemy;
			if (heroattackdata.HoldOnScreenPreChargeTime > 0f)
			{
				HoldTime = heroattackdata.HoldOnScreenPreChargeTime;
				HoldXPos = heroattackdata.HoldXPos;
				WillHold = true;
			}
			IsHolding = false;
			revisedcameramanager.ZoomOutOfrheroSpcial();
			DecelerationMultiplier = 1f;
		}
		return result;
	}

	public void Deactivate()
	{
		Active = false;
	}

	public void UpdateSweepAttackController(float DeltaTime, ProjectileManager projectilemanager, EnemyAttackManager enemyattackmanager, ingame_BoatManager ingameboatmanager, RevisedCameraManager revisedcameramanager)
	{
		if (!Active)
		{
			return;
		}
		float num = Sengine.WorldOriginandScale.X - WorldPositionLastFrame.X;
		num += num;
		bool flag = true;
		if (IsHolding)
		{
			Vector2 vector = RenderMath.TranslateScreenSpaceToWorldSpace(new Vector2(HoldXPos, 0f));
			LocationInWorldSpace.X = vector.X;
			flag = false;
			HoldTime -= DeltaTime;
			if (HoldTime < 0f)
			{
				DecelerationMultiplier = 0.2f;
				IsHolding = false;
				WillHold = false;
				flag = true;
				if (heroattackdata.WillOnlyAttackDuringHold && UseAutoFire)
				{
					autofirespecial.AmmoCount = 0;
				}
			}
		}
		if (flag)
		{
			if (DecelerationMultiplier < 1f)
			{
				DecelerationMultiplier += DeltaTime * 2f;
				if (DecelerationMultiplier > 1f)
				{
					DecelerationMultiplier = 1f;
				}
			}
			LocationInWorldSpace.X += DeltaTime * heroattackdata.Speed * DecelerationMultiplier;
			if (WillHold && RenderMath.TranslateWorldSpaceToScreenSpace(LocationInWorldSpace).X >= HoldXPos)
			{
				IsHolding = true;
			}
		}
		WorldPositionLastFrame = new Vector2(Sengine.WorldOriginandScale.X, Sengine.WorldOriginandScale.Y);
		if (sweepobject.UpdateSweepObject(LocationInWorldSpace, DeltaTime))
		{
			Active = false;
			revisedcameramanager.CancelZoomOutOfrheroSpcial();
		}
		if (UseAutoFire && autofirespecial.UpdateAutoFireSpecial(DeltaTime, LocationInWorldSpace + FireOrigin, projectilemanager, enemyattackmanager, ingameboatmanager.ingameboatpositioncontroller.velocity, -200f + FireOrigin.Y, 0f - FireOrigin.Y + 10f, Damage) && RenderMath.TranslateWorldSpaceToScreenSpace(LocationInWorldSpace + FireOrigin).X > 1000f)
		{
			UseAutoFire = false;
		}
	}

	public void DrawSweepAttackController(SpriteBatch pointspritebatch)
	{
		if (Active)
		{
			sweepobject.DrawSweepObject(pointspritebatch);
		}
	}

	public void PostDrawSweepAttackController(SpriteBatch pointspritebatch)
	{
		if (Active)
		{
			sweepobject.PostDrawSweepObject(pointspritebatch);
		}
	}
}
