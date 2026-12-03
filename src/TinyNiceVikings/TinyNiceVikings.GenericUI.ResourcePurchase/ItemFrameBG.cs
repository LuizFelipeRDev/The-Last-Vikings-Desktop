using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Objects;
using TinyNiceVikings.LootUsage;

namespace TinyNiceVikings.GenericUI.ResourcePurchase;

internal class ItemFrameBG : GameObject
{
	private static GameObject BUYBG;

	private bool UseBuYBG;

	public ItemFrameBG(float _Scale, LootType loottype)
	{
		DrawRect = new Rectangle(196, 503, 40, 40);
		if (loottype == LootType.None)
		{
			DrawRect = new Rectangle(185, 462, 40, 40);
			UseBuYBG = true;
		}
		scale = _Scale;
		SetDrawOriginToCentre();
		if (BUYBG == null)
		{
			BUYBG = new GameObject();
			BUYBG.DrawRect = Game1.WHitePixelRect;
			BUYBG.scale = 37f * scale;
			BUYBG.SetDrawOriginToCentre();
		}
	}

	public void SetUpAffordability(bool CanAfford)
	{
		if (CanAfford)
		{
			BUYBG.SetAllColours(ColourData.DarkGreen);
		}
		else
		{
			BUYBG.SetAllColours(ColourData.DarkRed);
		}
	}

	public void DrawItemFrameBG(SpriteBatch pointspritebatch, Vector2 Position, bool CanBuy)
	{
		if (UseBuYBG)
		{
			if (CanBuy)
			{
				BUYBG.fAlpha = 0.7f + 0.2f * FlashingAlpha.Fast.fAlpha;
			}
			else
			{
				BUYBG.fAlpha = 1f;
			}
			BUYBG.Draw(pointspritebatch, AssetContainer.SpriteSheet, Position);
		}
		Draw(pointspritebatch, AssetContainer.UISheetThree, Position);
	}
}
