using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Input.Touch;

namespace SEngine.Input;

public class TouchInput
{
	public float ReleaseTapTime = 1.5f;

	public float DragTolleranceOnReleaseTap = 50f;

	public Vector2 DragVectorThisFrame;

	public Vector2 GestureTapLocation;

	public Vector2[] MultiTouchTapArray;

	public Vector2[] ReleaseTapArray;

	public Vector2[] MultiTouchTouchLocations;

	public int TouchLocationArrayLength;

	public int TouchCount;

	public bool CancelNextTapRelease;

	public Vector2 TouchStartLocation;

	public Vector2 TouchLocation;

	public Vector2 TouchSTartLocationLastFrameForReleaseSwipe;

	private bool mousedownlastframe;

	private bool mouseButtonDown;

	public float TotalDragLength;

	public float TouchTimeStamp;

	public Vector2 DragVector;

	public bool DragActive;

	public bool DragStartedThisFrame;

	public bool DragDraged;

	private float DragSpeed;

	private bool DragUsedAsSwipe;

	private Vector2 TouchLocationLastFrame;

	public bool SwipeUp;

	public bool SwipeRight;

	public bool SwipeDown;

	public bool SwipeLeft;

	public bool RegisterSwipesOnReleaseOnly;

	private int TouchCounter;

	private bool DragHasCollided;

	private bool desktopMouseWasDown;

	private const int DesktopMouseTouchId = 1000;

	private bool desktopSpaceWasDown;

	private const int DesktopSpaceTouchId = 1001;

	/// <summary>
	/// When set, Space is translated into a held touch at this point (in
	/// reference-screen coordinates) instead of a click at the mouse cursor.
	/// The sea battle sets this to the ROW button so the button can be held
	/// with the keyboard without moving the mouse.
	/// </summary>
	public static Vector2? DesktopSpaceHoldPoint;

	/// <summary>
	/// Set while a panel is exposing keyboard focus targets. Plain Up/Down
	/// arrows then move the focus instead of dragging the screen; Shift+Up/Down
	/// still drags vertically. TouchInput clears the flag after reading it so a
	/// stale value can last at most one frame after the panel closes.
	/// </summary>
	public static bool SuppressArrowDrag;

	private bool desktopKeyboardDragWasActive;

	private bool desktopKeyboardDragTouchThisFrame;

	private Vector2 desktopKeyboardDragLocation;

	private const int DesktopKeyboardDragTouchId = 1002;

	private const int DesktopControllerTouchId = 1003;

	private bool desktopControllerWasDown;

	private const float DesktopKeyboardDragScreenWidthsPerSecond = 0.9f;

	private const float DesktopKeyboardDragScreenHeightsPerSecond = 0.9f;

	private int CurrentNumberofTouchesThisFrame;

	private int releasecounter;

	private int Touchlocationcntr;

	private int TapLocationCounter;

	private Vector2[] MultiTouchLocationsArrayLastFrame;

	public Vector2 GetTouchLocationLastFrame()
	{
		return TouchLocationLastFrame;
	}

	public TouchInput()
	{
		CancelNextTapRelease = false;
		TouchLocationArrayLength = 4;
		RegisterSwipesOnReleaseOnly = false;
	}

	public void ClearnReleaeTapArray()
	{
		for (int i = 0; i < ReleaseTapArray.Length; i++)
		{
			if (ReleaseTapArray[i].X >= 0f)
			{
				ReleaseTapArray[i] = new Vector2(-10000f, -10000f);
				CancelNextTapRelease = false;
			}
		}
	}

