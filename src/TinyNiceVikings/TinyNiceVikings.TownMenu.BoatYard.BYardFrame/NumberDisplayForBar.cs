using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Economy;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.LootUsage;

namespace TinyNiceVikings.TownMenu.BoatYard.BYardFrame;

internal class NumberDisplayForBar : GameObject
{
	private string TextToDisplay;

	public NumberDisplayForBar(CostInfo cost, PlayerInventory inventory, int Index)
	{
		scale = 3f;
		int num = 0;
		int num2 = 0;
		switch (Index)
		{
		case 0:
			num = cost.CostInWood;
			num2 = inventory.GetItemCount(LootType.Wood);
			break;
		case 1:
			num = cost.CostInCloth;
			num2 = inventory.GetItemCount(LootType.Cloth);
			break;
		case 2:
			num = cost.CostInNails;
			num2 = inventory.GetItemCount(LootType.Nails);
			break;
		case 3:
			num = cost.CostInRopes;
			num2 = inventory.GetItemCount(LootType.Rope);
			break;
		}
		TextToDisplay = num2 + "/" + num;
		SetAllColours(ColourData.GreyTextColour.X, ColourData.GreyTextColour.Y, ColourData.GreyTextColour.Z);
		SetAllColours(0.8f, 0.8f, 0.8f);
		if (num > num2)
		{
			SetAllColours(0.9f, 0.6f, 0.6f);
		}
	}

	public void UpdateNumberDisplayForBar()
	{
	}

	public void DrawNumberDisplayForBar(Vector2 Offset, SpriteBatch pointspritebatch)
	{
		TextFunctions.DrawJustifiedText(TextToDisplay, scale, Offset, GetColour(), fAlpha, AssetContainer.PixelFont, pointspritebatch);
	}
}
