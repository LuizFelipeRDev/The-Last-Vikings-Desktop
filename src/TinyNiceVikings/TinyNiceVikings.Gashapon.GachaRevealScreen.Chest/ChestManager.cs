using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Gashapon.BlackHandGachaGenerator;
using TinyNiceVikings.Gashapon.GachaRevealScreen.Chest.ItemGet;

namespace TinyNiceVikings.Gashapon.GachaRevealScreen.Chest;

internal class ChestManager
{
	public ItemGetManager itemgetmanager;

	private ChestGFX chestgfx;

	public ChestManager(GachaPair gachapair)
	{
		chestgfx = new ChestGFX(gachapair);
		itemgetmanager = new ItemGetManager(gachapair);
	}

	public void StartLerpyExit()
	{
		itemgetmanager.StartLerpyExit();
	}

	public void UpdateChestManager(float DeltaTime, Player player)
	{
		if (chestgfx.UpdateChestGFX(DeltaTime))
		{
			itemgetmanager.ActivateItemGetManager();
		}
		itemgetmanager.UpdateIconGetManager(DeltaTime);
		if (!itemgetmanager.IsComplete)
		{
		}
	}

	public void DrawChestManager(SpriteBatch pointspritebatch, Vector2 Position, Vector2 ExitXOffset)
	{
		itemgetmanager.DrawIconsGetManager(pointspritebatch, Position, ExitXOffset);
		chestgfx.DrawChestGFX(pointspritebatch, Position);
	}
}
