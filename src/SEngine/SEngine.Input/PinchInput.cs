using Microsoft.Xna.Framework;

namespace SEngine.Input;

public class PinchInput
{
	private static bool PinchActive;

	private static Vector2 FirstFingerPosition;

	private static Vector2 SecondFingerPosition;

	private static Vector2 FirstFingerPositionLastFrame;

	private static Vector2 SecondFingerPositionLastFrame;

	private static Vector2 CenterPointOfDrag;

	private static float OriginalLength;

	public static float UpdatePinch(Vector2[] MultiTouchLocations, out Vector2 CenterPointOfPinch)
	{
		float result = 0f;
		int num = 0;
		for (int i = 0; i < MultiTouchLocations.Length; i++)
		{
			if (MultiTouchLocations[i].X >= 0f)
			{
				num++;
			}
		}
		if (PinchActive && num < 2)
		{
			CenterPointOfDrag = new Vector2(-100000f, -100000f);
		}
		if (!PinchActive && num > 1)
		{
			PinchActive = true;
			int num2 = 0;
			for (int j = 0; j < MultiTouchLocations.Length; j++)
			{
				if (MultiTouchLocations[j].X >= 0f)
				{
					switch (num2)
					{
					case 0:
						FirstFingerPosition = MultiTouchLocations[j];
						FirstFingerPositionLastFrame = FirstFingerPosition;
						num2++;
						break;
					case 1:
						SecondFingerPosition = MultiTouchLocations[j];
						SecondFingerPositionLastFrame = SecondFingerPosition;
						CenterPointOfPinch = SecondFingerPosition + (SecondFingerPosition - FirstFingerPosition) * 0.5f;
						num2++;
						break;
					}
				}
			}
			OriginalLength = (FirstFingerPosition - SecondFingerPosition).Length();
		}
		else if (PinchActive)
		{
			if (num < 2)
			{
				PinchActive = false;
			}
			else
			{
				int num3 = -1;
				int num4 = -1;
				float num5 = 1E+12f;
				for (int k = 0; k < MultiTouchLocations.Length; k++)
				{
					if (MultiTouchLocations[k].X >= 0f)
					{
						float num6 = (MultiTouchLocations[k] - FirstFingerPositionLastFrame).Length();
						if (num6 < num5)
						{
							num5 = num6;
							num3 = k;
						}
					}
				}
				num5 = 1E+12f;
				for (int l = 0; l < MultiTouchLocations.Length; l++)
				{
					if (MultiTouchLocations[l].X >= 0f && l != num3)
					{
						float num7 = (MultiTouchLocations[l] - SecondFingerPositionLastFrame).Length();
						if (num7 < num5)
						{
							num5 = num7;
							num4 = l;
						}
					}
				}
				float num8 = (FirstFingerPositionLastFrame - SecondFingerPositionLastFrame).Length();
				if (num3 != -1 && num4 != -1)
				{
					FirstFingerPositionLastFrame = MultiTouchLocations[num3];
					SecondFingerPositionLastFrame = MultiTouchLocations[num4];
					float num9 = (FirstFingerPositionLastFrame - SecondFingerPositionLastFrame).Length();
					result = num9 - num8;
				}
			}
		}
		CenterPointOfPinch = CenterPointOfDrag;
		return result;
	}
}
