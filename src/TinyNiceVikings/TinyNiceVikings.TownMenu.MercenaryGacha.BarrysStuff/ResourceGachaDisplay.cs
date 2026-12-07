using System.Collections.Generic;
using SEngine.Localization;
using TinyNiceVikings.Gashapon.BlackHandGachaGenerator;
using TinyNiceVikings.LootUsage;

namespace TinyNiceVikings.TownMenu.MercenaryGacha.BarrysStuff;

internal class ResourceGachaDisplay
{
	private List<ResourceEntry> resources;

	public ResourceGachaDisplay(bool IsForGold)
	{
		resources = new List<ResourceEntry>();
		string text = string.Format(Localization.GetText(2736), 25);
		if (!IsForGold)
		{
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
	}

	public void UpdateResourceGachaDisplay(float DeltaTime)
	{
		for (int i = 0; i < resources.Count; i++)
		{
			resources[i].UpdateResourceEntry(DeltaTime);
		}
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
	}
}
