using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Input;

namespace TinyNiceVikings.Game.Swipe;

internal class SwipeBar
{
	public const float SWIPE_OFFSET = 0.5f;

	public const float SMALL_DOT_SCALE = 0.5f;

	public const float SMALL_DOT_ALPHA = 0.25f;

	public const float SWIPE_DOT_THRESHOLD = 0.35f;

	public static Vector2 RightMostPos = Vector2.Zero;

	public static float PositionalOffsetY = 0f;

	public DRAGONBOAT_SWIPE_CALLBACK SwipeCallback;

	public DRAGONBOAT_MIDSWIPE_CALLBACK MidSwipeCallback;

	public DRAGONBOAT_SWIPECOMPLETED_CALLBACK CompletedSwipeCallback;

	public DRAGONBOAT_SWIPING_CALLBACK SwipingCallback;

	public float WAVE_AMPLITUDE_MIN = 50f;

	public float WAVE_AMPLITUDE_MAX = 50f;

	public float TOTAL_HUMPS_MIN = 1f;

	public float TOTAL_HUMPS_MAX = 1f;

	public float WAVE_SPEED = 1f;

	private SwipeDot[] sdDots;

	private float fElapsed = 0f;

	public Queue<DotAnimTrail> qDotTrail;

	private Random Rnd;

	private float fCurrBeatTime = 2f;

	private GameObject goLine;

	private SwipeHand oHandSprite;

	private bool bStartAction = false;

	private bool bDrawHand = false;

	private float fSwipeStartTime;

	private float fWaveAmplitude;

	private float fWavyFactor;

	private float fPhaseShift;

	public float fAnimOffset = 0f;

	private SwipeLine oSwipeLine;

	public int DotCount => sdDots.Length;

	public SwipeBar()
	{
		MakeAndPrepareDots(12, GameplayData.ARROW_SCALE.Y, GameplayData.ARROW_SCALE.X);
		qDotTrail = new Queue<DotAnimTrail>();
		Rnd = new Random((int)DateTime.Now.Ticks & 0xFFFF);
		goLine = new GameObject();
		oHandSprite = new SwipeHand();
		oSwipeLine = new SwipeLine();
		oSwipeLine.vLocation = new Vector2(-1000f, -1000f);
		WAVE_AMPLITUDE_MIN = GameplayData.WAVE_AMPLITUDE.X;
		WAVE_AMPLITUDE_MAX = GameplayData.WAVE_AMPLITUDE.Y;
		TOTAL_HUMPS_MIN = GameplayData.HUMP_COUNT.X;
		TOTAL_HUMPS_MAX = GameplayData.HUMP_COUNT.Y;
		WAVE_SPEED = 2f;
	}

	public void GetSwipePathAtTime(float elapsed, out float posY)
	{
		float y = sdDots[0].vInitialPos.Y;
		float num = (float)Math.Sin(fPhaseShift + elapsed * fWavyFactor) * fWaveAmplitude;
		posY = y + num;
	}

	public Vector2 GetDotPosition(int index)
	{
		return sdDots[index].vLocation;
	}

	private void MakeAndPrepareDots(int count, float maxRadius, float minRadius)
	{
		float[] array = new float[count];
		for (int i = 0; i < count; i++)
		{
			array[i] = 1f / (float)count;
		}
		float num = 6f;
		float posY = 0.825f * Sengine.ReferenceScreenRes.Y;
		float num2 = Sengine.ReferenceScreenRes.X * 0.5f;
		float num3 = count - 1;
		float[] array2 = new float[count];
		for (int j = 0; j < count; j++)
		{
			array2[j] = MathHelper.Lerp(minRadius, maxRadius, (float)j / num3);
		}
		sdDots = new SwipeDot[count];
		float num4 = 0f;
		for (int k = 0; k < sdDots.Length; k++)
		{
			num4 += array2[k] * 2f + num;
		}
		num4 -= num;
		float num5 = (Sengine.ReferenceScreenRes.X - num4) * 0.5f + array2[count - 1];
		for (int num6 = count - 1; num6 >= 0; num6--)
		{
			sdDots[num6] = new SwipeDot(num5, posY, array2[num6], array[num6], 0.35f);
			sdDots[num6].fAdditionalScale = (sdDots[num6].fAdditionalTargetScale = 0.5f);
			if (num6 > 0)
			{
				num5 += num + array2[num6] + array2[num6 - 1];
			}
			if (num6 == 0)
			{
				RightMostPos = sdDots[num6].vLocation;
			}
		}
	}

