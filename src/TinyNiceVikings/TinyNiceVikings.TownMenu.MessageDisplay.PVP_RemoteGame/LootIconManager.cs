using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Gashapon.BlackHandGachaGenerator;
using TinyNiceVikings.Gashapon.GachaRevealScreen.Chest.ItemGet;
using TinyNiceVikings.LootUsage;

namespace TinyNiceVikings.TownMenu.MessageDisplay.PVP_RemoteGame;

internal class LootIconManager
{
	private ItemGetManager itemgetmanager;

	public LootIconManager(LootType loottype)
	{
		GachaPair gachaPair = new GachaPair();
		gachaPair.SetGachaType(GACHATYPE.Resource);
		gachaPair.loottype = loottype;
		itemgetmanager = new ItemGetManager(gachaPair);
		itemgetmanager.ActivateItemGetManager();
		itemgetmanager.itemgfx.TargetScale = 8f;
	}

	public void UpdateLootIconManager(float DeltaTime)
	{
		itemgetmanager.UpdateIconGetManager(DeltaTime);
	}

	public void DrawLootIconManager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		itemgetmanager.DrawIconsGetManager(pointspritebatch, Offset + new Vector2(512f, 300f), Vector2.Zero);
	}
}
