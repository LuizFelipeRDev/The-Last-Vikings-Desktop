using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Objects;
using TinyNiceVikings.LandBattles.SpecialAttack.AttackRender.PatternController;

namespace TinyNiceVikings.LandBattles.SpecialAttack.AttackRender.CoreEmitterPositionManager;

internal class CorePositionObject : AnimatedGameObject
{
	private bool UsingOscilator;

	private Vector2 Location;

	private DualSinOscillator Oscilator;

	private Pattern_Base paternbase;

	public bool IsActive;

	private PatternManager patternmanagertouseReference;

	private AttackParticle attackparticle;

	private bool WillDraw;

	public void Activate(PatternManager _patternmanagertouse, CorePositionInfo corePositioninfo, Random Rnd)
	{
		patternmanagertouseReference = _patternmanagertouse;
		IsActive = true;
		UsingOscilator = corePositioninfo.HasOscillator;
		if (corePositioninfo.DrawObject)
		{
			WillDraw = true;
			attackparticle = corePositioninfo.attackparticle;
		}
		if (UsingOscilator)
		{
			Oscilator = new DualSinOscillator(MathStuff.getRandomFloat(corePositioninfo.XOScillatorSpeedMin, corePositioninfo.XOscillatorSpeedMax, Rnd), MathStuff.getRandomFloat(corePositioninfo.YOScillatorSpeedMin, corePositioninfo.YOscillatorSpeedMax, Rnd), MathStuff.getRandomFloat(corePositioninfo.XOScillatorScaleMin, corePositioninfo.XOScillatorScaleMax, Rnd), MathStuff.getRandomFloat(corePositioninfo.YOScillatorScaleMin, corePositioninfo.YOScillatorScaleMax, Rnd));
		}
		if (corePositioninfo.DrawObject)
		{
		}
		Location = corePositioninfo.vlocation;
	}

	public void UpdateCorePositionObject(float DeltaTime, ref bool _IsActive)
	{
		if (!patternmanagertouseReference.IsActive)
		{
			IsActive = false;
		}
		else if (UsingOscilator)
		{
			Oscilator.UpdateDualSinOscillator(DeltaTime);
		}
		if (WillDraw)
		{
			attackparticle.UpdateAttackParticle(DeltaTime, ref _IsActive);
		}
	}

	public void DrawCorePositionObject(SpriteBatch pointspritebatch)
	{
		if (WillDraw)
		{
			attackparticle.DrawParticle(pointspritebatch, GetLocation());
		}
	}

	public Vector2 GetLocation()
	{
		if (UsingOscilator)
		{
			return Location + Oscilator.CurrentOffset;
		}
		return Location;
	}
}
