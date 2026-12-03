using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.LootUsage;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.CloudSave.SaveComparison.PlayerInfoPieces;

internal class LootEntryForCompare : GameObject
{
	private GameObject Text;

	private string TextToWrite;

	public LootEntryForCompare(LootType loottype, int Count, int Index)
	{
		DrawRect = LootTypes.GetLootTypeToRectangle(loottype);
		SetDrawOriginToCentre();
		scale = 3f;
		vLocation.X = 100 + Index * 108;
		vLocation.X += 20f;
		TextToWrite = "x" + Count;
		Text = new GameObject();
		Text.SetAllColours(ColourData.GoldTextColour);
		Text.scale = AssetContainer.TextBoxTextSize;
		Text.vLocation.X = 90f;
	}

	public void DrawLootEntryForCompare(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Text.vLocation.X = 50f;
		Draw(pointspritebatch, AssetContainer.UISheet, Offset);
		TextFunctions.DrawJustifiedText(TextToWrite, Text.scale, Offset + vLocation + Text.vLocation, Text.GetColour(), Text.fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch);
	}
}
