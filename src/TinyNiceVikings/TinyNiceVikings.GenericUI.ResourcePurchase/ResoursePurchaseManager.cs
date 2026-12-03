using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.LootUsage;

namespace TinyNiceVikings.GenericUI.ResourcePurchase;

internal class ResoursePurchaseManager
{
	public ItemFrame[] icons;

	public Vector2 vLocation;

	public bool CanAfford;

	private bool UsingInternalBuyButton;

	public ResoursePurchaseManager(LootList lootlist, Player player, bool ConstructInStarightLine)
	{
		float num = -1f;
		if (ConstructInStarightLine)
		{
			num = -2f;
			icons = new ItemFrame[5];
			UsingInternalBuyButton = false;
		}
		else
		{
			UsingInternalBuyButton = true;
			icons = new ItemFrame[6];
		}
		int itemCount = lootlist.GetItemCount(LootType.Gold);
		icons[0] = new ItemFrame(LootType.Gold, itemCount, player.inventory.GetItemCount(LootType.Gold));
		float num2 = (float)icons[0].itemframeBG.DrawRect.Width * icons[0].itemframeBG.scale;
		num2 += 3f;
		icons[0].vLocation = new Vector2(num2 * num, num2 * -0.5f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		num += 1f;
		itemCount = lootlist.GetItemCount(LootType.Wood);
		icons[1] = new ItemFrame(LootType.Wood, itemCount, player.inventory.GetItemCount(LootType.Wood));
		icons[1].vLocation = new Vector2(num2 * num, num2 * -0.5f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		num += 1f;
		itemCount = lootlist.GetItemCount(LootType.Cloth);
		icons[2] = new ItemFrame(LootType.Cloth, itemCount, player.inventory.GetItemCount(LootType.Cloth));
		icons[2].vLocation = new Vector2(num2 * num, num2 * -0.5f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		num += 1f;
		itemCount = lootlist.GetItemCount(LootType.Nails);
		icons[3] = new ItemFrame(LootType.Nails, itemCount, player.inventory.GetItemCount(LootType.Nails));
		if (ConstructInStarightLine)
		{
			icons[3].vLocation = new Vector2(num2 * num, num2 * -0.5f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		}
		else
		{
			icons[3].vLocation = new Vector2(num2 * -1f, num2 * 0.5f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		}
		num += 1f;
		itemCount = lootlist.GetItemCount(LootType.Rope);
		icons[4] = new ItemFrame(LootType.Rope, itemCount, player.inventory.GetItemCount(LootType.Rope));
		if (ConstructInStarightLine)
		{
			icons[4].vLocation = new Vector2(num2 * num, num2 * -0.5f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		}
		else
		{
			icons[4].vLocation = new Vector2(0f, num2 * 0.5f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		}
		num += 1f;
		if (!ConstructInStarightLine)
		{
			icons[5] = new ItemFrame(LootType.None, 0, 0);
			icons[5].vLocation = new Vector2(num2 * 1f, num2 * 0.5f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		}
		CanAfford = true;
		for (int i = 0; i < icons.Length - 1; i++)
		{
			if (!icons[i].CanAfford)
			{
				CanAfford = false;
			}
		}
		if (!ConstructInStarightLine)
		{
			icons[5].SetUpAffordability(CanAfford);
		}
	}

	public bool UpdateResoursePurchaseManager(Vector2 Offset, Player player, float DeltaTime)
	{
		bool result = false;
		if (Offset.X == 0f)
		{
			for (int i = 0; i < icons.Length; i++)
			{
				if (icons[i].UpdateItemFrame(player, Offset + vLocation, DeltaTime))
				{
					result = true;
				}
			}
		}
		return result;
	}

	public void DrawResoursePurchaseManager(SpriteBatch pointspirtebatch, Vector2 Offset)
	{
		for (int i = 0; i < icons.Length; i++)
		{
			icons[i].DrawItemFrame(pointspirtebatch, Offset + vLocation);
		}
	}
}
