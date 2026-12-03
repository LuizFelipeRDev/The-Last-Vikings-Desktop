using Microsoft.Xna.Framework;
using SEngine;
using SEngine.Objects;

namespace TinyNiceVikings.VikingCharacters.VillagePeople.Options;

internal class OptionsLadyFlyingManager
{
	private LerpHandler_Vector2 _flyLerper;

	public VALKYRIE_FLY_STATE flyState;

	private DualSinOscillator osci;

	private float flightVariance;

	private bool isActive;

	private bool HasStartedTalking;

	public OptionsLadyFlyingManager()
	{
		_flyLerper = new LerpHandler_Vector2();
		_flyLerper.Value = (_flyLerper.TargetValue = Vector2.Zero);
		flyState = VALKYRIE_FLY_STATE.NONE;
		osci = new DualSinOscillator((float)Game1.Rnd.Next(20, 50) * 0.01f, (float)Game1.Rnd.Next(20, 50) * 0.01f);
		flightVariance = Game1.Rnd.Next(5, 10);
		HasStartedTalking = false;
		isActive = false;
	}

	public void FlyUp(Vector2 flyLocation, Vector2 currentCharacterLocation)
	{
		flyState = VALKYRIE_FLY_STATE.RISING_INTO_SKY;
		flightVariance = Game1.Rnd.Next(5, 10);
		Vector2 targetSize = flyLocation - currentCharacterLocation;
		_flyLerper.SetLerp(SetStartingSize: true, _flyLerper.Value, targetSize, (float)Game1.Rnd.Next(350, 400) * 0.002f);
		isActive = true;
	}

	public void Land()
	{
		flyState = VALKYRIE_FLY_STATE.DESCENDING;
		_flyLerper.SetLerp(SetStartingSize: true, _flyLerper.Value, Vector2.Zero, 1.4000001f);
	}

	public Vector2 UpdateFlyingManager(float deltaTime, out bool StartFlightSopeechNow)
	{
		StartFlightSopeechNow = false;
		Vector2 result = Vector2.Zero;
		if (isActive)
		{
			bool flag = _flyLerper.UpdateLerpHandler(deltaTime);
			if (flyState == VALKYRIE_FLY_STATE.RISING_INTO_SKY && !HasStartedTalking && (_flyLerper.TargetValue - _flyLerper.Value).Length() < 10f)
			{
				HasStartedTalking = true;
				StartFlightSopeechNow = true;
			}
			result = _flyLerper.Value;
			if (flyState == VALKYRIE_FLY_STATE.LANDED)
			{
				flyState = VALKYRIE_FLY_STATE.NONE;
				HasStartedTalking = false;
				isActive = false;
			}
			if (flyState == VALKYRIE_FLY_STATE.REACHED_FLY_TARGET)
			{
				flyState = VALKYRIE_FLY_STATE.HOVERING;
			}
			if (flyState == VALKYRIE_FLY_STATE.HOVERING || flyState == VALKYRIE_FLY_STATE.RISING_INTO_SKY)
			{
				osci.UpdateDualSinOscillator(deltaTime);
				result += osci.CurrentOffset * flightVariance;
			}
			if (flag)
			{
				switch (flyState)
				{
				case VALKYRIE_FLY_STATE.RISING_INTO_SKY:
					flyState = VALKYRIE_FLY_STATE.REACHED_FLY_TARGET;
					break;
				case VALKYRIE_FLY_STATE.DESCENDING:
					flyState = VALKYRIE_FLY_STATE.LANDED;
					break;
				}
			}
		}
		return result;
	}
}
