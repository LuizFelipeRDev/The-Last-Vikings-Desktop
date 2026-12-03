using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.MapViewer.Waves.Icons;

internal class ItemBubbleShield : GameObject
{
	internal static Rectangle BubbleRect = new Rectangle(653, 140, 25, 25);

	public ItemBubbleShield(RelicStatus relisstatus)
	{
		bActive = false;
		if (relisstatus != null && relisstatus.ThisTownStatus == TOWNSTATUS.Held)
		{
			bActive = true;
			DrawRect = BubbleRect;
			scale = 3f;
			SetDrawOriginToCentre();
		}
	}

	public void UpdateItemBubbleShield()
	{
	}

	public void DrawItemBubbleShield(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		if (bActive)
		{
			Draw(pointspritebatch, AssetContainer.UISheet, Offset);
		}
	}
}
