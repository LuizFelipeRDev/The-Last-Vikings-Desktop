using Microsoft.Xna.Framework;

namespace TinyNiceVikings.LandBattles.SpecialAttack.AttackRender.CoreEmitterPositionManager;

internal class CorePositionInfo
{
	public CorePatterDescriber corebehaviour;

	public Vector2 vlocation;

	public float XOScillatorSpeedMin;

	public float XOscillatorSpeedMax;

	public float YOScillatorSpeedMin;

	public float YOscillatorSpeedMax;

	public float OscillatorSpeedAccelerator;

	public float XOScillatorScaleMin;

	public float XOScillatorScaleMax;

	public float YOScillatorScaleMin;

	public float YOScillatorScaleMax;

	public float YOScillatorAccelerator;

	public bool HasOscillator;

	public bool DrawObject;

	public AttackParticle attackparticle;

	public CorePositionInfo(CorePatterDescriber _corebehaviour, Vector2 CoreLocation)
	{
		DrawObject = false;
		corebehaviour = _corebehaviour;
		vlocation = CoreLocation;
	}

	public void SetUpSetOsicllator(float _XOScillatorSpeedMin, float _XOscillatorSpeedMax, float _YOscillatorSpeedMin, float _YOscillatorSpeedMax, float _OscillatorSpeedAccelerator, float _XOScillatorScaleMin, float _XOScillatorScaleMax, float _YOScillatorScaleMin, float _YOScillatorScaleMax, float _YOScillatorAccelerator)
	{
		HasOscillator = true;
		XOScillatorSpeedMin = _XOScillatorSpeedMin;
		XOscillatorSpeedMax = _XOscillatorSpeedMax;
		YOScillatorSpeedMin = _YOscillatorSpeedMin;
		YOscillatorSpeedMax = _YOscillatorSpeedMax;
		OscillatorSpeedAccelerator = _OscillatorSpeedAccelerator;
		XOScillatorScaleMin = _XOScillatorScaleMin;
		XOScillatorScaleMax = _XOScillatorScaleMax;
		YOScillatorScaleMin = _YOScillatorScaleMin;
		YOScillatorScaleMax = _YOScillatorScaleMax;
		YOScillatorAccelerator = _YOScillatorAccelerator;
	}

	public void SetUpDrawableCore(AttackParticle _attackparticle)
	{
		DrawObject = true;
		attackparticle = _attackparticle;
	}
}
