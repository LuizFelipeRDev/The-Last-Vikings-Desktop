using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Game.Events;
using TinyNiceVikings.HudComponents;

namespace TinyNiceVikings.Game.Swipe.Feedback;

internal class SwipeFeedbackManager
{
	private Vector2 vPoppingTextSpawnPos;

	private Vector2 vPoppingTextScale = new Vector2(1f, 5f);

	private Tuple<float, string>[] aFeedbackText = new Tuple<float, string>[6]
	{
		new Tuple<float, string>(1f, "PERFECT"),
		new Tuple<float, string>(0.85f, "GREAT"),
		new Tuple<float, string>(0.7f, "GOOD"),
		new Tuple<float, string>(0.5f, "OK"),
		new Tuple<float, string>(0.1f, "BAD"),
		new Tuple<float, string>(0f, "MISS")
	};

	private PoppingText oPoppingText;

	private FlashingText oFlashingText;

	public SwipeFeedbackManager()
	{
		vPoppingTextSpawnPos = new Vector2(Sengine.ReferenceScreenRes.X * 0.5f, Sengine.ReferenceScreenRes.Y * 0.5f);
		oPoppingText = new PoppingText();
		oFlashingText = new FlashingText();
		GameEventManager.Subscribe(3000u, OnSwipeComplete);
	}

	public void Update(float dt)
	{
		oPoppingText.Update(dt);
		oFlashingText.Update(dt);
	}

	public void Draw(SpriteBatch pointspritebatch)
	{
		SpringFont gameFont = AssetContainer.GameFont;
		oPoppingText.Draw(pointspritebatch, gameFont);
		oFlashingText.Draw(pointspritebatch, gameFont);
	}

	public void OnSwipeComplete(uint evt, object[] parameters)
	{
		float num = (float)parameters[0];
		SwipeBar swipeBar = (SwipeBar)parameters[1];
		Logger.Print("SWIPE SCORE: " + num);
		Vector2 dotPosition = swipeBar.GetDotPosition(swipeBar.DotCount - 1);
		Tuple<float, string>[] array = aFeedbackText;
		foreach (Tuple<float, string> tuple in array)
		{
			if (num >= tuple.Item1)
			{
				oPoppingText.Spawn(tuple.Item2, vPoppingTextSpawnPos, vPoppingTextScale, Color.White);
				break;
			}
		}
	}
}
