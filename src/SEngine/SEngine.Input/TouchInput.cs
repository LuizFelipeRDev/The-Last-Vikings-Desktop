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
		EmptyTouchInput();
		DragStartedThisFrame = false;
		SetUpInputLocation(DeltaTime);
		DragInput.GetDrag(ref TouchStartLocation, TouchLocation, ref TouchLocationLastFrame, ref DragVectorThisFrame, ref DragVector, ref DragSpeed, ref DragActive, ref TotalDragLength, ref DragUsedAsSwipe, ref DragStartedThisFrame);
		SwipeInput.SetSwipes(ref SwipeUp, ref SwipeRight, ref SwipeDown, ref SwipeLeft, TouchLocation, TouchStartLocation, ref TouchTimeStamp, RegisterSwipesOnReleaseOnly, MultiTouchTouchLocations, TouchLocationLastFrame, TouchSTartLocationLastFrameForReleaseSwipe);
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
			TouchCollection mouseTouch = GetDesktopMouseAsTouch();
			if (mouseTouch.Count > 0)
			{
				state = mouseTouch;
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
	}

	/// <summary>
	/// Desktop fallback: when MonoGame reports no touch points, translate the
	/// left mouse button into a single-finger touch so the touch-driven UI works.
	/// </summary>
	private TouchCollection GetDesktopMouseAsTouch()
	{
		MouseState mouseState = Mouse.GetState();
		bool isDown = mouseState.LeftButton == ButtonState.Pressed;
		TouchLocationState touchState;
		if (isDown && !desktopMouseWasDown)
		{
			touchState = TouchLocationState.Pressed;
		}
		else if (isDown)
		{
			touchState = TouchLocationState.Moved;
		}
		else if (desktopMouseWasDown)
		{
			touchState = TouchLocationState.Released;
		}
		else
		{
			return new TouchCollection(new TouchLocation[0]);
		}
		desktopMouseWasDown = isDown;
		TouchLocation touch = new TouchLocation(DesktopMouseTouchId, touchState, new Vector2(mouseState.X, mouseState.Y));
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