	public void SetTouchInput(float DeltaTime)
	{
		ControllerInput.Update(DeltaTime);
		EmptyTouchInput();
		DragStartedThisFrame = false;
		SetUpInputLocation(DeltaTime);
		SuppressArrowDrag = false;
		DragInput.GetDrag(ref TouchStartLocation, TouchLocation, ref TouchLocationLastFrame, ref DragVectorThisFrame, ref DragVector, ref DragSpeed, ref DragActive, ref TotalDragLength, ref DragUsedAsSwipe, ref DragStartedThisFrame);
		SwipeInput.SetSwipes(ref SwipeUp, ref SwipeRight, ref SwipeDown, ref SwipeLeft, TouchLocation, TouchStartLocation, ref TouchTimeStamp, RegisterSwipesOnReleaseOnly, MultiTouchTouchLocations, TouchLocationLastFrame, TouchSTartLocationLastFrameForReleaseSwipe);
		if (desktopKeyboardDragTouchThisFrame)
		{
			SwipeUp = false;
			SwipeRight = false;
			SwipeDown = false;
			SwipeLeft = false;
		}
		TouchLocationLastFrame = TouchLocation;
		if (!CancelNextTapRelease)
		{
			return;
		}
		for (int i = 0; i < ReleaseTapArray.Length; i++)
		{
			if (ReleaseTapArray[i].X >= 0f)
			{
				ReleaseTapArray[i] = new Vector2(-10000f, -10000f);
				CancelNextTapRelease = false;
			}
		}
		bool flag = false;
		for (int j = 0; j < MultiTouchTouchLocations.Length; j++)
		{
			if (MultiTouchTouchLocations[j].X >= 0f)
			{
				flag = true;
			}
		}
		if (!flag)
		{
			CancelNextTapRelease = false;
		}
	}

	public void EmptyTouchInput(bool AlsoRemoveDrag = false)
	{
		if (AlsoRemoveDrag)
		{
			DragStartedThisFrame = false;
			DragVectorThisFrame = new Vector2(0f, 0f);
		}
		MultiTouchTapArray = new Vector2[4];
		ReleaseTapArray = new Vector2[4];
		MultiTouchTouchLocations = new Vector2[4];
		for (int i = 0; i < 4; i++)
		{
			MultiTouchTouchLocations[i] = new Vector2(-10000f, -10000f);
			MultiTouchTapArray[i] = new Vector2(-10000f, -10000f);
			ReleaseTapArray[i] = new Vector2(-10000f, -10000f);
		}
		TapLocationCounter = 0;
		Touchlocationcntr = 0;
	}

