using System.Collections.Generic;
using Microsoft.Xna.Framework;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.Economy;
using TinyNiceVikings.Gashapon.BlackHandGachaGenerator;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.LootUsage;

namespace TinyNiceVikings.TownMenu.MercenaryGacha.BarrysStuff;

internal class ResourceGachaDisplay
{
	private List<ResourceEntry> resources;

	private bool ChoosingResource;

	private GameObject ChoiceHeading;

	public ResourceGachaDisplay(bool IsForGold, bool ChooseResource = false)
	{
		resources = new List<ResourceEntry>();
		ChoosingResource = ChooseResource && !IsForGold;
		string text = string.Format(Localization.GetText(2736), 25);
		if (!IsForGold)
		{
			// The resource ball is a picker now: the row shows the fixed price
			// the player pays for the 80 units instead of a chance.
			text = EconomyData.BlackHandResourceCostHackSilver + " " + Localization.GetText(414);
			resources.Add(new ResourceEntry(LootType.Wood, "80 " + LootTypes.GetLootTypeToString(LootType.Wood) + " - " + text, 0));
			resources.Add(new ResourceEntry(LootType.Nails, "80 " + LootTypes.GetLootTypeToString(LootType.Nails) + " - " + text, 1));
			resources.Add(new ResourceEntry(LootType.Rope, "80 " + LootTypes.GetLootTypeToString(LootType.Rope) + " - " + text, 2));
			resources.Add(new ResourceEntry(LootType.Cloth, "80 " + LootTypes.GetLootTypeToString(LootType.Cloth) + " - " + text, 3));
		}
		else
		{
			text = string.Format(Localization.GetText(2736), 33);
			resources.Add(new ResourceEntry(LootType.Gold, BlackHandGacha.GoldRewardRare + " " + LootTypes.GetLootTypeToString(LootType.Gold) + " - " + text, 0));
			resources.Add(new ResourceEntry(LootType.Gold, BlackHandGacha.GoldRewardVeryRare + " " + LootTypes.GetLootTypeToString(LootType.Gold) + " - " + text, 1));
			resources.Add(new ResourceEntry(LootType.Gold, BlackHandGacha.GoldRewardUltraRare + " " + LootTypes.GetLootTypeToString(LootType.Gold) + " - " + text, 2));
		}
		if (ChoosingResource)
		{
			// The picker must look different from the plain info panel behind
			// the question mark, so it carries a SELECT heading.
			ChoiceHeading = new GameObject();
			ChoiceHeading.scale = 3f;
			ChoiceHeading.SetAllColours(ColourData.GoldTextColour);
		}
	}

	public LootType? UpdateResourceGachaDisplay(float DeltaTime, Player player)
	{
		for (int i = 0; i < resources.Count; i++)
		{
			resources[i].UpdateResourceEntry(DeltaTime);
		}
		if (!ChoosingResource)
		{
			return null;
		}
		for (int j = 0; j < resources.Count; j++)
		{
			if (resources[j].IsClicked(player))
			{
				return resources[j].loottype;
			}
		}
		return null;
	}

	public void Exit()
	{
		for (int i = 0; i < resources.Count; i++)
		{
			resources[i].Exit();
		}
	}

	public void DrawResourceGachaDisplay()
	{
		for (int i = 0; i < resources.Count; i++)
		{
			resources[i].DrawResourceEntry();
		}
		if (ChoosingResource)
		{
			TextFunctions.DrawJustifiedText(Localization.GetText(1246), ChoiceHeading.scale, new Vector2(512f, 30f), ChoiceHeading.GetColour(), ChoiceHeading.fAlpha, AssetContainer.RevisedPixelFont, AssetContainer.pointspritebatch, DrawWithDropShadow: false, Uppercase: true);
		}
	}
}
