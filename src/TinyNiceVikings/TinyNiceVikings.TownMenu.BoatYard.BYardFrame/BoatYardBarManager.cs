using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Boats;
using TinyNiceVikings.Economy;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.LootUsage;

namespace TinyNiceVikings.TownMenu.BoatYard.BYardFrame;

internal class BoatYardBarManager
{
	private UI_Bar[] uibar;

	private NumberDisplayForBar[] NumberDisplayStrings;

	private UI_Bar[] Overlaybars;

	private Vector2 Position;

	public bool AllAvailableBoatsPurchased;

	private string GoldCost;

	private Color GoldCostCLR;

	public BoatYardBarManager(bool IsNewBoatNotSeat, PlayerBoatData playerboatdata, PlayerInventory inventory)
	{
		CostInfo costInfo;
		if (IsNewBoatNotSeat)
		{
			AllAvailableBoatsPurchased = false;
			costInfo = BoatCosts.GetNextBoatCosts(playerboatdata, out var nextboattype);
			if (nextboattype == BoatType.Count)
			{
				AllAvailableBoatsPurchased = true;
			}
		}
		else
		{
			costInfo = BoatCosts.GetCostForSeat(playerboatdata.ThisBoatType);
		}
		GoldCost = costInfo.CostInGold.ToString() ?? "";
		GoldCostCLR = new Color(ColourData.GoldTextColour.X, ColourData.GoldTextColour.Y, ColourData.GoldTextColour.Z);
		if (costInfo.CostInGold > inventory.GetItemCount(LootType.Gold))
		{
			GoldCostCLR = new Color(ColourData.GoldTextColour.X, ColourData.GoldTextColour.Y * 0.5f, ColourData.GoldTextColour.Z * 0f);
		}
		float scale = costInfo.GetScale(UseGold: false);
		uibar = new UI_Bar[4];
		Overlaybars = new UI_Bar[4];
		NumberDisplayStrings = new NumberDisplayForBar[4];
		for (int i = 0; i < 4; i++)
		{
			uibar[i] = new UI_Bar(SceneData.PixelScale, new Vector2(75f, 5f), Game1.WHitePixelRect, new Vector2(105f, 0f));
			uibar[i].vLocation.Y += (float)(i * 9) * SceneData.PixelScale;
			ColourData.SetTanBar(uibar[i]);
			float valueForBarsInShop = costInfo.GetValueForBarsInShop(i, scale);
			uibar[i].SetFullness(valueForBarsInShop);
			uibar[i].vLocation.Y *= Sengine.ScreenRatioUpwardsMultiplier.Y;
			NumberDisplayStrings[i] = new NumberDisplayForBar(costInfo, inventory, i);
			Overlaybars[i] = new UI_Bar(SceneData.PixelScale, new Vector2(75f, 5f), Game1.WHitePixelRect, new Vector2(105f, 0f));
			Overlaybars[i].vLocation.Y += (float)(i * 9) * SceneData.PixelScale;
			ColourData.SetGreenBar(Overlaybars[i]);
			Overlaybars[i].SetFullness(costInfo.GetProgressValueForBarsInShop(i, scale, inventory));
			Overlaybars[i].vLocation.Y *= Sengine.ScreenRatioUpwardsMultiplier.Y;
		}
		if (IsNewBoatNotSeat)
		{
			Position = new Vector2(0f, 87f);
		}
		else
		{
			Position = new Vector2(0f, 220f);
		}
		Position.Y *= Sengine.ScreenRatioUpwardsMultiplier.Y;
	}

	public void UpdateBoatYardBarManager()
	{
	}

	public void DrawBoatYardBarManager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		for (int i = 0; i < uibar.Length; i++)
		{
			uibar[i].DrawUI_Bar(pointspritebatch, Offset + Position, AssetContainer.SpriteSheet);
			if (!AllAvailableBoatsPurchased)
			{
				Overlaybars[i].DrawUI_Bar(pointspritebatch, Offset + Position, AssetContainer.SpriteSheet, SkipDrawFrame: true);
				NumberDisplayStrings[i].DrawNumberDisplayForBar(Overlaybars[i].vLocation + Offset + Position, pointspritebatch);
			}
		}
		TextFunctions.DrawTextWithDropShadow(GoldCost, 3f, Offset + Position + new Vector2(-185f, 45f * Sengine.ScreenRatioUpwardsMultiplier.Y), GoldCostCLR, 1f, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
	}
}
