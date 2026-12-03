using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter;

namespace TinyNiceVikings;

internal class CharacterRunThenJumpController
{
	internal delegate void OnReachedEndTarget();

	private enum RunAndJumpState
	{
		RUNNING,
		JUMPING,
		NONE
	}

	public Character _charcter_ref;

	private Random _rndRef;

	private float _runSpeed;

	private float _horizontalSpeedWhileInAir;

	private float _maxJumpHeightRelativeToCharacter;

	private float _xJumpTakeOffPointVariance;

	private float _jumpHeightVariance;

	private Vector2 _landPoint;

	private Vector2 _takeOffPoint;

	private Vector2 _targetRunPoint;

	private RunAndJumpState _state;

	private float _takeOffToLandingDistance;

	private float _curveMidPoint;

	private bool _hasLanded;

	private bool _hasReachedTarget;

	private bool _hasHitPeak;

	private bool yCheck = true;

	private bool xCheck = true;

	private bool _doRunBeforeJump = true;

	private bool _isTargetToLeft = false;

	private bool _isTargetToRight = false;

	private OnReachedEndTarget _OnRunThenJumpCompleteCallback;

	private OnReachedEndTarget _OnJumpThenRunCompleteCallback;

	private Texture2D DrawTexture;

	public Vector2 characterLocation
	{
		get
		{
			return _charcter_ref.vLocation;
		}
		set
		{
			_charcter_ref.vLocation = value;
		}
	}

	public Vector2 characterTargetLocation
	{
		get
		{
			return _charcter_ref.TargetLocation;
		}
		set
		{
			_charcter_ref.TargetLocation = value;
		}
	}

	public CharacterRunThenJumpController(Character character, Texture2D texturetodrawwith)
	{
		DrawTexture = texturetodrawwith;
		if (DrawTexture == null)
		{
			DrawTexture = AssetContainer.PeopleSheet;
		}
		_charcter_ref = character;
		_runSpeed = _charcter_ref.WalkSpeed;
		_horizontalSpeedWhileInAir = _charcter_ref.WalkSpeed;
		_state = RunAndJumpState.NONE;
		_hasReachedTarget = false;
	}

	public void SetRunSpeed(float runSpeed)
	{
		_runSpeed = runSpeed;
		_horizontalSpeedWhileInAir = _runSpeed;
	}

	public void SetHorizontalSpeedWhileJumping(float horizontalSpeed)
	{
		_horizontalSpeedWhileInAir = horizontalSpeed;
	}

	private float GetYPointOnParabolicCurve(float currentXPosition, float xStartPoint, float yMax)
	{
		float num = (0f - yMax) / (xStartPoint * xStartPoint);
		return num * currentXPosition * currentXPosition + yMax;
	}

	public void DoRunThenJump(Vector2 targetLandingPoint, Vector2 jumpTakeOffPoint, float xJumpTakeOffPointVariance, float maxJumpHeightRelativeToCharacter, float jumpHeightVariance, Random rnd, OnReachedEndTarget onReachedJumpTargetCallback)
	{
		_doRunBeforeJump = true;
		_landPoint = targetLandingPoint;
		_takeOffPoint = jumpTakeOffPoint;
		_xJumpTakeOffPointVariance = xJumpTakeOffPointVariance;
		_jumpHeightVariance = jumpHeightVariance;
		_maxJumpHeightRelativeToCharacter = maxJumpHeightRelativeToCharacter;
		_rndRef = rnd;
		_OnRunThenJumpCompleteCallback = onReachedJumpTargetCallback;
		if (_xJumpTakeOffPointVariance != 0f)
		{
			CalculateTakeOffPoint();
		}
		if (jumpHeightVariance != 0f)
		{
			CalculateActualJumpHeight();
		}
		_isTargetToRight = (_isTargetToLeft = false);
		if (_landPoint.X > _charcter_ref.vLocation.X)
		{
			_isTargetToRight = true;
		}
		else
		{
			_isTargetToLeft = true;
		}
		yCheck = (xCheck = true);
		_state = RunAndJumpState.RUNNING;
		DoRun();
	}

	public void DoJumpThenRun(Vector2 jumpLandingPoint, Vector2 targetRunPoint, float xJumpLandingPointVariance, float maxJumpHeightRelativeToCharacter, float jumpHeightVariance, Random rnd, OnReachedEndTarget onReachedEndTargetCallback)
	{
		_rndRef = rnd;
		_doRunBeforeJump = false;
		_landPoint = jumpLandingPoint;
		if (xJumpLandingPointVariance != 0f)
		{
			CalculateLandingPoint(xJumpLandingPointVariance);
		}
		_takeOffPoint = _charcter_ref.vLocation;
		_maxJumpHeightRelativeToCharacter = maxJumpHeightRelativeToCharacter;
		_jumpHeightVariance = jumpHeightVariance;
		if (jumpHeightVariance != 0f)
		{
			CalculateActualJumpHeight();
		}
		_isTargetToRight = (_isTargetToLeft = false);
		if (_landPoint.X > _charcter_ref.vLocation.X)
		{
			_isTargetToRight = true;
		}
		else
		{
			_isTargetToLeft = true;
		}
		_OnJumpThenRunCompleteCallback = onReachedEndTargetCallback;
		xCheck = false;
		_state = RunAndJumpState.JUMPING;
		_targetRunPoint = targetRunPoint;
		_charcter_ref.TargetLocation = _landPoint;
		DoJumpBeforeRun();
	}

