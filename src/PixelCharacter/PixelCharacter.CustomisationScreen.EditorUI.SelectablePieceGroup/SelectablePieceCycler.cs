using System;
using Microsoft.Xna.Framework;
using SEngine;

namespace PixelCharacter.CustomisationScreen.EditorUI.SelectablePieceGroup;

internal class SelectablePieceCycler
{
	public delegate void OnReachedTappedPreviousLocation();

	public delegate void OnReachedTappedNextLocation();

	private LerpHandler_Vector2 v2Lerper;

	private float objectWidth;

	private float objectHeight;

	private int objectPageNumber;

	private int maxPageNumbers;

	private int minPageNumbers;

	public int currentPageNumber;

	private bool crossedWrapAroundThreshold;

	private bool allowWrapAround;

	private Vector2 centralPageLocation;

	private Vector2 nextPageTargetLocation;

	private Vector2 previousPageTargetLocation;

	public float lerpSpeed;

	private int lerpDirection;

	public bool isObjectOffscreen;

	private OnReachedTappedNextLocation OnReachedNextLocationCallback;

	private OnReachedTappedPreviousLocation OnReachedPrevLocationCallback;

	public int MaxPageNumbers => maxPageNumbers;

	public int CurrentPageNumber
	{
		get
		{
			return currentPageNumber;
		}
		set
		{
			currentPageNumber = value;
		}
	}

	public bool AllowWrapAround
	{
		get
		{
			return allowWrapAround;
		}
		set
		{
			allowWrapAround = value;
		}
	}

	public Vector2 CentralLocation => centralPageLocation;

	public Vector2 NextLocation
	{
		get
		{
			return nextPageTargetLocation;
		}
		set
		{
			nextPageTargetLocation = value;
		}
	}

	public Vector2 PrevLocation => previousPageTargetLocation;

	public SelectablePieceCycler(float _objectWidth, float _objectHeight, bool _allowWrapAround, float _lerpSpeed, int _maxPageNumbers)
	{
		v2Lerper = new LerpHandler_Vector2();
		objectWidth = _objectWidth;
		objectHeight = _objectHeight;
		currentPageNumber = 0;
		allowWrapAround = _allowWrapAround;
		lerpSpeed = _lerpSpeed;
		lerpDirection = -1;
		maxPageNumbers = _maxPageNumbers;
		minPageNumbers = 0;
	}

	public void SetStartingPageNumber(int newStartingPage)
	{
		currentPageNumber = newStartingPage;
	}

	public virtual void SetTargetLocations(Vector2 _centralTargetLocation, Vector2 _targetLocationIfIPressNext, Vector2 _targetLocationIfIPressPrevious)
	{
		centralPageLocation = _centralTargetLocation;
		nextPageTargetLocation = _targetLocationIfIPressNext;
		previousPageTargetLocation = _targetLocationIfIPressPrevious;
		v2Lerper.Value = centralPageLocation;
		v2Lerper.TargetValue = centralPageLocation;
	}

	public void DoForwardCycleToTargetLocation()
	{
		Logger.Print("DONE CYCLE");
		v2Lerper.SetLerp(SetStartingSize: true, v2Lerper.Value, nextPageTargetLocation, lerpSpeed);
		objectPageNumber = currentPageNumber;
		lerpDirection = 0;
	}

	public void DoBackwardCycleToTargetLocation()
	{
		Logger.Print("CYCLE BACK");
		v2Lerper.SetLerp(SetStartingSize: true, v2Lerper.Value, previousPageTargetLocation, lerpSpeed);
		objectPageNumber = currentPageNumber;
		lerpDirection = 1;
	}

	public void DoCustomForwardCycle(Vector2 _location, Vector2 startLocation, bool useCustomStartLocation, bool useCentreOfScreen, float _lerpSpeedOverride)
	{
		if (useCentreOfScreen)
		{
			v2Lerper.SetLerp(SetStartingSize: true, centralPageLocation, _location, _lerpSpeedOverride);
		}
		else if (useCustomStartLocation)
		{
			v2Lerper.SetLerp(SetStartingSize: true, startLocation, _location, _lerpSpeedOverride);
		}
		else
		{
			v2Lerper.SetLerp(SetStartingSize: true, v2Lerper.Value, _location, _lerpSpeedOverride);
		}
	}

	public void DoCycleToCentre(float lerpSpeedOverride)
	{
		v2Lerper.SetLerp(SetStartingSize: true, v2Lerper.Value, centralPageLocation, lerpSpeedOverride);
		if (lerpDirection == 0)
		{
			lerpDirection = 1;
		}
		else if (lerpDirection == 1)
		{
			lerpDirection = 0;
		}
	}

