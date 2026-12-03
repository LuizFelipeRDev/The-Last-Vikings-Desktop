using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Lerp;
using SEngine.Objects;
using SEngine.Rendering;

namespace SEngine;

public class Initialization
{
	public static void InitializeSengineRendering(GraphicsDeviceManager graphicsDeviceManager, GameWindow gameWindow)
	{
		SplitScreenControler.InitializeSplitScreen(graphicsDeviceManager);
		Orientation.refGraphicsDeviceManager = graphicsDeviceManager;
		Orientation.AttachOrientationListener(gameWindow);
		Orientation.UpdateOrientationLandscapeFlagNow(Orientation.refGraphicsDeviceManager.GraphicsDevice);
	}

	public static void InitializeSEngine(GraphicsDevice GraphicsDevice)
	{
		Flags.SetPlatform();
		FlashingAlpha.InitializeFlashing();
		GetScreenResolution(GraphicsDevice);
		Sengine.ZoomOrigin = Sengine.ReferenceScreenRes * 0.5f;
		Sengine.TargetWorldOriginandScale = new Vector3(0f, 0f, 1f);
		Sengine.WorldOriginandScale = Sengine.TargetWorldOriginandScale;
		Sengine.CameraLerper = new LerpHandler_Vector3();
		Sengine.CameraLerper.SetLerp(SetStartingSize: true, Sengine.WorldOriginandScale, Sengine.WorldOriginandScale, 3f);
		Sengine.BaseUpwardsDifferentialBetweenRotations = 1.7777778f;
		Sengine.BaseDownwardsDifferentialBetweenRotations = 0.5625f;
		Sengine.X_YMultiplier_ForcreatingSomething768X1024_AndExpectingItToBeTheFullScreenInPortrait = new Vector2(1.3333334f, 0.75f);
	}

	public static void GetScreenResolution(GraphicsDevice GraphicsDevice)
	{
		Game1.ScreenResolution = new Vector2(GraphicsDevice.PresentationParameters.BackBufferWidth, GraphicsDevice.PresentationParameters.BackBufferHeight);
		RenderMath.SetUpScreenRatio();
	}
}