	private void SetUpInputLocation(float DeltaTime)
	{
		TouchCounter = 0;
		TouchCollection state = TouchPanel.GetState();
		if (Flags.PlatformIsWindows)
		{
			TouchCollection desktopTouches = GetDesktopInputAsTouch(DeltaTime);
			if (desktopTouches.Count > 0)
			{
				state = desktopTouches;
			}
		}
		releasecounter = 0;
		if (false)
		{
			CurrentNumberofTouchesThisFrame = 0;
			foreach (TouchLocation item in state)
			{
				if (item.State == TouchLocationState.Moved)
				{
					CurrentNumberofTouchesThisFrame++;
					if (Touchlocationcntr < TouchLocationArrayLength)
					{
						MultiTouchTapArray[Touchlocationcntr] = item.Position;
						MultiTouchTouchLocations[Touchlocationcntr] = item.Position;
						Touchlocationcntr++;
					}
				}
			}
			TapLocationCounter = 0;
			for (int i = 0; i < TouchLocationArrayLength; i++)
			{
				if (!(MultiTouchTapArray[i].X >= 0f))
				{
					continue;
				}
				float[] array = new float[TouchLocationArrayLength];
				for (int j = 0; j < TouchLocationArrayLength; j++)
				{
					array[j] = 100000000f;
				}
				for (int k = 0; k < TouchLocationArrayLength; k++)
				{
					if (MultiTouchLocationsArrayLastFrame[k].X >= 0f)
					{
						array[k] = (MultiTouchTapArray[i] - MultiTouchLocationsArrayLastFrame[k]).Length();
					}
				}
				bool flag = false;
				for (int l = 0; l < TouchLocationArrayLength; l++)
				{
					if (!flag && array[l] < 150f)
					{
						flag = true;
						MultiTouchTapArray[i] = new Vector2(-1000f, -1000f);
						MultiTouchLocationsArrayLastFrame[l] = new Vector2(-1000f, -1000f);
					}
				}
			}
			for (int m = 0; m < TouchLocationArrayLength; m++)
			{
				MultiTouchLocationsArrayLastFrame[m] = MultiTouchTouchLocations[m];
			}
		}
		else
		{
			foreach (TouchLocation item2 in state)
			{
				if (item2.State == TouchLocationState.Released)
				{
					releasecounter++;
				}
				if (item2.State == TouchLocationState.Pressed)
				{
					GestureTapLocation = item2.Position;
					if (Touchlocationcntr < 4)
					{
						MultiTouchTouchLocations[Touchlocationcntr] = item2.Position;
						Touchlocationcntr++;
					}
					if (TapLocationCounter < 4)
					{
						MultiTouchTapArray[TapLocationCounter] = item2.Position;
						TapLocationCounter++;
					}
				}
				if (item2.State == TouchLocationState.Moved && Touchlocationcntr < 4)
				{
					MultiTouchTouchLocations[Touchlocationcntr] = item2.Position;
					Touchlocationcntr++;
				}
				if (item2.State == TouchLocationState.Pressed || item2.State == TouchLocationState.Moved)
				{
					if (TouchLocation.X < 0f)
					{
						TouchStartLocation = item2.Position;
						TouchStartLocation = TouchStartLocation / Game1.ScreenResolution * Sengine.ReferenceScreenRes;
					}
					TouchLocation = item2.Position;
					TouchLocation = TouchLocation / Game1.ScreenResolution * Sengine.ReferenceScreenRes;
					TouchTimeStamp += DeltaTime;
					TouchCounter++;
				}
				else if (item2.State == TouchLocationState.Released)
				{
					if (TouchTimeStamp < 1.3f && TotalDragLength < 50f)
					{
						ReleaseTapArray[0] = TouchLocation;
					}
					TouchStartLocation = new Vector2(-1000f, -1000f);
					TouchLocation = new Vector2(-1000f, -1000f);
					TouchTimeStamp = 0f;
					DragHasCollided = false;
				}
			}
		}
		if (Flags.PlatformIs3DS)
		{
			ModifyInputFor3DS();
		}
		if (GestureTapLocation.X >= 0f)
		{
			GestureTapLocation = GestureTapLocation / Game1.ScreenResolution * Sengine.ReferenceScreenRes;
		}
		TouchCount = 0;
		for (int n = 0; n < TouchLocationArrayLength; n++)
		{
			if (MultiTouchTouchLocations[n].X >= 0f)
			{
				TouchCount++;
				MultiTouchTouchLocations[n] = MultiTouchTouchLocations[n] / Game1.ScreenResolution * Sengine.ReferenceScreenRes;
			}
			if (MultiTouchTapArray[n].X >= 0f)
			{
				MultiTouchTapArray[n] = MultiTouchTapArray[n] / Game1.ScreenResolution * Sengine.ReferenceScreenRes;
			}
		}
		TouchSTartLocationLastFrameForReleaseSwipe = TouchStartLocation;
		if (desktopKeyboardDragTouchThisFrame)
		{
			// Keyboard scrolling is a drag, not a tap. Clear the tap and
			// multi-touch arrays so holding an arrow key never presses a UI
			// button (or holds the row button) by accident.
			for (int num2 = 0; num2 < MultiTouchTapArray.Length; num2++)
			{
				MultiTouchTapArray[num2] = new Vector2(-10000f, -10000f);
			}
			for (int num3 = 0; num3 < ReleaseTapArray.Length; num3++)
			{
				ReleaseTapArray[num3] = new Vector2(-10000f, -10000f);
			}
			for (int num4 = 0; num4 < MultiTouchTouchLocations.Length; num4++)
			{
				MultiTouchTouchLocations[num4] = new Vector2(-10000f, -10000f);
			}
			GestureTapLocation = new Vector2(-10000f, -10000f);
			TouchCount = 0;
		}
	}

