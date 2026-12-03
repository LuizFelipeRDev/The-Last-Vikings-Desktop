using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.Icons;
using TinyNiceVikings.LootUsage;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.PremiumCurrency;

internal class HacksilverAndLootBarDisplay : GameObject
{
	private Dictionary<IconData.SPRITE, UIIconAndLabel> lootLabels = new Dictionary<IconData.SPRITE, UIIconAndLabel>
	{
		{
			IconData.SPRITE.HACKSILVER_SMALL,
			new UIIconAndLabel(IconData.SPRITE.HACKSILVER_SMALL)
		},
		{
			IconData.SPRITE.COINS,
			new UIIconAndLabel(IconData.SPRITE.COINS)
		},
		{
			IconData.SPRITE.WOOD_SMALL,
			new UIIconAndLabel(IconData.SPRITE.WOOD_SMALL)
		},
		{
			IconData.SPRITE.CLOTH_SMALL,
			new UIIconAndLabel(IconData.SPRITE.CLOTH_SMALL)
		},
		{
			IconData.SPRITE.NAIL_SMALL,
			new UIIconAndLabel(IconData.SPRITE.NAIL_SMALL)
		},
		{
			IconData.SPRITE.ROPE_SMALL,
			new UIIconAndLabel(IconData.SPRITE.ROPE_SMALL)
		}
	};

	private GameObject bgFrame;

	private bool premiumDisplayMode;

	private float totalIconAndLabelWidth = 0f;

	public HacksilverAndLootBarDisplay(Player player, bool _premiumDisplayMode = false)
	{
		bgFrame = new GameObject();
		bgFrame.DrawRect = new Rectangle(194, 147, 95, 24);
		bgFrame.scale = SceneData.PixelScale;
		UpdateHacksilverAndLootDisplay(player);
		premiumDisplayMode = _premiumDisplayMode;
		totalIconAndLabelWidth = (float)(150 * (lootLabels.Count - 1)) + lootLabels.First().Value.Width + 25f;
	}

	public void UpdateHacksilverAndLootDisplay(Player player)
	{
		PlayerInventory inventory = player.inventory;
		lootLabels[IconData.SPRITE.HACKSILVER_SMALL].label = inventory.Gipc().ToString();
		lootLabels[IconData.SPRITE.COINS].label = inventory.GetItemCount(LootType.Gold).ToString();
		lootLabels[IconData.SPRITE.WOOD_SMALL].label = inventory.GetItemCount(LootType.Wood).ToString();
		lootLabels[IconData.SPRITE.CLOTH_SMALL].label = inventory.GetItemCount(LootType.Cloth).ToString();
		lootLabels[IconData.SPRITE.NAIL_SMALL].label = inventory.GetItemCount(LootType.Nails).ToString();
		lootLabels[IconData.SPRITE.ROPE_SMALL].label = inventory.GetItemCount(LootType.Rope).ToString();
	}

	public void DrawHacksilverAndLootDisplay(SpriteBatch pointspritebatch, Vector2 offset)
	{
		if (!premiumDisplayMode)
		{
			bgFrame.Draw(pointspritebatch, AssetContainer.UISheet, offset + new Vector2(-10f, -6f), new Vector2(9.5f, 2.9f));
			Vector2 vector = new Vector2(150f, 0f);
			{
				foreach (KeyValuePair<IconData.SPRITE, UIIconAndLabel> lootLabel in lootLabels)
				{
					lootLabel.Value.DrawIconAndLabel(pointspritebatch, offset);
					offset += vector;
				}
				return;
			}
		}
		float x = Sengine.ReferenceScreenRes.X / (float)bgFrame.DrawRect.Width;
		bgFrame.Draw(pointspritebatch, AssetContainer.UISheet, offset + new Vector2(-10f, -6f), new Vector2(x, 2.9f));
		offset.X += (Sengine.ReferenceScreenRes.X - totalIconAndLabelWidth) / 2f;
		Vector2 vector2 = new Vector2(150f, 0f);
		foreach (KeyValuePair<IconData.SPRITE, UIIconAndLabel> lootLabel2 in lootLabels)
		{
			lootLabel2.Value.DrawIconAndLabel(pointspritebatch, offset);
			offset += vector2;
		}
	}
}
