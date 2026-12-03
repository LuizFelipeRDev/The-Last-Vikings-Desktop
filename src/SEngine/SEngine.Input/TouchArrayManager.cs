using Microsoft.Xna.Framework;

namespace SEngine.Input;

public class TouchArrayManager
{
	public static void WipeAllInputs(ref Vector2[] MultiTouchTapArray, ref Vector2[] MultiTouchTouchLocations, ref Vector2[] ReleaseTapArray, ref Vector2 DragVectorThisFrame)
	{
		DragVectorThisFrame = Vector2.Zero;
		WipeThisInputArray(ref MultiTouchTapArray);
		WipeThisInputArray(ref MultiTouchTouchLocations);
		WipeThisInputArray(ref ReleaseTapArray);
	}

	public static void WipeThisInputArray(ref Vector2[] inputarray)
	{
		inputarray = new Vector2[4];
		for (int i = 0; i < inputarray.Length; i++)
		{
			inputarray[i] = new Vector2(-10000f, -10000f);
		}
	}
}
