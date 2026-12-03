using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Events.CurrentEvent;
using TinyNiceVikings.Game.AttackButton;
using TinyNiceVikings.Game.Events.HUD.CurrentScore;
using TinyNiceVikings.Game.Events.HUD.LevelTarget;
using TinyNiceVikings.Game.Events.HUD.PowerBar;
using TinyNiceVikings.Game.RowBar;

namespace TinyNiceVikings.Game.Events.HUD;

internal class EventHUDManager
{
	private PowerBarManager powerbar;

	private CountdownManager countdownHUD;

	private CurrentScoreManager currentscoremanager;

	public int CurrentLevel;

	private leveltargetManager leveluptarget;

	public EventHUDManager(Player player, EventHolder eventholder)
	{
		CurrentLevel = eventholder.StartingWave;
		countdownHUD = new CountdownManager(eventholder);
		powerbar = new PowerBarManager();
		currentscoremanager = new CurrentScoreManager(CurrentLevel, player, eventholder);
		player.livestats.IsOnHold = false;
		leveluptarget = new leveltargetManager(eventholder, eventholder.Converted_WaveBasedMonsterRush_ProjectilesCountTowardsTotal, eventholder.Converted_WaveBasedMonsterRush_vehiclesCountTowardsTotal, player);
	}

	public void UpdateEventHUDManager(float DeltaTime, Player player, GaneOverHandler gameovermanager, RowBarManager rowbarmanager, AttackButtonManager attackbuttonmanager, EventHolder eventholder)
	{
		countdownHUD.UpdateCountdownManager(DeltaTime, UpdateActive: true, gameovermanager, rowbarmanager, attackbuttonmanager, player);
		powerbar.UpdatePowerBarManager(DeltaTime);
		currentscoremanager.UpdateCurrentScoreManager(player);
		if (leveluptarget.UpdateleveltargetManager(player, DeltaTime, gameovermanager.GameOver) && !gameovermanager.GameOver)
		{
			player.livestats.AddTKN();
			CurrentLevel++;
			currentscoremanager.SetNewWave(CurrentLevel);
			powerbar.ActivateNewLevelMessage(CurrentLevel);
			leveluptarget.SetNewLevel(player, eventholder);
		}
	}

	public void DrawEventHUDManager(SpriteBatch pointspritebatch)
	{
		countdownHUD.DrawCountdownManager(pointspritebatch);
		currentscoremanager.DrawCurrentScoreManager(pointspritebatch);
		leveluptarget.DrawleveltargetManager(pointspritebatch);
		powerbar.DrawPowerBarManager(pointspritebatch);
	}
}