	public void ShrinkAllDots()
	{
		SwipeDot.bGradable = false;
		SwipeDot[] array = sdDots;
		foreach (SwipeDot swipeDot in array)
		{
			swipeDot.fAdditionalTargetScale = 0.5f;
			swipeDot.fAdditionalTargetScaleDelay = -1f;
		}
	}

	public void ExpandAllDots()
	{
		SwipeDot.bGradable = true;
		for (int i = 0; i < sdDots.Length; i++)
		{
			sdDots[i].fAdditionalTargetScale = 1f;
		}
	}

	public void ChangePattern()
	{
		float num = 3.14159f * MathHelper.Lerp(TOTAL_HUMPS_MIN, TOTAL_HUMPS_MAX, (float)Rnd.NextDouble());
		float num2 = (float)(Rnd.NextDouble() * 2.0 * Math.PI);
		float num3 = 0.5f * fCurrBeatTime;
		float num4 = fCurrBeatTime;
		fSwipeStartTime = num3;
		fWaveAmplitude = MathHelper.Lerp(WAVE_AMPLITUDE_MIN, WAVE_AMPLITUDE_MAX, (float)Rnd.NextDouble());
		fWavyFactor = num;
		fPhaseShift = num2;
		int num5 = sdDots.Length;
		float x = sdDots[0].vLocation.X;
		float x2 = sdDots[num5 - 1].vLocation.X;
		float num6 = x2 - x;
		for (int i = 0; i < num5; i++)
		{
			float num7 = (sdDots[i].vLocation.X - x) / num6;
			sdDots[i].fPhaseAngle = num3 + num7 * (num4 - num3);
			GetSwipePathAtTime(sdDots[i].fPhaseAngle, out sdDots[i].fTargetPosY);
		}
	}

	public void BlinkRearEnd()
	{
		sdDots[0].bToBlink = true;
	}

	public void StopBlinkingRearEnd()
	{
		sdDots[0].bToBlink = false;
		sdDots[0].ResetBlinkElapsed();
	}

	public void SetBeatTime(float beatTime)
	{
		fCurrBeatTime = beatTime;
	}

	public void Play(float elapsed, float boomTiming = 1f)
	{
		bStartAction = true;
		fAnimOffset = 0.5f * boomTiming;
		fCurrBeatTime = boomTiming;
		fElapsed = elapsed;
		int num = sdDots.Length;
		ComputeDesiredTimings(fAnimOffset, boomTiming);
		qDotTrail.Enqueue(new DotAnimTrail(fElapsed, sdDots, checkInput: true, this));
	}

	public bool HasSwipeEvents()
	{
		return qDotTrail.Count > 0;
	}

	private void ComputeDesiredTimings(float startTime, float endTime)
	{
		int num = sdDots.Length;
		float x = sdDots[0].vLocation.X;
		float x2 = sdDots[num - 1].vLocation.X;
		float num2 = x2 - x;
		float num3 = endTime - startTime;
		for (int i = 0; i < num; i++)
		{
			float x3 = sdDots[i].vLocation.X;
			sdDots[i].fDesiredTime = startTime + (x3 - x) / num2 * num3;
		}
	}

	public void ClearSwipeQueue()
	{
		qDotTrail.Clear();
		StopBlinkingRearEnd();
	}

	private void DoFlashingAndInput(float DeltaTime, TouchInput input)
	{
		int num = 0;
		int num2 = 1;
		foreach (DotAnimTrail item in qDotTrail)
		{
			item.Update(DeltaTime, input);
			num = item.coloredDots;
			num2 = item.sdDots.Length;
		}
		if (SwipingCallback != null && num > 0)
		{
			SwipingCallback((float)num / (float)num2);
		}
		foreach (DotAnimTrail item2 in qDotTrail.ToList())
		{
			if (item2.IsFinished())
			{
				DotAnimTrail dotAnimTrail = qDotTrail.Dequeue();
				dotAnimTrail.CompileScore();
				ResetAllDots();
				if (CompletedSwipeCallback != null)
				{
					CompletedSwipeCallback();
				}
				continue;
			}
			break;
		}
	}