	/// <summary>
	/// Desktop fallback: when MonoGame reports no touch points, translate the
	/// mouse, Space and the horizontal keys into a single-finger touch so the
	/// touch-driven UI works.
	/// </summary>
	private TouchCollection GetDesktopInputAsTouch(float DeltaTime)
	{
		MouseState mouseState = Mouse.GetState();
		KeyboardState keyboardState = Keyboard.GetState();
		Vector2 cursorPosition = new Vector2(mouseState.X, mouseState.Y);
		Vector2 clickPosition = cursorPosition;
		if (clickPosition.X < 0f || clickPosition.Y < 0f || clickPosition.X >= Game1.ScreenResolution.X || clickPosition.Y >= Game1.ScreenResolution.Y)
		{
			// If the pointer is outside the window, fall back to the centre so
			// Space still works as a keyboard-only click.
			clickPosition = new Vector2(Game1.ScreenResolution.X * 0.5f, Game1.ScreenResolution.Y * 0.5f);
		}

		// Mouse has priority, then Space (click at the cursor, or hold the ROW
		// button during a sea battle), then the horizontal keys (virtual
		// finger dragging the screen sideways).
		bool mouseDown = mouseState.LeftButton == ButtonState.Pressed;
		if (mouseDown || desktopMouseWasDown)
		{
			desktopSpaceWasDown = false;
			desktopKeyboardDragTouchThisFrame = false;
			desktopControllerWasDown = false;
			return MakeDesktopTouch(DesktopMouseTouchId, mouseDown, ref desktopMouseWasDown, cursorPosition);
		}

		// Controller support (F1 input configuration): A presses at the virtual
		// pointer just like the mouse does at the OS cursor.
		if (ControllerInput.PointerDown || desktopControllerWasDown)
		{
			desktopSpaceWasDown = false;
			desktopKeyboardDragTouchThisFrame = false;
			return MakeDesktopTouch(DesktopControllerTouchId, ControllerInput.PointerDown, ref desktopControllerWasDown, ControllerInput.PointerScreenPosition);
		}
		desktopControllerWasDown = false;

		bool spaceDown = keyboardState.IsKeyDown(Keys.Space) || ControllerInput.SpaceHeld;
		if (spaceDown || desktopSpaceWasDown)
		{
			desktopKeyboardDragTouchThisFrame = false;
			Vector2 spacePosition = clickPosition;
			if (DesktopSpaceHoldPoint.HasValue)
			{
				// The hold point is stored in reference-screen coordinates;
				// SetUpInputLocation converts touches back from screen space.
				spacePosition = DesktopSpaceHoldPoint.Value / Sengine.ReferenceScreenRes * Game1.ScreenResolution;
			}
			else if (ControllerInput.SpaceHeld && ControllerInput.PointerVisible)
			{
				// Y holds Space at the virtual pointer instead of the OS cursor.
				spacePosition = ControllerInput.PointerScreenPosition;
			}
			return MakeDesktopTouch(DesktopSpaceTouchId, spaceDown, ref desktopSpaceWasDown, spacePosition);
		}

		desktopMouseWasDown = false;
		desktopSpaceWasDown = false;

		// A/D drags the screen sideways (previous/next menu); Up/Down drags it
		// vertically so vertically scrolling panels (hero details, map, weapon
		// lists) can be read without the mouse. The arrow keys are handled by
		// the town menu as discrete left/right navigation instead.
		float directionX = 0f;
		if (keyboardState.IsKeyDown(Keys.A))
		{
			directionX += 1f;
		}
		if (keyboardState.IsKeyDown(Keys.D))
		{
			directionX -= 1f;
		}
		bool shiftHeld = keyboardState.IsKeyDown(Keys.LeftShift) || keyboardState.IsKeyDown(Keys.RightShift);
		bool allowVerticalArrowDrag = !SuppressArrowDrag || shiftHeld;
		float directionY = 0f;
		if (allowVerticalArrowDrag)
		{
			if (keyboardState.IsKeyDown(Keys.Up) || ControllerInput.DpadUp)
			{
				// Dragging the finger down reveals the content above it.
				directionY += 1f;
			}
			if (keyboardState.IsKeyDown(Keys.Down) || ControllerInput.DpadDown)
			{
				directionY -= 1f;
			}
		}

		bool dragActive = directionX != 0f || directionY != 0f;
		if (!dragActive && !desktopKeyboardDragWasActive)
		{
			desktopKeyboardDragTouchThisFrame = false;
			return new TouchCollection(new TouchLocation[0]);
		}

		TouchLocationState dragState;
		if (dragActive && !desktopKeyboardDragWasActive)
		{
			// Start at the centre of the screen so the drag has room to travel.
			desktopKeyboardDragLocation = new Vector2(Game1.ScreenResolution.X * 0.5f, Game1.ScreenResolution.Y * 0.5f);
			dragState = TouchLocationState.Pressed;
		}
		else if (dragActive)
		{
			float elapsed = Math.Min(DeltaTime, 0.05f);
			desktopKeyboardDragLocation.X += directionX * elapsed * Game1.ScreenResolution.X * DesktopKeyboardDragScreenWidthsPerSecond;
			desktopKeyboardDragLocation.Y += directionY * elapsed * Game1.ScreenResolution.Y * DesktopKeyboardDragScreenHeightsPerSecond;
			desktopKeyboardDragLocation.X = MathHelper.Clamp(desktopKeyboardDragLocation.X, 0f, Math.Max(0f, Game1.ScreenResolution.X - 1f));
			desktopKeyboardDragLocation.Y = MathHelper.Clamp(desktopKeyboardDragLocation.Y, 0f, Math.Max(0f, Game1.ScreenResolution.Y - 1f));
			dragState = TouchLocationState.Moved;
		}
		else
		{
			dragState = TouchLocationState.Released;
		}

		desktopKeyboardDragWasActive = dragActive;
		desktopKeyboardDragTouchThisFrame = true;
		TouchLocation dragTouch = new TouchLocation(DesktopKeyboardDragTouchId, dragState, desktopKeyboardDragLocation);
		return new TouchCollection(new TouchLocation[1] { dragTouch });
	}

