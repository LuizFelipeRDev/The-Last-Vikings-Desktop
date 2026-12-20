using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using SEngine;
using SEngine.Input;
using SEngine.Main;
using SEngine.Rendering;
using Spring.Comms;
using SpringAdvert;
using TinyNiceVikings.Audio;
using TinyNiceVikings.Economy;
using TinyNiceVikings.Events.CurrentEvent;
using TinyNiceVikings.Events.OfflineEvents;
using TinyNiceVikings.Game;
using TinyNiceVikings.Game.RowBar.DrawableBar;
using TinyNiceVikings.GameData;
using TinyNiceVikings.Iap;
using TinyNiceVikings.Network;
using TinyNiceVikings.PCVersion;
using TinyNiceVikings.SignIn;
using TinyNiceVikings.TimeManager;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.Pixona;

namespace TinyNiceVikings;

internal class Game1 : Microsoft.Xna.Framework.Game
{
	internal static int PVPPercentX4 = 80;

	internal static float PVP_AllyRed = 0.5f;

	internal static int NemesisPercentX4 = 80;

	internal static bool ForceGamePause = false;

	internal static bool ForceGameQuit = false;

	internal static PurchaseOverlay purchaseoverlay;

	internal static IAPManager iapmanager;

	internal static IAP_RealMoneyCostHolder iaprealcostholder;

	internal static MessageSystem messagesystem;

	internal static ScreenFade screenfade;

	internal static Random Rnd;

	public GraphicsDeviceManager graphics;

	internal static LevelUpCost levelupcosts;

	internal static SpriteBatch spriteBatch;

	private SpriteBatch pointspritebatch;

	private SpriteBatch frontlayerpointspritebatch;

	internal static CLSColour ClsCLR;

	internal static GameState gamestate = GameState.SplashSetUp;

	internal static GameState nextgamestate = GameState.SplashSetUp;

	internal static GameState Previousnextgamestate = GameState.SplashSetUp;

	private GameStateManager gamestatemanager;

	internal static Rectangle WHitePixelRect = new Rectangle(113, 1, 1, 1);

	public Player[] players;

	internal static SigninController signincontroller;

	internal static DateTimeManager timemanager;

	private float DeltaTime;

	private static bool previousF11State;

	private static bool previousF1State;

	internal static ContentManager MusicMngr;

	internal static ContentManager SFXMngr;

	internal static int VersionNumber = 66;

	private PersistentNetworkManager persistentnetworkmanager;

	public OfflineEventScheduler offlineeventscheduler;

	public EventHolder eventholder = new EventHolder();

	internal static bool IsPlayingLandBattle;

	internal static bool BlockTownMessages = false;

	internal static bool IsLoadingNewGameFromCloudSave = false;

	public Game1()
	{
		graphics = new GraphicsDeviceManager(this);
		base.Content.RootDirectory = "Content";
		ScreenRes.initializeScreenRes(graphics);
	}

	protected override void Initialize()
	{
		MusicMngr = new ContentManager(base.Services, "Content");
		SFXMngr = new ContentManager(base.Services, "Content");
		Initialization.InitializeSEngine(base.GraphicsDevice);
		Initialization.InitializeSengineRendering(graphics, base.Window);
		AssetContainer.LoadAssets(base.Content);
		gamestatemanager = new GameStateManager();
		GameVariables.InitializeGameVariables(ref players);
		InputConfigMenu.Initialize();
		if (!FlagSettings.MouseSupport)
		{
			base.IsMouseVisible = true;
		}
		else
		{
			base.IsMouseVisible = false;
		}
		base.IsMouseVisible = true;
		base.Initialize();
	}

	protected override void LoadContent()
	{
		spriteBatch = new SpriteBatch(base.GraphicsDevice);
		pointspritebatch = new SpriteBatch(base.GraphicsDevice);
		AssetContainer.pointspritebatch = pointspritebatch;
		frontlayerpointspritebatch = new SpriteBatch(base.GraphicsDevice);
		purchaseoverlay = new PurchaseOverlay();
	}

	protected override void UnloadContent()
	{
	}

