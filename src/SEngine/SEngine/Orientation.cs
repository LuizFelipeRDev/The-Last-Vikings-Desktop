using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace SEngine;

public class Orientation
{
	internal static bool WaitingToFlipBoolean;

	internal static GameWindow refGameWindow;

	internal static GraphicsDeviceManager refGraphicsDeviceManager;

	public static bool IsLandscape { get; set; }

	public static bool RotationFlippedThisFrame { get; private set; }

	public DisplayOrientation CurrentDisplayOrientation => refGameWindow.CurrentOrientation;

	public static void SetRotationToFlipNextFrame()
	{
		WaitingToFlipBoolean = true;
	}

	public static void SetRotationFlippedThisFrame(bool SetTrue)
	{
		RotationFlippedThisFrame = SetTrue;
	}

	public static void AttachOrientationListener(GameWindow _gameWindow)
	{
		refGameWindow = _gameWindow;
		_ = refGameWindow;
		refGameWindow.OrientationChanged += OnOrientationChanged;
	}

	public static void UpdateOrientationLandscapeFlagNow(GraphicsDevice _graphicsDevice)
	{
		IsLandscape = _graphicsDevice.PresentationParameters.BackBufferWidth >= _graphicsDevice.PresentationParameters.BackBufferHeight;
	}

	private static void OnOrientationChanged(object sender, EventArgs e)
	{
		WaitingToFlipBoolean = true;
	}

	internal static void UpdateRotation(GraphicsDevice _graphicsDevice)
	{
		RotationFlippedThisFrame = false;
		if (WaitingToFlipBoolean)
		{
			if (IsLandscape)
			{
				if (_graphicsDevice.PresentationParameters.BackBufferWidth <= _graphicsDevice.PresentationParameters.BackBufferHeight)
				{
					WaitingToFlipBoolean = false;
					RotationFlippedThisFrame = true;
					Initialization.GetScreenResolution(_graphicsDevice);
					UpdateOrientationLandscapeFlagNow(_graphicsDevice);
					RenderMath.SetUpScreenRatio();
				}
			}
			else if (_graphicsDevice.PresentationParameters.BackBufferWidth >= _graphicsDevice.PresentationParameters.BackBufferHeight)
			{
				WaitingToFlipBoolean = false;
				RotationFlippedThisFrame = true;
				Initialization.GetScreenResolution(_graphicsDevice);
				UpdateOrientationLandscapeFlagNow(_graphicsDevice);
				RenderMath.SetUpScreenRatio();
			}
		}
		else if (RotationFlippedThisFrame)
		{
			RotationFlippedThisFrame = false;
		}
		UpdateOrientationLandscapeFlagNow(_graphicsDevice);
	}
}
