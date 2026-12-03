using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace SEngine.Input;

public class StaticMouseMover
{
	private Vector2 LastMousePosition;

	private Vector2 StartMousePoistion;

	public bool IsStaticAndDragging;

	public void UpdateStaticMouseMover(TouchInput touchinput)
	{
		IsStaticAndDragging = false;
		if (MouseStatus.mousestatus.LeftButton == ButtonState.Pressed)
		{
			Vector2 vector = new Vector2(MouseStatus.mousestatus.X, MouseStatus.mousestatus.Y);
			Vector2 dragVectorThisFrame = vector - LastMousePosition;
			touchinput.DragVectorThisFrame = dragVectorThisFrame;
			Mouse.SetPosition((int)StartMousePoistion.X, (int)StartMousePoistion.Y);
			IsStaticAndDragging = true;
		}
		else
		{
			LastMousePosition.X = MouseStatus.mousestatus.X;
			LastMousePosition.Y = MouseStatus.mousestatus.Y;
			StartMousePoistion = LastMousePosition;
		}
	}
}
