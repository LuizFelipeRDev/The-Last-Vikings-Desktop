using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.LootUsage;
using TinyNiceVikings.TownMenu.LootVault.GridPlacement;

namespace TinyNiceVikings.TownMenu.LootVault.LootLayout;

internal class LootLayoutManager
{
	private PlacementManager placementmanager;

	public List<LootItem> lootitem;

	private LootLayoutCounter lootlayoutcounter;

	private bool PVPDetonationsActive;

	private static int lootLayout_RNG_Seed = Guid.NewGuid().GetHashCode();

	private static int[] prevNumBoxesToConvertToGhost = new int[5];

	public LootLayoutManager(PlayerInventory invnetorytolayout)
	{
		Game1.Rnd = new Random(lootLayout_RNG_Seed);
		lootitem = new List<LootItem>();
		placementmanager = new PlacementManager(SceneData.LootvaultWidth, SceneData.LootHeight);
		lootlayoutcounter = new LootLayoutCounter(invnetorytolayout);
		SetupGhostLoot(invnetorytolayout);
		PVPDetonationsActive = false;
		Game1.Rnd = new Random();
	}

	private void SetupGhostLoot(PlayerInventory invnetorytolayout)
	{
		if (!FlagSettings.LootItemGhostComponentEnabled)
		{
			return;
		}
		int[] array = new int[5];
		LootType[] array2 = new LootType[5]
		{
			LootType.Gold,
			LootType.Wood,
			LootType.Nails,
			LootType.Cloth,
			LootType.Rope
		};
		for (int i = 0; i < lootlayoutcounter.TotalBoxes; i++)
		{
			LootItem lootItem = new LootItem(lootlayoutcounter.GetTypeOfLootWillCountDownOnlyOnce_UseWisely(), placementmanager.getNewPlacementPosition());
			for (int j = 0; j < array2.Length; j++)
			{
				if (lootItem.This_loottype == array2[j])
				{
					array[j]++;
				}
			}
			lootitem.Add(lootItem);
		}
		for (int k = 0; k < array.Length; k++)
		{
			int itemCount = invnetorytolayout.GetItemCount(array2[k]);
			int itemCount2 = invnetorytolayout.InvisibleLootlist.GetItemCount(array2[k]);
			int num = itemCount + itemCount2;
			float num2 = (float)itemCount2 / (float)num * (float)array[k];
			if (!(num2 > 0f))
			{
				continue;
			}
			if (1E-45f < num2 && num2 < 1f)
			{
				num2 = 1f;
			}
			else if ((float)(array[k] - 1) < num2)
			{
				num2 = array[k] - 1;
			}
			List<int> list = new List<int>();
			for (int l = 0; l < lootitem.Count; l++)
			{
				if (lootitem[l].This_loottype == array2[k])
				{
					list.Add(l);
				}
			}
			int num3 = (int)num2;
			if (num3 > prevNumBoxesToConvertToGhost[k])
			{
				for (int m = 0; m < prevNumBoxesToConvertToGhost[k]; m++)
				{
					lootitem[list[m]].SetAsGhost(Instant: true, m);
					lootitem[list[m]].UpdateLootItemGhostComponent(0.05f);
				}
				for (int n = prevNumBoxesToConvertToGhost[k]; n < num3; n++)
				{
					lootitem[list[n]].SetAsGhost(Instant: false, n);
				}
			}
			else
			{
				for (int num4 = 0; num4 < num3; num4++)
				{
					lootitem[list[num4]].SetAsGhost(Instant: true, num4);
					lootitem[list[num4]].UpdateLootItemGhostComponent(0.05f);
				}
			}
			prevNumBoxesToConvertToGhost[k] = num3;
		}
	}

	public void StartSelectiveDetonation(LootType loottype, float PercentOfTotalToDestroy)
	{
		float num = 0f;
		foreach (LootItem item in lootitem)
		{
			if (item.This_loottype == loottype)
			{
				num += 1f;
			}
		}
		int num2 = (int)(num / PercentOfTotalToDestroy);
		if (num2 == 0 && num > 0f)
		{
			num2 = 1;
		}
		else if ((float)num2 == num && PercentOfTotalToDestroy != 1f)
		{
			num2 = (int)(num - 1f);
		}
		foreach (LootItem item2 in lootitem)
		{
			if (item2.This_loottype == loottype)
			{
				item2.DestroyThisPiece();
			}
		}
	}

	public void StartDetonation(PVPDrop PVPDroptypeToDetonate)
	{
		PVPDetonationsActive = true;
		LootType pVPDropToLootType = LootTypes.GetPVPDropToLootType(PVPDroptypeToDetonate);
		foreach (LootItem item in lootitem)
		{
			if (item.This_loottype == pVPDropToLootType)
			{
				item.DestroyThisPiece();
			}
		}
	}

	public void UpdateLootLayoutManager(float DeltaTime, List<LootExplodeEffect> lootexplosions)
	{
		foreach (LootItem item in lootitem)
		{
			item.UpdateLootItemGhostComponent(DeltaTime);
		}
		if (!PVPDetonationsActive)
		{
			return;
		}
		foreach (LootItem item2 in lootitem)
		{
			if (!item2.UpdateLootItemForExplodionLoot(DeltaTime, lootitem))
			{
				continue;
			}
			Vector2 vLocation = item2.vLocation;
			vLocation.Y -= item2.scale * (float)item2.DrawRect.Height * 0.5f;
			bool flag = false;
			for (int i = 0; i < lootexplosions.Count; i++)
			{
				if (!flag)
				{
					flag = lootexplosions[i].TryToSpawnExplosion(vLocation, item2.Z_Depth);
				}
			}
		}
	}

	public void DrawLootLayoutManager(SpriteBatch pointspritebatch)
	{
		foreach (LootItem item in lootitem)
		{
			item.DrawLootItem(pointspritebatch);
		}
	}
}
