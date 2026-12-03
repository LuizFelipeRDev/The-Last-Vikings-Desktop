using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Adverrtising;
using TinyNiceVikings.Annalytics.gpgs;
using TinyNiceVikings.Economy;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.TownMenu.RoutePicker;

namespace TinyNiceVikings.TownMenu.MapViewer.Waves.Icons.SummaryScreen;

internal class SummaryScreenManager
{
	private static SummaryHolder summaryholder;

	internal static bool RevisedSummaryIsActive = false;

	private static bool IsExiting;

	private static bool IsSwitchingToGame;

	private static bool WaitingToResetCameraFromAdverts;

	private static Vector3 LastCameraPosition;

	internal static void ActivateSummary(Player player, ref HSData hsdata)
	{
		RevisedSummaryIsActive = true;
		summaryholder = new SummaryHolder(player, ref hsdata);
		RevisedSummaryIsActive = true;
		IsExiting = false;
		IsSwitchingToGame = false;
		player.annalyicsSaveFlags.TappedMapIcon(player);
	}

	internal static void UpdateSummaryScreenManager(float DeltaTime, Player player, out bool PressedPlay, out bool PressedPlayLandBattle, ref HSData hsdata)
	{
		if (WaitingToResetCameraFromAdverts)
		{
			WaitingToResetCameraFromAdverts = false;
			Sengine.TargetWorldOriginandScale = LastCameraPosition;
			Sengine.WorldOriginandScale = LastCameraPosition;
			summaryholder = new SummaryHolder(player, ref hsdata);
			player.SaveThisPlayer();
		}
		if (RevisedSummaryIsActive)
		{
			if (summaryholder.UpdateSummaryHolder(DeltaTime, player, out PressedPlay, out PressedPlayLandBattle, out var IsForAds, ref hsdata))
			{
				RevisedSummaryIsActive = false;
			}
			if (PressedPlayLandBattle | PressedPlay)
			{
				if (IsForAds)
				{
					player.player.touchinput.EmptyTouchInput();
					TunnelOfTimeManager.CameFromMapScreen = true;
					Game1.screenfade.BeginFade(FadeToBlack: false);
					Game1.nextgamestate = GameState.AdvertisingSetUp;
					TunnelOfTimeManager.location = ADVERTLOCATION.Stamina;
					Game1.gamestate = GameState.AdvertisingSetUp;
					LastCameraPosition = Sengine.TargetWorldOriginandScale;
					WaitingToResetCameraFromAdverts = true;
					Sengine.TargetWorldOriginandScale.Z = 1f;
					Sengine.WorldOriginandScale.Z = 1f;
				}
				else
				{
					bool flag = false;
					if (!IsSwitchingToGame)
					{
						StaminaCosts staminaCosts = new StaminaCosts();
						int costForPlay = staminaCosts.GetCostForPlay(PressedPlayLandBattle, RouteSelectionManager.GetIndexForTown(), RouteSelectionManager.CurrentWave);
						if (player.stam.GetCurrentStamina(QuickGet: false) >= costForPlay)
						{
							flag = true;
						}
						if (!PressedPlayLandBattle)
						{
							flag = player.stam.UseStamina(costForPlay);
						}
					}
					if (flag)
					{
						IsSwitchingToGame = true;
						if (PressedPlay)
						{
							player.annalyicsSaveFlags.StartedveryFirstRowingMission(player);
						}
						else if (PressedPlayLandBattle)
						{
							player.annalyicsSaveFlags.LBTL_SelectedLandBattle(player);
						}
					}
					else
					{
						PressedPlayLandBattle = false;
						PressedPlay = false;
					}
				}
			}
			if ((player.player.touchinput.MultiTouchTapArray[0].X >= 0f || player.inputmap.BackTapped) && !IsExiting && !IsSwitchingToGame && !summaryholder.IsDoingLandBattleReveal)
			{
				IsExiting = true;
				summaryholder.Exit();
			}
		}
		else
		{
			PressedPlay = false;
			PressedPlayLandBattle = false;
		}
	}

	internal static void DrawSummaryScreenManager(SpriteBatch pointspritebatch)
	{
		if (RevisedSummaryIsActive)
		{
			summaryholder.DrawSummaryHolder(pointspritebatch);
		}
	}
}
