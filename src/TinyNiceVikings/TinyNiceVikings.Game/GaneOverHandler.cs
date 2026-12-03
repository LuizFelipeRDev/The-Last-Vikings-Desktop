using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Input;
using SEngine.Localization;
using TinyNiceVikings.Annalytics.gpgs;
using TinyNiceVikings.Events.CurrentEvent;
using TinyNiceVikings.Game.AttackButton;
using TinyNiceVikings.Game.RowBar;
using TinyNiceVikings.MessageDisplaySystem;
using TinyNiceVikings.Network.Messages.MessageTypes;
using TinyNiceVikings.TownMenu.RoutePicker;

namespace TinyNiceVikings.Game;

internal class GaneOverHandler : GameObject
{
	public bool GameOver;

	private float Timer;

	private LerpHandler_Float lerper;

	internal static bool PlayerLostSinglePlayerGame;

	private string Text01;

	private string Text02;

	public GaneOverHandler()
	{
		SetAlpha(AlphaTargetOnly: false, 0f, 0f, 0f);
		GameOver = false;
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, 1024f, 0f, 2f);
		PlayerLostSinglePlayerGame = false;
		Text01 = " ";
		Text02 = " ";
	}

	public void SetGameOver(RowBarManager rowbarmanager, AttackButtonManager attackbutton, Player player, bool TimeUpForEvent)
	{
		if (GameOver)
		{
			return;
		}
		if (!GameOver)
		{
			CurrentEventStaticHolder.RefreshActiveTimings();
			Text01 = Localization.GetText(297);
			Text02 = Localization.GetText(298);
			if (RouteSelectionManager.currentlyselectedRoute == Route.SinglePlayerGame)
			{
				if ((player.stats.SinglePlayerGamesLost == 0 || player.stats.SinglePlayerGamesLost == 3) && !player.stats.PlayerHasUsedAutoFire && !player.stats.IsUsingAutoFire)
				{
					List<string> list = new List<string>();
					list.Add(Localization.GetText(299));
					list.Add(Localization.GetText(300));
					MessageBase_GeneralAnnouncement messageToAdd = new MessageBase_GeneralAnnouncement(list, Localization.GetText(301));
					PendingMessages.AddNewmessage(messageToAdd, null);
					player.livestats.ShowAutoFireHint = true;
				}
				player.petinventory.BoatJustSank(player);
				player.stats.SinglePlayerGamesLost++;
				Gpgs_Battle.LostASeaBattle(player);
			}
			else
			{
				if (TimeUpForEvent)
				{
					Text01 = Localization.GetText(302);
					Text02 = Localization.GetText(303);
				}
				player.livestats.IsOnHold = true;
				player.stats.SetScoreAfterEventRun(player);
				player.livestats.CompleteEventRun(player);
			}
		}
		PlayerLostSinglePlayerGame = true;
		GameOver = true;
		Timer = 0f;
		rowbarmanager.SetGameOver();
		attackbutton.SetGameOver();
		SetAlpha(AlphaTargetOnly: false, 0.4f, 0f, 0.3f);
	}

	public void UpdateGameOverHandler(TouchInput touchinput, float DeltaTime, Player player)
	{
		if (!GameOver)
		{
			return;
		}
		lerper.UpdateLerpHandler(DeltaTime);
		Timer += DeltaTime;
		if (((touchinput.MultiTouchTapArray[0].X >= 0f && Timer > 0.5f) || Timer > 6f) && !Game1.screenfade.FadeActive)
		{
			Game1.screenfade.BeginFade(FadeToBlack: true);
			Game1.nextgamestate = GameState.MenuSetUp;
			if (RouteSelectionManager.currentlyselectedRoute == Route.SinglePlayerGame)
			{
				Game1.nextgamestate = GameState.Vallhalla_GameOverSetUp;
			}
		}
		UpdateColours(DeltaTime);
		touchinput.EmptyTouchInput();
	}

	public void DrawGaneOverHandler(SpriteBatch pointspritebatch)
	{
		if (GameOver)
		{
			ScreenFade.ForceDrawFade(pointspritebatch, AssetContainer.SpriteSheet, fAlpha);
			TextFunctions.DrawJustifiedText(Text01, 15f, new Vector2(512f, 300f - lerper.Value), Color.Red, 1f, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: true, Uppercase: true);
			TextFunctions.DrawJustifiedText(Text02, 3f, new Vector2(512f, 600f + lerper.Value), Color.White, 1f, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: true, Uppercase: true);
		}
	}
}