	private static TouchCollection MakeDesktopTouch(int touchId, bool isDown, ref bool wasDown, Vector2 position)
	{
		TouchLocationState touchState;
		if (isDown && !wasDown)
		{
			touchState = TouchLocationState.Pressed;
		}
		else if (isDown)
		{
			touchState = TouchLocationState.Moved;
		}
		else
		{
			touchState = TouchLocationState.Released;
		}
		wasDown = isDown;
		TouchLocation touch = new TouchLocation(touchId, touchState, position);
		return new TouchCollection(new TouchLocation[1] { touch });
	}

	private void ModifyInputFor3DS()
	{
		if (MultiTouchTapArray[0].X > 0f)
		{
			for (int i = 0; i < MultiTouchTapArray.Length; i++)
			{
				MultiTouchTapArray[i] = ModifyThisVector2For3DS(MultiTouchTapArray[i]);
				MultiTouchTouchLocations[i] = ModifyThisVector2For3DS(MultiTouchTouchLocations[i]);
			}
			if (GestureTapLocation.Y > (float)(240 * Flags.WindowsScreenResZoom_For3DS))
			{
				GestureTapLocation = ModifyThisVector2For3DS(GestureTapLocation);
			}
		}
	}

	internal static Vector2 ModifyThisVector2For3DS(Vector2 ValueToModify)
	{
		if (ValueToModify.Y > (float)(240 * Flags.WindowsScreenResZoom_For3DS))
		{
			ValueToModify.X -= 40 * Flags.WindowsScreenResZoom_For3DS;
			ValueToModify.Y -= 240 * Flags.WindowsScreenResZoom_For3DS;
		}
		return ValueToModify;
	}
}