	private void CalculateLandingPoint(float xJumpLandingPointVariance)
	{
		int num = _rndRef.Next(-(int)xJumpLandingPointVariance, (int)xJumpLandingPointVariance);
		_landPoint.X += num;
	}

	private void CalculateTakeOffPoint()
	{
		int num = _rndRef.Next(-(int)_xJumpTakeOffPointVariance, (int)_xJumpTakeOffPointVariance);
		_takeOffPoint.X += num;
	}

	private void CalculateActualJumpHeight()
	{
		float num = _rndRef.Next(-(int)_jumpHeightVariance, (int)_jumpHeightVariance);
		_maxJumpHeightRelativeToCharacter += num;
	}

	private void DoRun()
	{
		_state = RunAndJumpState.RUNNING;
		_charcter_ref.WalkSpeed = _runSpeed;
		_charcter_ref.TargetLocation = _takeOffPoint;
	}

	private void DoJump()
	{
		_state = RunAndJumpState.JUMPING;
		_charcter_ref.TargetLocation = _landPoint;
		_charcter_ref.WalkSpeed = _horizontalSpeedWhileInAir;
		_hasLanded = false;
		_hasHitPeak = false;
		_takeOffToLandingDistance = _landPoint.X - _takeOffPoint.X;
		_curveMidPoint = _takeOffPoint.X + _takeOffToLandingDistance * 0.5f;
	}

	private void DoJumpBeforeRun()
	{
		_state = RunAndJumpState.JUMPING;
		_charcter_ref.WalkSpeed = _horizontalSpeedWhileInAir;
		_hasLanded = false;
		_takeOffToLandingDistance = _landPoint.X - _takeOffPoint.X;
		_curveMidPoint = _takeOffPoint.X + _takeOffToLandingDistance * 0.5f;
	}

	public void UpdateWithNewLandingXPosition(float newXPosition)
	{
		_landPoint.X = newXPosition;
	}

	private void UpdateJumpTrajectory(float deltaTime)
	{
		float num = _charcter_ref.vLocation.X - _curveMidPoint;
		float yPointOnParabolicCurve = GetYPointOnParabolicCurve(num, _takeOffPoint.X - _curveMidPoint, _maxJumpHeightRelativeToCharacter);
		if (yPointOnParabolicCurve >= _maxJumpHeightRelativeToCharacter - 2f || (_isTargetToRight && num >= 0f) || (_isTargetToLeft && num <= 0f))
		{
			_hasHitPeak = true;
		}
		_charcter_ref.vLocation.Y = (_charcter_ref.TargetLocation.Y = _takeOffPoint.Y - yPointOnParabolicCurve);
		if (_doRunBeforeJump)
		{
			UpdateJumpAfterRun();
		}
		else
		{
			UpdateJumpBeforeRun();
		}
	}

	private void UpdateJumpBeforeRun()
	{
		if (_hasHitPeak && (_charcter_ref.vLocation.Y >= _landPoint.Y || _charcter_ref.vLocation.X >= _landPoint.X))
		{
			_charcter_ref.vLocation.Y = (_charcter_ref.TargetLocation.Y = _landPoint.Y);
			_charcter_ref.TargetLocation.X = _targetRunPoint.X;
			_charcter_ref.WalkSpeed = _runSpeed;
			_state = RunAndJumpState.RUNNING;
			_hasHitPeak = false;
			_hasLanded = true;
		}
	}

	private void UpdateJumpAfterRun()
	{
		if (_hasHitPeak && ((yCheck && _charcter_ref.vLocation.Y >= _landPoint.Y) || (xCheck && ((_isTargetToRight && _charcter_ref.vLocation.X >= _landPoint.X) || (_isTargetToLeft && _charcter_ref.vLocation.X <= _landPoint.X)))))
		{
			_charcter_ref.vLocation.Y = (_charcter_ref.TargetLocation.Y = _landPoint.Y);
			_charcter_ref.TargetLocation.X = _charcter_ref.vLocation.X;
			_state = RunAndJumpState.NONE;
			_hasHitPeak = false;
			_hasLanded = true;
			_OnRunThenJumpCompleteCallback?.Invoke();
			_OnRunThenJumpCompleteCallback = null;
		}
	}

	public bool UpdateRunAndJumpController(float deltaTime)
	{
		_charcter_ref.UpdateCharacter(deltaTime);
		if (_doRunBeforeJump)
		{
			if (_state == RunAndJumpState.JUMPING)
			{
				UpdateJumpTrajectory(deltaTime);
			}
			else if (_state == RunAndJumpState.RUNNING && _charcter_ref.vLocation == _charcter_ref.TargetLocation)
			{
				DoJump();
			}
		}
		else if (!_hasReachedTarget && _state == RunAndJumpState.RUNNING && _charcter_ref.vLocation == _charcter_ref.TargetLocation)
		{
			_hasReachedTarget = true;
			_OnJumpThenRunCompleteCallback?.Invoke();
			_OnJumpThenRunCompleteCallback = null;
		}
		else if (_state == RunAndJumpState.JUMPING)
		{
			UpdateJumpTrajectory(deltaTime);
		}
		return _hasLanded;
	}

	public void DrawRunAndJumpController(SpriteBatch pointspritebatch)
	{
		_charcter_ref.DrawCharacter(pointspritebatch, DrawTexture, Vector2.Zero);
	}
}