	public void Update(float DeltaTime, TouchInput input)
	{
		fElapsed += DeltaTime;
		DoFlashingAndInput(DeltaTime, input);
		fPhaseShift += WAVE_SPEED * DeltaTime;
		for (int i = 0; i < sdDots.Length; i++)
		{
			sdDots[i].Update(DeltaTime);
			GetSwipePathAtTime(sdDots[i].fPhaseAngle, out sdDots[i].fTargetPosY);
		}
		for (int j = 0; j < sdDots.Length - 1; j++)
		{
			sdDots[j].vDir = sdDots[j + 1].vLocation - sdDots[j].vLocation;
			sdDots[j].vDir.Normalize();
		}
		sdDots[sdDots.Length - 1].vDir = sdDots[sdDots.Length - 2].vDir;
		RightMostPos.Y = sdDots[0].vLocation.Y;
		oHandSprite.UpdateHand(DeltaTime);
		if (!IsPlayerHandAtDesiredSpot(input))
		{
			if (!bDrawHand)
			{
				bDrawHand = true;
				oHandSprite.Show();
			}
		}
		else if (bDrawHand)
		{
			bDrawHand = false;
			oHandSprite.Hide();
		}
	}

	public void ResetAllDots()
	{
		ShrinkAllDots();
		SwipeDot[] array = sdDots;
		foreach (SwipeDot swipeDot in array)
		{
			swipeDot.Reset();
		}
	}

	public void ForceCurrScaleToTargetValue()
	{
		bStartAction = false;
		SwipeDot[] array = sdDots;
		foreach (SwipeDot swipeDot in array)
		{
			swipeDot.fAdditionalScale = swipeDot.fAdditionalTargetScale;
		}
	}

	public bool IsPlayerHandAtDesiredSpot(TouchInput input)
	{
		bool flag = true;
		SwipeDot[] array = sdDots;
		foreach (SwipeDot swipeDot in array)
		{
			if (!swipeDot.bGraded)
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			return true;
		}
		if (input.MultiTouchTouchLocations.Length == 0)
		{
			return false;
		}
		Vector2 vector = input.MultiTouchTouchLocations[0];
		if (fElapsed > fCurrBeatTime * 0.35f && fElapsed < fCurrBeatTime && vector.X < 0f)
		{
			return false;
		}
		if (fElapsed < fCurrBeatTime * 0.5f || fElapsed > fCurrBeatTime)
		{
			return true;
		}
		if (bStartAction && qDotTrail.Count > 0)
		{
			int iCurrFlashIndex = qDotTrail.First().iCurrFlashIndex;
			if (iCurrFlashIndex >= sdDots.Length)
			{
				return true;
			}
			if ((vector - sdDots[iCurrFlashIndex].vLocation).LengthSquared() > 22500f)
			{
				return false;
			}
		}
		return true;
	}

	public void Draw(SpriteBatch pointspritebatch, SpriteBatch bilinearSpriteBatch, SpriteBatch frontlayerpointspritebatch)
	{
		SwipeDot[] array = sdDots;
		foreach (SwipeDot swipeDot in array)
		{
			swipeDot.DrawCircle(bilinearSpriteBatch, swipeDot.fAdditionalScale, (swipeDot.fAdditionalTargetScale == 1f) ? 1f : 0.25f);
		}
		if (qDotTrail.Count <= 0)
		{
			return;
		}
		float num = 0f;
		if (Flags.PlatformIsAndroid)
		{
			num = 0.1f;
		}
		float num2 = fElapsed + num;
		if (num2 > fCurrBeatTime)
		{
			num2 = fCurrBeatTime;
		}
		float x = sdDots[0].vLocation.X;
		float x2 = sdDots[sdDots.Length - 1].vLocation.X;
		float num3 = fCurrBeatTime - fSwipeStartTime;
		float num4 = (fCurrBeatTime - num2) / num3 * x + (num2 - fSwipeStartTime) / num3 * x2;
		if (bStartAction)
		{
			float num5 = num4;
			float posY = 0f;
			num5 = ((num5 > x + 80f) ? (x + 80f) : num5);
			GetSwipePathAtTime(num2, out posY);
			oSwipeLine.vLocation.Y = posY;
			if (num2 < 0.3f * fCurrBeatTime)
			{
				num5 = sdDots[sdDots.Length - 1].vLocation.X;
				posY = sdDots[sdDots.Length - 1].vLocation.Y;
			}
			oHandSprite.SetLocation(num5, posY);
			oSwipeLine.vLocation.X = num4;
			oSwipeLine.DrawLine(bilinearSpriteBatch);
			oHandSprite.DrawHand(frontlayerpointspritebatch);
		}
	}
}
