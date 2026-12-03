using System;
using Microsoft.Xna.Framework;

namespace SEngine.Input;

internal class SwipeInput
{
	internal static void SetSwipes(ref bool SwipeUp, ref bool SwipeRight, ref bool SwipeDown, ref bool SwipeLeft, Vector2 CurrentTouchLocation, Vector2 TouchStartLocation, ref float TouchTimeStamp, bool RegisterSwipesOnReleaseOnly, Vector2[] TouchLocations, Vector2 TouchLocationLastFrame, Vector2 TouchSTartLocationLastFrameForReleaseSwipe)
	{
		SwipeUp = false;
		SwipeRight = false;
		SwipeDown = false;
		SwipeLeft = false;
		float num = Game1.ScreenResolution.X / 32f;
		if (RegisterSwipesOnReleaseOnly)
		{
			num = 10f;
		}
		float num2 = Game1.ScreenResolution.X / 10f;
		float num3 = 1.5f;
		float value = CurrentTouchLocation.Length() - TouchStartLocation.Length();
		if (RegisterSwipesOnReleaseOnly && TouchLocationLastFrame.X >= 0f && CurrentTouchLocation.X <= 0f)
		{
			value = TouchLocationLastFrame.Length() - TouchStartLocation.Length();
		}
		value = Math.Abs(value);
		if (!(value > num) || !(TouchTimeStamp < num3))
		{
			return;
		}
		bool flag = true;
		if (RegisterSwipesOnReleaseOnly)
		{
			for (int i = 0; i < TouchLocations.Length; i++)
			{
				if (TouchLocations[i].X >= 0f)
				{
					flag = false;
				}
			}
		}
		if (!flag)
		{
			return;
		}
		Vector2 vector = CurrentTouchLocation;
		if (RegisterSwipesOnReleaseOnly)
		{
			vector = TouchLocationLastFrame;
		}
		if (Math.Abs(vector.X - TouchSTartLocationLastFrameForReleaseSwipe.X) < Math.Abs(vector.Y - TouchSTartLocationLastFrameForReleaseSwipe.Y))
		{
			if (vector.Y > TouchSTartLocationLastFrameForReleaseSwipe.Y)
			{
				SwipeDown = true;
			}
			else
			{
				SwipeUp = true;
			}
		}
		else if (vector.X > TouchSTartLocationLastFrameForReleaseSwipe.X)
		{
			SwipeRight = true;
		}
		else
		{
			SwipeLeft = true;
		}
	}
}
