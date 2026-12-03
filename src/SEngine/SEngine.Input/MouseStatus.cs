using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace SEngine.Input;

public class MouseStatus
{
	public static bool LMouseClicked;

	public static bool RMouseClicked;

	public static bool LMouseReleased;

	public static bool RMouseReleased;

	public static bool LMouseHeld;

	public static bool RMouseHeld;

	public static bool MiddleMouseClicked;

	public static bool MiddleMouseReleased;

	public static bool MiddleMouseHeld;

	public static Vector2 MousePositionPositionDelta;

	private static bool MouseSet;

	public static Vector2 MousePosition;

	private static int ScrollWheel;

	public static int ScrollWheelMovementThisFrame;

	public static MouseState mousestatus;

	public static void SetMouse(MouseState state)
	{
		mousestatus = state;
		GamePadState_PreMap.UpdateButtonState(ref LMouseHeld, ref LMouseReleased, ref LMouseClicked, mousestatus.LeftButton == ButtonState.Pressed);
		GamePadState_PreMap.UpdateButtonState(ref RMouseHeld, ref RMouseReleased, ref RMouseClicked, mousestatus.RightButton == ButtonState.Pressed);
		GamePadState_PreMap.UpdateButtonState(ref MiddleMouseHeld, ref MiddleMouseReleased, ref MiddleMouseClicked, mousestatus.MiddleButton == ButtonState.Pressed);
		Vector2 vector = new Vector2(mousestatus.X, mousestatus.Y);
		vector = vector / Game1.ScreenResolution * Sengine.ReferenceScreenRes;
		if (MouseSet)
		{
			MousePositionPositionDelta = MousePosition - vector;
		}
		else
		{
			MouseSet = true;
		}
		MousePosition = vector;
		ScrollWheelMovementThisFrame = 0;
		int scrollWheel = ScrollWheel;
		ScrollWheel = mousestatus.ScrollWheelValue;
		if (scrollWheel != ScrollWheel)
		{
			ScrollWheelMovementThisFrame = ScrollWheel - scrollWheel;
			if (ScrollWheelMovementThisFrame > 200 || ScrollWheelMovementThisFrame < -200)
			{
				if (ScrollWheelMovementThisFrame > 100)
				{
					ScrollWheelMovementThisFrame = 100;
				}
				else
				{
					ScrollWheelMovementThisFrame = -100;
				}
			}
		}
		PC_KeyState.MouseWheelMoveThisFrame = ScrollWheelMovementThisFrame;
	}
}