	public void AttachListeners(OnReachedTappedNextLocation onTapNextCallback, OnReachedTappedPreviousLocation onTapPrevCallback)
	{
		if (onTapNextCallback != null)
		{
			OnReachedNextLocationCallback = (OnReachedTappedNextLocation)Delegate.Combine(OnReachedNextLocationCallback, onTapNextCallback);
		}
		if (onTapPrevCallback != null)
		{
			OnReachedPrevLocationCallback = (OnReachedTappedPreviousLocation)Delegate.Combine(OnReachedPrevLocationCallback, onTapPrevCallback);
		}
	}

	private void UpdateScreenBoundsCheck(float DeltaTime)
	{
		int num = -1;
		int num2 = -1;
		isObjectOffscreen = false;
		num = ((v2Lerper.Value.X - objectWidth / 2f > Sengine.ReferenceScreenRes.X) ? 1 : ((!(v2Lerper.Value.X + objectWidth / 2f < 0f)) ? (-1) : 0));
		num2 = ((!(v2Lerper.Value.Y + objectHeight / 2f < 0f)) ? ((v2Lerper.Value.Y - objectHeight / 2f > Sengine.ReferenceScreenRes.Y) ? 1 : (-1)) : 0);
		if (num == -1 && num2 == -1)
		{
			return;
		}
		isObjectOffscreen = true;
		if (!(v2Lerper.Value == v2Lerper.TargetValue))
		{
			return;
		}
		if (lerpDirection == 0)
		{
			v2Lerper.Value = previousPageTargetLocation;
			v2Lerper.TargetValue = previousPageTargetLocation;
			v2Lerper.SetLerp(SetStartingSize: true, v2Lerper.Value, centralPageLocation, lerpSpeed);
			if (OnReachedNextLocationCallback != null)
			{
				OnReachedNextLocationCallback();
			}
		}
		else if (lerpDirection == 1)
		{
			v2Lerper.Value = nextPageTargetLocation;
			v2Lerper.TargetValue = nextPageTargetLocation;
			v2Lerper.SetLerp(SetStartingSize: true, v2Lerper.Value, centralPageLocation, lerpSpeed);
			if (OnReachedPrevLocationCallback != null)
			{
				OnReachedPrevLocationCallback();
			}
		}
	}

	public Vector2 UpdateSelectablePieceCycler(float DeltaTime, ref int _objectPageNumber, bool _pressedNextPage, bool _pressedPreviousPage, bool _doCycleRepeat, ref bool _isCurrentlyCycling)
	{
		Vector2 vector = new Vector2(0f, 0f);
		_isCurrentlyCycling = false;
		if (_pressedNextPage)
		{
			if (_doCycleRepeat)
			{
				currentPageNumber++;
				if (currentPageNumber > maxPageNumbers - 1)
				{
					if (allowWrapAround)
					{
						currentPageNumber = minPageNumbers;
						crossedWrapAroundThreshold = true;
					}
					else
					{
						currentPageNumber = maxPageNumbers - 1;
					}
				}
			}
		}
		else if (_pressedPreviousPage && _doCycleRepeat)
		{
			currentPageNumber--;
			if (currentPageNumber < minPageNumbers)
			{
				if (allowWrapAround)
				{
					currentPageNumber = maxPageNumbers - 1;
					crossedWrapAroundThreshold = true;
				}
				else
				{
					currentPageNumber = 0;
				}
			}
		}
		if (_objectPageNumber < currentPageNumber)
		{
			if (!crossedWrapAroundThreshold)
			{
				DoForwardCycleToTargetLocation();
			}
			else
			{
				DoBackwardCycleToTargetLocation();
				crossedWrapAroundThreshold = false;
			}
			_objectPageNumber = currentPageNumber;
		}
		else if (_objectPageNumber > currentPageNumber)
		{
			if (!crossedWrapAroundThreshold)
			{
				DoBackwardCycleToTargetLocation();
			}
			else
			{
				DoForwardCycleToTargetLocation();
				crossedWrapAroundThreshold = false;
			}
			_objectPageNumber = currentPageNumber;
		}
		if (v2Lerper.Value != v2Lerper.TargetValue)
		{
			_isCurrentlyCycling = true;
		}
		v2Lerper.UpdateLerpHandler(DeltaTime);
		UpdateScreenBoundsCheck(DeltaTime);
		return v2Lerper.Value;
	}
}
