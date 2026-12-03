using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.LootUsage;

namespace TinyNiceVikings.TownMenu.MessageDisplay.PVP_RemoteGame;

internal class RemoteVictoryAgainstYouDisplayManager
{
	private LootIconManager looticonmanager;

	private LootTextManager loottextmanager;

	private bool WasNemesis;

	public RemoteVictoryAgainstYouDisplayManager(LootType loottype, int LootCountTaken, int NewCount, int OldCount, string PlayerName, string AllyName, bool _WasNemesis)
	{
		WasNemesis = _WasNemesis;
		loottextmanager = new LootTextManager(loottype, LootCountTaken, NewCount, OldCount, PlayerName, AllyName, WasNemesis);
		looticonmanager = new LootIconManager(loottype);
	}

	public bool UpdateRemoteVictoryAgainstYouDisplayManager(float DeltaTime, Player player)
	{
		looticonmanager.UpdateLootIconManager(DeltaTime);
		return loottextmanager.UpdateLootTextManager(DeltaTime, player);
	}

	public void DrawRemoteVictoryAgainstYouDisplayManager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		looticonmanager.DrawLootIconManager(pointspritebatch, Offset + new Vector2(0f, 50f));
		loottextmanager.DrawLootTextManager(pointspritebatch, Offset);
	}
}
