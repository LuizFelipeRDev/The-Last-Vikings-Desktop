using System;
using Microsoft.Xna.Framework;

namespace SEngine;

public class AnimatedGameObject : GameObject
{
	public bool IsAnimating;

	public float AnimationFrameRate;

	private float CurrentAnimationFrameTime;

	private int MaxFrames;

	public int Frame;

	public Rectangle OriginalAnimationRootRectangle;

	public bool PingPong;

	private int FrameIncrementor;

	public bool UseCustomRectangleList;

	public bool UseCustomRectangleAutoSetDrawOriginToCentre;

	private Rectangle[] AnimationRectangleList;

	public bool PlayOnlyOnce;

	private int AddSpaceBetweenFrames;

	public bool AnimationFinished;

	public bool FramesAreOnMultipleRows;

	public int NumerOfFramesOnFirstRow;

	public AnimatedGameObject()
	{
		IsAnimating = true;
		AddSpaceBetweenFrames = 1;
	}

	public void SetToHardTileWithNoSpace()
	{
		AddSpaceBetweenFrames = 0;
	}

	public void SetBackwards(bool ForceToLastFrame = true)
	{
		FrameIncrementor = -1;
		if (ForceToLastFrame)
		{
			Frame = MaxFrames - 1;
			SetAnimationDrawRectangle();
		}
	}

	public void SetUpSimpleSnimation(int Frames, float FrameRate, Random rnd)
	{
		IsAnimating = true;
		SetUpAnimation(DrawRect, Frames, StartOnRandomFrame: false, FrameRate, FrameRate, rnd);
	}

	public void SetUpSimpleAnimation(int Frames, float FrameRate, int FrameInc = 1)
	{
		AnimationFinished = false;
		FrameIncrementor = FrameInc;
		IsAnimating = true;
		SetUpAnimation(DrawRect, Frames, StartOnRandomFrame: false, FrameRate, FrameRate, Game1.Rnd);
	}

	public void SetUpAnimation(Rectangle RootAnimationRectangle, int FramesInAnimation, bool StartOnRandomFrame, float FrameRateMin_deltaTime, float FrameRateMax_DeltaTime, Random Rnd, bool _FramesAreOnMultipleRows = false, int _NumerOfFramesOnFirstRow = 0)
	{
		FramesAreOnMultipleRows = _FramesAreOnMultipleRows;
		NumerOfFramesOnFirstRow = _NumerOfFramesOnFirstRow;
		if (IsAnimating)
		{
			CurrentAnimationFrameTime = 0f;
			PingPong = false;
			FrameIncrementor = 1;
			OriginalAnimationRootRectangle = RootAnimationRectangle;
			MaxFrames = FramesInAnimation;
			if (StartOnRandomFrame)
			{
				Frame = Rnd.Next(0, MaxFrames);
			}
			else
			{
				Frame = 0;
			}
			if (FrameRateMin_deltaTime != FrameRateMax_DeltaTime)
			{
				int minValue = (int)(FrameRateMin_deltaTime * 100f);
				int maxValue = (int)(FrameRateMax_DeltaTime * 100f);
				AnimationFrameRate = Rnd.Next(minValue, maxValue);
				AnimationFrameRate *= 0.01f;
			}
			else
			{
				AnimationFrameRate = FrameRateMin_deltaTime;
			}
			SetAnimationDrawRectangle();
		}
	}

	public int GetMaxFrames()
	{
		return MaxFrames;
	}

	public void SetMaxFrames(int _MaxFrames)
	{
		MaxFrames = _MaxFrames;
	}

	public void ForceToFrame(int _Frame)
	{
		Frame = _Frame;
		CurrentAnimationFrameTime = 0f;
		SetAnimationDrawRectangle();
	}

	public Rectangle GetBaseAnimationRectangle()
	{
		return OriginalAnimationRootRectangle;
	}

	public void SetBaseRectangle(Rectangle newRectangle)
	{
		OriginalAnimationRootRectangle = newRectangle;
	}

	public void SetPingPong()
	{
		PingPong = true;
	}

	public void ForceSTopAndResetToFrameZero()
	{
		IsAnimating = false;
		Frame = 0;
		SetAnimationDrawRectangle();
	}

	public void SetToUseCustomRectangles(Rectangle[] frames, bool _UseCustomRectangleAutoSetDrawOriginToCentre = false)
	{
		UseCustomRectangleList = true;
		UseCustomRectangleAutoSetDrawOriginToCentre = _UseCustomRectangleAutoSetDrawOriginToCentre;
		AnimationRectangleList = new Rectangle[frames.Length];
		for (int i = 0; i < AnimationRectangleList.Length; i++)
		{
			AnimationRectangleList[i] = frames[i];
		}
	}

	public bool UpdateAnimation(float SimulationTime)
	{
		bool result = false;
		if (IsAnimating)
		{
			CurrentAnimationFrameTime += SimulationTime;
			if (CurrentAnimationFrameTime > AnimationFrameRate)
			{
				Frame += FrameIncrementor;
				if (PingPong)
				{
					if (Frame > MaxFrames)
					{
						Frame -= 2;
						FrameIncrementor = -1;
					}
					else if (Frame < 0)
					{
						if (PlayOnlyOnce)
						{
							Frame = 0;
						}
						else
						{
							Frame = 1;
							FrameIncrementor = 1;
						}
					}
				}
				else if (Frame >= MaxFrames || (FrameIncrementor < 0 && Frame < 0))
				{
					if (PlayOnlyOnce)
					{
						Frame = MaxFrames - 1;
						if (FrameIncrementor < 0)
						{
							Frame = 0;
						}
						SetAnimationDrawRectangle();
						Frame = MaxFrames;
						result = true;
						AnimationFinished = true;
						return result;
					}
					if (FrameIncrementor < 0)
					{
						Frame = MaxFrames - 1;
					}
					else
					{
						Frame = 0;
					}
					result = true;
				}
				SetAnimationDrawRectangle();
				CurrentAnimationFrameTime -= AnimationFrameRate;
				if (CurrentAnimationFrameTime > AnimationFrameRate)
				{
					CurrentAnimationFrameTime = 0f;
				}
			}
		}
		return result;
	}

	public void SetAnimationDrawRectangle()
	{
		if (UseCustomRectangleList)
		{
			DrawRect = AnimationRectangleList[Frame];
			if (UseCustomRectangleAutoSetDrawOriginToCentre)
			{
				SetDrawOriginToCentre();
			}
		}
		else if (FramesAreOnMultipleRows && Frame >= NumerOfFramesOnFirstRow)
		{
			int num = Frame % NumerOfFramesOnFirstRow;
			int num2 = Frame / NumerOfFramesOnFirstRow;
			DrawRect = new Rectangle(OriginalAnimationRootRectangle.Left + Frame % NumerOfFramesOnFirstRow * (OriginalAnimationRootRectangle.Width + AddSpaceBetweenFrames), OriginalAnimationRootRectangle.Top + num2 * (OriginalAnimationRootRectangle.Height + AddSpaceBetweenFrames), OriginalAnimationRootRectangle.Width, OriginalAnimationRootRectangle.Height);
		}
		else
		{
			DrawRect = new Rectangle(OriginalAnimationRootRectangle.Left + Frame * (OriginalAnimationRootRectangle.Width + AddSpaceBetweenFrames), OriginalAnimationRootRectangle.Top, OriginalAnimationRootRectangle.Width, OriginalAnimationRootRectangle.Height);
		}
	}
}
