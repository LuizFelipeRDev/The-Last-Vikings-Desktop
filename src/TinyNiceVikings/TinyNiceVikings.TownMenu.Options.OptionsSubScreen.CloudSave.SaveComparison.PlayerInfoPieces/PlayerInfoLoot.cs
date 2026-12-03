using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.LootUsage;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.CloudSave.SaveComparison.PlayerInfoPieces;

internal class PlayerInfoLoot
{
	private LootEntryForCompare[] lootentries;

	private HackSilver hacksliver;

	private GameObject TextOb;

	private string Text;

	public PlayerInfoLoot(Player player)
	{
		hacksliver = new HackSilver(3f);
		hacksliver.vLocation.X = 156f;
		TextOb = new GameObject();
		TextOb.vLocation.X = 300f;
		TextOb.SetAllColours(ColourData.GoldTextColour);
		TextOb.scale = AssetContainer.TextScaleFour;
		Text = "x" + player.inventory.Gipc(VallidateValue: true);
		lootentries = new LootEntryForCompare[4];
		lootentries[0] = new LootEntryForCompare(LootType.Wood, player.inventory.GetItemCount(LootType.Wood), 0);
		lootentries[1] = new LootEntryForCompare(LootType.Rope, player.inventory.GetItemCount(LootType.Rope), 1);
		lootentries[2] = new LootEntryForCompare(LootType.Cloth, player.inventory.GetItemCount(LootType.Cloth), 2);
		lootentries[3] = new LootEntryForCompare(LootType.Nails, player.inventory.GetItemCount(LootType.Nails), 3);
	}

	public void UpdatePlayerInfoLoot(float DeltaTime)
	{
		hacksliver.UpdateHackSilver(DeltaTime);
	}

	public void DrawPlayerInfoLoot(SpriteBatch pointspritebatch, ref Vector2 Offset)
	{
		Offset.Y += 40f;
		hacksliver.vLocation.X = 180f;
		TextOb.vLocation.X = 80f;
		TextOb.vLocation.Y = 7f;
		hacksliver.DrawHackSilver(pointspritebatch, Offset);
		TextFunctions.DrawJustifiedText(Text, TextOb.scale, Offset + TextOb.vLocation + hacksliver.vLocation, TextOb.GetColour(), TextOb.fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch);
		Offset.Y += 70f;
		float x = Offset.X;
		Offset.X -= 40f;
		for (int i = 0; i < lootentries.Length; i++)
		{
			lootentries[i].DrawLootEntryForCompare(pointspritebatch, Offset);
		}
		Offset.Y += 70f;
		Offset.X = x;
	}
}