	protected override void Update(GameTime gameTime)
	{
		SpringCommManager.Singleton.PumpAndDump();
		DeltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
		bool f11Down = Keyboard.GetState().IsKeyDown(Keys.F11);
		if (f11Down && !previousF11State)
		{
			graphics.ToggleFullScreen();
		}
		previousF11State = f11Down;
		KeyboardState keyboardState = Keyboard.GetState();
		bool f1Down = keyboardState.IsKeyDown(Keys.F1);
		if (f1Down && !previousF1State)
		{
			InputConfigMenu.Toggle();
		}
		previousF1State = f1Down;
		AdvertManager.Update();
		ClsCLR.UpdateCLSColour(DeltaTime);
		Updates.UpdateEveryFrame(DeltaTime, base.GraphicsDevice);
		// During a sea battle Space holds the ROW button directly, without
		// requiring the mouse cursor to be over it. Everywhere else Space
		// keeps working as a click at the cursor.
		TouchInput.DesktopSpaceHoldPoint = ((gamestate == GameState.Game) ? RowButton.BTNPos : (Vector2?)null);
		UpdateEveryFrameVGame(players[0], graphics, ref eventholder, gamestatemanager.pcversionmanager);
		InputConfigMenu.Update(players[0]);
		gamestatemanager.UpdateGameStateManager(DeltaTime, ref players, base.Content, ref persistentnetworkmanager, ref eventholder, ref offlineeventscheduler);
		Initialization.GetScreenResolution(base.GraphicsDevice);
		RenderMath.SetUpScreenRatio();
		base.Update(gameTime);
		if (ForceGameQuit)
		{
			ForceGameQuit = false;
			Exit();
		}
	}

	protected override void Draw(GameTime gameTime)
	{
		base.GraphicsDevice.Clear(ClsCLR.GetColour());
		DrawSplitScreen();
		base.Draw(gameTime);
	}

	protected override void OnActivated(object sender, EventArgs args)
	{
		base.OnActivated(sender, args);
		MusicManager.ResumedApplication();
	}

	protected override void OnExiting(object sender, ExitingEventArgs args)
	{
		// Android relied on the OS to keep the process alive and on the
		// game's own checkpoint saves. On desktop, closing the window ends
		// the process, so flush the current progress before shutting down.
		try
		{
			if (Player.HasCompletedFileLoad && players != null && players.Length > 0 && players[0] != null)
			{
				players[0].SaveThisPlayer();
			}
		}
		catch (Exception ex)
		{
			Logger.Print("Save on exit failed: " + ex.Message);
		}
		base.OnExiting(sender, args);
	}

	public void UpdateEveryFrameVGame(Player player, GraphicsDeviceManager graphics, ref EventHolder eventholder, PCVersionManager pcversionmanager)
	{
		if (VikingFacebookHandler.BlockCrashTimer > 0f)
		{
			VikingFacebookHandler.BlockCrashTimer -= DeltaTime;
		}
		if (persistentnetworkmanager != null)
		{
			persistentnetworkmanager.UpdatePersistentNetworkManager(player, ref eventholder);
		}
		if (EventRequestManager.NewEventWasFound)
		{
		}
		pcversionmanager?.UpdatePCVersionManager(player);
		for (int i = 0; i < players.Length; i++)
		{
			players[i].UpdateVikingPlayer(DeltaTime);
		}
		MusicManager.UpdateMusic(DeltaTime, ref MusicMngr);
		SoundEffectsManager.CleanSoundEffects(DeltaTime);
	}

	public void DrawSplitScreen()
	{
		int num = 0;
		foreach (Viewport viewport in SplitScreenControler.viewports)
		{
			if (FlagSettings.PlatformIsDualScreen)
			{
				if (num == 0)
				{
					SEngine.Game1.ScreenResolution = new Vector2(960f, 540f);
				}
				else
				{
					SEngine.Game1.ScreenResolution = new Vector2(640.5f, 360f);
				}
				RenderMath.SetUpScreenRatio();
			}
			pointspritebatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.Default, RasterizerState.CullNone);
			spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.Default, RasterizerState.CullNone);
			frontlayerpointspritebatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.Default, RasterizerState.CullNone);
			gamestatemanager.DrawGameStateManager(pointspritebatch, spriteBatch, frontlayerpointspritebatch, players[0]);
			InputConfigMenu.Draw(pointspritebatch);
			num++;
			pointspritebatch.End();
			spriteBatch.End();
			frontlayerpointspritebatch.End();
		}
	}
}
