using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using Spring.Comms;
using SpringSocial;
using TinyNiceVikings.Annalytics;
using TinyNiceVikings.Annalytics.gpgs;
using TinyNiceVikings.Audio;
using TinyNiceVikings.Events.CurrentEvent;
using TinyNiceVikings.Network;
using TinyNiceVikings.TimeManager;

namespace TinyNiceVikings.SplashScreen;

internal class SplashManager
{
	internal static bool HasStartedGameAtLeastOneTimeBeforeThis = false;

	private SplashLogo splashlogo;

	private bool Exiting;

	private bool LoadedAssets;

	private float Timer;

	private int RenderCounter;

	public SplashManager()
	{
		splashlogo = new SplashLogo();
		Game1.gamestate = GameState.SplashScreen;
		Game1.ClsCLR.SetAllColours(1f, 1f, 1f);
		Exiting = false;
		LoadedAssets = false;
	}

	public void UpdateSplashManager(ref Player[] players, ContentManager contentmanager, float DeltaTime, ref PersistentNetworkManager persistentnetworkmanager)
	{
		if (Game1.screenfade.FadeActive)
		{
			return;
		}
		Timer += DeltaTime;
		if (!LoadedAssets && RenderCounter > 3)
		{
			LoadedAssets = true;
			Game1.timemanager = new DateTimeManager();
			bool flag = false;
			if (Game1.IsLoadingNewGameFromCloudSave)
			{
				CurrentEventStaticHolder.ResetResetOnRestartGameFromCloudSave();
				players = new Player[1];
				players[0] = new Player(0);
				Game1.IsLoadingNewGameFromCloudSave = false;
				MetricsEventManager.SetPlayerRef(players[0]);
				players[0].UpdateVikingPlayer(DeltaTime);
			}
			if (!HasStartedGameAtLeastOneTimeBeforeThis)
			{
				if (Reader.DoesFileExist("Vikings_GPGSCheck"))
				{
					HasStartedGameAtLeastOneTimeBeforeThis = true;
				}
				else
				{
					Writer writer = new Writer("Vikings_GPGSCheck", _isEncryptionDecryptionEnabled: false);
					writer.WriteInt("x", 1);
					writer.Close();
				}
			}
			if (Reader.DoesFileExist(Player.FileNameForSave))
			{
				bool flag2 = false;
				try
				{
					flag = players[0].LoadThisPlayer();
				}
				catch
				{
					flag = false;
					try
					{
						if (Reader.DoesFileExist(Reader.GetBackupFileName(Player.FileNameForSave)))
						{
							players[0].LoadThisPlayer(LoadBackUp: true);
							players[0].SaveThisPlayer();
							flag2 = true;
						}
					}
					catch
					{
						players[0] = new Player(0);
					}
				}
				if (flag)
				{
					players[0].SaveThisPlayer(GetSaveAsString: false, SaveAsBackUp: true);
				}
				if (flag2)
				{
					flag = true;
				}
				SoundEffectsManager.PlaySpecificSound(SoundEffectType.Menu_Splash);
				Player.HasCompletedFileLoad = true;
			}
			if (!flag)
			{
				players[0].inventory.Gipc(375, PCSource.StartOfGame);
				players[0].SaveThisPlayer();
			}
			if (HasStartedGameAtLeastOneTimeBeforeThis)
			{
				bool HasThisID = false;
				SocialType socialManager_SocialType_DeprecateToSocialType = SocialPair.GetSocialManager_SocialType_DeprecateToSocialType(SocialManager_SocialType_Deprecate.GooglePlayServices);
				players[0].socialData.GetThisUID(socialManager_SocialType_DeprecateToSocialType, out HasThisID);
				if (!HasThisID)
				{
					players[0].livestats.HasTriedToSignInToSpringCentre = true;
				}
			}
			if (persistentnetworkmanager == null)
			{
				if (FlagSettings.DoDeveloperPopUpMesage)
				{
				}
				AssetContainer.LoadAssetsDuringSplash(contentmanager);
				AssetContainer.LoadSkeletonAndCostumeData();
				InitPersistentThingy(ref persistentnetworkmanager, players);
				Game1.timemanager.SmartForceGetTimeFromServer();
			}
		}
		if (LoadedAssets && (players[0].player.touchinput.MultiTouchTapArray[0].X >= 0f || Timer > 3f) && !Exiting)
		{
			Exiting = true;
			Game1.screenfade.BeginFade(FadeToBlack: true);
			if (FlagSettings.SkipIntro)
			{
				Game1.nextgamestate = GameState.MenuSetUp;
			}
			else
			{
				Game1.nextgamestate = GameState.IntroCutSceneSetUp;
			}
		}
	}

	private void InitPersistentThingy(ref PersistentNetworkManager persistentnetworkmanager, Player[] players)
	{
		persistentnetworkmanager = new PersistentNetworkManager(players[0]);
	}

	public void DrawSplashManager(SpriteBatch pointspritebatch)
	{
		splashlogo.DrawSplashLogo(pointspritebatch, AssetContainer.SpriteSheet);
		RenderCounter++;
	}
}
