using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace PixelCharacter.AI;

public class CharacterRunAndJumpController
{
	public delegate void OnReachedEndTarget();

	public delegate void OnCrossedXPointOnCurve();

	private enum RunAndJumpState
	{
		RUNNING,
		JUMPING,
		NONE
	}

	private Character _char;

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

	private bool _isTargetToLeft;

	private bool _isTargetToRight;

	private float _curveXPointForCallback;

	private OnReachedEndTarget _OnRunThenJumpCompleteCallback;

	private OnReachedEndTarget _OnJumpThenRunCompleteCallback;

	private OnCrossedXPointOnCurve _OnHitJumpPeakCallback;

	public Vector2 characterLocation
	{
		get
		{
			return _char.vLocation;
		}
		set
		{
			_char.vLocation = value;
		}
	}

	public Vector2 characterTargetLocation
	{
		get
		{
			return _char.TargetLocation;
		}
		set
		{
			_char.TargetLocation = value;
		}
	}

	public Vector2 characterTargetLandingPoint => _landPoint;

	public CharacterRunAndJumpController(Character character)
	{
		_char = character;
		_runSpeed = _char.WalkSpeed;
		_horizontalSpeedWhileInAir = _char.WalkSpeed;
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

	public void IWantToKnowAboutThePeakPlease(OnCrossedXPointOnCurve onReachedPeakOfJumpCallback, float factorOfCurveToListenForCross)
	{
		_OnHitJumpPeakCallback = onReachedPeakOfJumpCallback;
		_curveXPointForCallback = factorOfCurveToListenForCross;
	}

	public void DoRunThenJump(Vector2 targetLandingPoint, Vector2 jumpTakeOffPoint, float xJumpTakeOffPointVariance, float maxJumpHeightRelativeToCharacter, float jumpHeightVariance, Random rnd, OnReachedEndTarget onReachedJumpTargetCallback)
	{
		_doRunBeforeJump = true;
		_char.vLocation.Y = (_char.TargetLocation.Y = jumpTakeOffPoint.Y);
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
		if (_landPoint.X > _char.vLocation.X)
		{
			_isTargetToRight = true;
		}
		else
		{
			_isTargetToLeft = true;
		}
		yCheck = (xCheck = true);
		if (_landPoint.Y - _takeOffPoint.Y != 0f)
		{
			xCheck = false;
		}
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
		_takeOffPoint = _char.vLocation;
		_maxJumpHeightRelativeToCharacter = maxJumpHeightRelativeToCharacter;
		_jumpHeightVariance = jumpHeightVariance;
		if (jumpHeightVariance != 0f)
		{
			CalculateActualJumpHeight();
		}
		_isTargetToRight = (_isTargetToLeft = false);
		if (_landPoint.X > _char.vLocation.X)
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
		_char.TargetLocation = _landPoint;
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
		_char.WalkSpeed = _runSpeed;
		_char.TargetLocation = _takeOffPoint;
		_char.SetAllPiecesToAnimate(_Want: true);
	}

	private void DoJump()
	{
		_state = RunAndJumpState.JUMPING;
		_char.TargetLocation = _landPoint;
		_char.WalkSpeed = _horizontalSpeedWhileInAir;
		_hasLanded = false;
		_hasHitPeak = false;
		_takeOffToLandingDistance = _landPoint.X - _takeOffPoint.X;
		_curveMidPoint = _takeOffPoint.X + _takeOffToLandingDistance * 0.5f;
	}

	private void DoJumpBeforeRun()
	{
		_state = RunAndJumpState.JUMPING;
		_char.WalkSpeed = _horizontalSpeedWhileInAir;
		_hasLanded = false;
		_takeOffToLandingDistance = Math.Abs(_landPoint.X - _takeOffPoint.X);
		_curveMidPoint = _takeOffPoint.X + _takeOffToLandingDistance * 0.5f;
	}

	public void InterceptAndSetNewLandingPoint(Vector2 newLandingPoint)
	{
		float num = newLandingPoint.X - _landPoint.X;
		_char.vLocation = (_char.TargetLocation = new Vector2(_char.vLocation.X + num, _char.vLocation.Y));
		_char.TargetLocation.X = newLandingPoint.X;
		_landPoint = newLandingPoint;
		_takeOffPoint.X += num;
		_curveMidPoint = _takeOffPoint.X + _takeOffToLandingDistance * 0.5f;
	}

	private void UpdateJumpTrajectory(float deltaTime)
	{
		float num = _char.vLocation.X - _curveMidPoint;
		float yPointOnParabolicCurve = GetYPointOnParabolicCurve(num, _takeOffPoint.X - _curveMidPoint, _maxJumpHeightRelativeToCharacter);
		if (_isTargetToRight && num >= 0f - _takeOffToLandingDistance * 0.5f + _curveXPointForCallback * _takeOffToLandingDistance)
		{
			_OnHitJumpPeakCallback?.Invoke();
			_OnHitJumpPeakCallback = null;
		}
		else if (_isTargetToLeft && num <= Math.Abs(_takeOffToLandingDistance * 0.5f) - _curveXPointForCallback * Math.Abs(_takeOffToLandingDistance))
		{
			_OnHitJumpPeakCallback?.Invoke();
			_OnHitJumpPeakCallback = null;
		}
		if (yPointOnParabolicCurve >= _maxJumpHeightRelativeToCharacter - 2f || (_isTargetToRight && num >= 0f) || (_isTargetToLeft && num <= 0f))
		{
			_hasHitPeak = true;
		}
		_char.vLocation.Y = (_char.TargetLocation.Y = _takeOffPoint.Y - yPointOnParabolicCurve);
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
		if (_hasHitPeak && _char.vLocation.Y >= _landPoint.Y)
		{
			_char.vLocation.Y = (_char.TargetLocation.Y = _landPoint.Y);
			_char.TargetLocation.X = _targetRunPoint.X;
			_char.WalkSpeed = _runSpeed;
			_state = RunAndJumpState.RUNNING;
			_hasHitPeak = false;
			_hasLanded = true;
		}
	}

	private void UpdateJumpAfterRun()
	{
		if (_hasHitPeak && ((yCheck && _char.vLocation.Y >= _landPoint.Y) || (xCheck && ((_isTargetToRight && _char.vLocation.X >= _landPoint.X) || (_isTargetToLeft && _char.vLocation.X <= _landPoint.X)))))
		{
			_char.vLocation.Y = (_char.TargetLocation.Y = _landPoint.Y);
			_char.TargetLocation.X = _char.vLocation.X;
			_state = RunAndJumpState.NONE;
			_hasHitPeak = false;
			_hasLanded = true;
			_OnRunThenJumpCompleteCallback?.Invoke();
			_OnRunThenJumpCompleteCallback = null;
		}
	}

	public bool UpdateRunAndJumpController(float deltaTime)
	{
		if (_doRunBeforeJump)
		{
			if (_state == RunAndJumpState.JUMPING)
			{
				UpdateJumpTrajectory(deltaTime);
			}
			else if (_state == RunAndJumpState.RUNNING && _char.vLocation == _char.TargetLocation)
			{
				DoJump();
			}
		}
		else if (!_hasReachedTarget && _state == RunAndJumpState.RUNNING && _char.vLocation == _char.TargetLocation)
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

	public bool UpdateRunAndJumpControllerWithoutUpdatingCharacter(float deltaTime)
	{
		if (_doRunBeforeJump)
		{
			if (_state == RunAndJumpState.JUMPING)
			{
				UpdateJumpTrajectory(deltaTime);
			}
			else if (_state == RunAndJumpState.RUNNING && _char.vLocation == _char.TargetLocation)
			{
				DoJump();
			}
		}
		else if (!_hasReachedTarget && _state == RunAndJumpState.RUNNING && _char.vLocation == _char.TargetLocation)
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

	public void DrawRunAndJumpController(SpriteBatch pointspritebatch, Texture2D characterSheet)
	{
		_char.DrawCharacter(pointspritebatch, characterSheet, Vector2.Zero, _isDrawingBaseObject: false);
	}
}
