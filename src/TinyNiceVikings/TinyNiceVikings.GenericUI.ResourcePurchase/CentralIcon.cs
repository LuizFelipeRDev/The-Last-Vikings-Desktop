using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.LootUsage;

namespace TinyNiceVikings.GenericUI.ResourcePurchase;

internal class CentralIcon : GameObject
{
	public CentralIcon(LootType loottype, float _Scale)
	{
		scale = _Scale;
		switch (loottype)
		{
		case LootType.Gold:
			DrawRect = new Rectangle(226, 489, 9, 6);
			break;
		case LootType.Rope:
			DrawRect = new Rectangle(226, 482, 8, 6);
			break;
		case LootType.Nails:
			DrawRect = new Rectangle(226, 475, 6, 6);
			break;
		case LootType.Cloth:
			DrawRect = new Rectangle(226, 468, 10, 6);
			break;
		case LootType.Wood:
			DrawRect = new Rectangle(226, 462, 10, 5);
			break;
		}
		SetDrawOriginToCentre();
		vLocation.X -= 12f * scale;
	}

	public void DrawContralIcon(SpriteBatch pointspritebatch, Vector2 Position)
	{
		Draw(pointspritebatch, AssetContainer.UISheetThree, Position);
	}
}
