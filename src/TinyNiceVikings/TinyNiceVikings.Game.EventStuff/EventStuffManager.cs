using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Annalytics.gpgs;
using TinyNiceVikings.Events.CurrentEvent;
using TinyNiceVikings.Game.AttackButton;
using TinyNiceVikings.Game.Events.HUD;
using TinyNiceVikings.Game.RowBar;

namespace TinyNiceVikings.Game.EventStuff;

internal class EventStuffManager
{
	private EventHUDManager eventHUDmanager;

	public EventStuffManager(Player player, EventHolder eventholder)
	{
		Gpgs_Events.StartedEvent(player, eventholder);
		eventHUDmanager = new EventHUDManager(player, eventholder);
		player.evemtstamina.UseStamina(1);
	}

	public void UpdateEventStuffManager(float DeltaTime, Player player, GaneOverHandler gameovermanager, RowBarManager rowbarmanager, AttackButtonManager attackbuttonmanager, EventHolder eventholder)
	{
		eventHUDmanager.UpdateEventHUDManager(DeltaTime, player, gameovermanager, rowbarmanager, attackbuttonmanager, eventholder);
	}

	public void DrawEventStuffManager(SpriteBatch pointspritebatch)
	{
		eventHUDmanager.DrawEventHUDManager(pointspritebatch);
	}
}
