using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Gashapon.BlackHandGachaGenerator;

namespace TinyNiceVikings.Gashapon.GachaRevealScreen.Chest.ItemGet;

internal class ItemGetManager
{
	private ItemGetText itemgettext;

	public ItemGFX itemgfx;

	private bool Active;

	public bool IsComplete;

	public ItemGetManager(GachaPair gachapair)
	{
		itemgettext = new ItemGetText(gachapair);
		itemgfx = new ItemGFX(gachapair);
		IsComplete = false;
	}

	public void StartLerpyExit()
	{
		itemgettext.StartLerpyExit();
	}

	public void ActivateItemGetManager()
	{
		Active = true;
		itemgettext.ActivateTextDrop();
	}

	public void UpdateIconGetManager(float DeltaTime)
	{
		if (Active)
		{
			itemgettext.UpdateItemGetText(DeltaTime);
			itemgfx.updateItemGFX(DeltaTime);
			if (itemgfx.plerperPosition.CurrentValue == 1f)
			{
				IsComplete = true;
			}
		}
	}

	public void DrawIconsGetManager(SpriteBatch pointspritebatch, Vector2 Position, Vector2 ExitXOffset)
	{
		if (Active)
		{
			itemgettext.DrawItemGetText(pointspritebatch, ExitXOffset);
			itemgfx.DrawItemGFX(pointspritebatch, Position);
		}
	}
}
