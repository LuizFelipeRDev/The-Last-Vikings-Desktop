using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Events.CurrentEvent;
using TinyNiceVikings.Events.PreBattleDisplay;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.RaceMode;

internal class RaceModeManager
{
	private float ScreenTimer;

	private bool Exiting;

	private PreBattleDisplayManager prebattledisplay;

	private int EVID;

	public RaceModeManager(Player player, EventHolder eventholder)
	{
		Game1.gamestate = GameState.RaceMode;
		Game1.nextgamestate = GameState.RaceMode;
		prebattledisplay = new PreBattleDisplayManager(player, eventholder);
		if (CurrentEventStaticHolder.HasCurrentlyActiveEvent)
		{
			player.livestats.LastTriedEID = CurrentEventStaticHolder.QuickGet_CURRENTLYACTIVE_CheckFirst(QuickGet: true).Event_ID;
		}
		else
		{
			player.livestats.LastTriedEID = -1;
		}
	}

	public void UpdateRaceModeManager(float DeltaTime, Player player, EventHolder eventholder)
	{
		ScreenTimer += DeltaTime;
		prebattledisplay.UpdatePreBattleDisplayManager(DeltaTime, player, out var PressedBack, out var PressedPlay, eventholder);
		if ((!Exiting && PressedBack) || PressedPlay)
		{
			prebattledisplay.StartExit();
			Exiting = true;
			Game1.screenfade.BeginFade(FadeToBlack: true);
			if (PressedBack)
			{
				Game1.nextgamestate = GameState.Menu;
				MenuManager.ForceBackToRouteSelect = true;
			}
			else
			{
				Game1.nextgamestate = GameState.GameSetUp;
			}
		}
	}

	public void DrawRaceModeManager(SpriteBatch pointspritebatch)
	{
		prebattledisplay.DrawPreBattleDisplayManager(pointspritebatch);
	}
}
