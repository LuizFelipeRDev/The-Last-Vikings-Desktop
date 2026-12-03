using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Lerp;
using TinyNiceVikings.GenericUI.HeroSouls;

namespace TinyNiceVikings.GenericUI.UIData;

internal class HeroSoulSpinner
{
	private List<HeroSoulObject> herosouls;

	private RadialSprialController radialcontroller;

	private float Radius;

	private HeroSoulObject centerobject;

	private PopLerper poper;

	private float Timer;

	private bool PopIsActive;

	private bool TransitionStarted;

	private float RadiuaRecuctionSPeed;

	private float SpinSpeedMult;

	private float CentreScale;

	private float MinRadius;

	private float TGTTime;

	public HeroSoulSpinner(int NumberOfStones, bool IsSmallFastVersionForGacha = false)
	{
		herosouls = new List<HeroSoulObject>();
		radialcontroller = new RadialSprialController();
		int num = NumberOfStones / 20;
		if (num > 10)
		{
			num = 10;
		}
		if (num == 0)
		{
			num = 1;
		}
		Radius = 150f;
		RadiuaRecuctionSPeed = 40f;
		SpinSpeedMult = 10f;
		CentreScale = 8f;
		MinRadius = 50f;
		TGTTime = 1.5f;
		if (IsSmallFastVersionForGacha)
		{
			TGTTime = 0.5f;
			MinRadius = 25f;
			Radius = 120f;
			RadiuaRecuctionSPeed = 120f;
			SpinSpeedMult = 35f;
			CentreScale = 4f;
		}
		radialcontroller.CreateEvenlySpacedRadialController(num, Vector2.Zero, 2f, Radius);
		for (int i = 0; i < num; i++)
		{
			HeroSoulObject heroSoulObject = new HeroSoulObject(IsSmallStone: true);
			heroSoulObject.SetAlpha(AlphaTargetOnly: false, 0.4f, 0f, 1f);
			herosouls.Add(heroSoulObject);
		}
		centerobject = new HeroSoulObject(IsSmallStone: false);
		poper = new PopLerper();
		PopIsActive = false;
		TransitionStarted = false;
	}

	public void StartTransition()
	{
		TransitionStarted = true;
	}

	public bool UpdateHeroSoulSpinner(float DeltaTime)
	{
		bool result = false;
		if (TransitionStarted)
		{
			Timer += DeltaTime;
			if (Timer > TGTTime)
			{
				if (!PopIsActive)
				{
					PopIsActive = true;
					result = true;
				}
				poper.OnUpdate(DeltaTime);
			}
			for (int i = 0; i < herosouls.Count; i++)
			{
				herosouls[i].UpdateHeroSoulObject(DeltaTime);
			}
			Radius -= DeltaTime * RadiuaRecuctionSPeed;
			if (Radius < MinRadius)
			{
				Radius = MinRadius;
			}
			if (Radius > 0f)
			{
				radialcontroller.SetNewRadius(Radius, 100f);
			}
			float rotationSpeed = radialcontroller.GetRotationSpeed();
			rotationSpeed += DeltaTime * SpinSpeedMult * 0.4f;
			if (rotationSpeed > 8f)
			{
				rotationSpeed = 8f;
			}
			radialcontroller.SetNewSpeed(rotationSpeed, -1f);
		}
		radialcontroller.UpdateRadialController(DeltaTime);
		return result;
	}

	public void DrawHeroSoulSpinner(SpriteBatch pointspritebatch, Vector2 Position)
	{
		for (int i = 0; i < herosouls.Count; i++)
		{
			herosouls[i].DrawHeroSoulObject(pointspritebatch, Position + radialcontroller.RadialObjects[i].vLocation);
		}
		if (PopIsActive)
		{
			centerobject.scale = poper.CurrentValue * CentreScale;
			centerobject.DrawHeroSoulObject(pointspritebatch, Position);
		}
	}
}
