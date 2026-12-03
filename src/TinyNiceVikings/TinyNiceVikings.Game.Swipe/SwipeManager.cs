using System;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Input;
using TinyNiceVikings.Game.Events;
using TinyNiceVikings.Game.Swipe.Feedback;

namespace TinyNiceVikings.Game.Swipe;

internal class SwipeManager
{
	private bool bTestForSwiping = false;

	private float fElapsed = 0f;

	private float fBeatTime = 2f;

	private float fHalfBeatTime = 1f;

	private SwipeBar oSwipeBar;

	private int iState;

	private float fStoreScore = 0f;

	private bool bHasSwipeCompleteBeenTriggered = false;

	private SwipeFeedbackManager oSwipeFeedbackManager;

	public float BeatTime
	{
		get
		{
			return fBeatTime;
		}
		set
		{
			fBeatTime = value;
			fHalfBeatTime = fBeatTime * 0.5f;
		}
	}

	public SwipeManager(float initialBeatTime)
	{
		iState = 0;
		fBeatTime = initialBeatTime;
		fHalfBeatTime = fBeatTime * 0.5f;
		oSwipeBar = new SwipeBar();
		oSwipeBar.SetBeatTime(initialBeatTime);
		SwipeBar swipeBar = oSwipeBar;
		swipeBar.SwipeCallback = (DRAGONBOAT_SWIPE_CALLBACK)Delegate.Combine(swipeBar.SwipeCallback, new DRAGONBOAT_SWIPE_CALLBACK(OnSwipeCallback));
		SwipeBar swipeBar2 = oSwipeBar;
		swipeBar2.SwipingCallback = (DRAGONBOAT_SWIPING_CALLBACK)Delegate.Combine(swipeBar2.SwipingCallback, new DRAGONBOAT_SWIPING_CALLBACK(OnSwipingCallback));
		SwipeBar swipeBar3 = oSwipeBar;
		swipeBar3.CompletedSwipeCallback = (DRAGONBOAT_SWIPECOMPLETED_CALLBACK)Delegate.Combine(swipeBar3.CompletedSwipeCallback, new DRAGONBOAT_SWIPECOMPLETED_CALLBACK(OnSwipeGradingComplete));
		oSwipeFeedbackManager = new SwipeFeedbackManager();
		GameEventManager.Subscribe(1000u, OnRowingStartCallback);
	}

	public bool HasSwipeEventBeenTriggered(out float score)
	{
		score = fStoreScore;
		return bHasSwipeCompleteBeenTriggered;
	}

	public void StartSwiping()
	{
		iState = 0;
		fElapsed = 0f;
		bTestForSwiping = true;
	}

	public void StopSwiping()
	{
		iState = 0;
		fElapsed = 0f;
		bTestForSwiping = false;
	}

	public void Update(float dt, TouchInput input)
	{
		bHasSwipeCompleteBeenTriggered = false;
		oSwipeFeedbackManager.Update(dt);
		if (!bTestForSwiping)
		{
			return;
		}
		fElapsed += dt;
		oSwipeBar.Update(dt, input);
		if (iState == 0)
		{
			GameEventManager.TriggerEvent(2000u, null);
			oSwipeBar.Play(fElapsed, fBeatTime);
			iState = 1;
		}
		else if (iState == 1)
		{
			if (fElapsed > fBeatTime * 0.25f && oSwipeBar.HasSwipeEvents())
			{
				oSwipeBar.ExpandAllDots();
			}
			if (fElapsed > fBeatTime * 0.5f)
			{
				if (oSwipeBar.HasSwipeEvents())
				{
					GameEventManager.TriggerEvent(2001u, null);
				}
				iState = 2;
			}
		}
		else if (iState == 2 && fElapsed > fBeatTime)
		{
			if (oSwipeBar.HasSwipeEvents())
			{
				GameEventManager.TriggerEvent(2002u, null);
			}
			fElapsed -= fBeatTime;
			iState = 0;
		}
	}

	public void Draw(SpriteBatch pointspritebatch, SpriteBatch bilinearSpriteBatch, SpriteBatch frontlayerpointspritebatch)
	{
		oSwipeBar.Draw(pointspritebatch, bilinearSpriteBatch, frontlayerpointspritebatch);
		oSwipeFeedbackManager.Draw(pointspritebatch);
	}

	public void OnSwipeCallback(float score)
	{
		fStoreScore = score;
		bHasSwipeCompleteBeenTriggered = true;
		GameEventManager.TriggerEvent(3000u, new object[2] { score, oSwipeBar });
	}

	public void OnSwipingCallback(float percentage)
	{
	}

	public void OnSwipeGradingComplete()
	{
		oSwipeBar.ChangePattern();
	}

	public void OnRowingStartCallback(uint evt, object[] parameters)
	{
		StartSwiping();
		oSwipeBar.ChangePattern();
	}
}
