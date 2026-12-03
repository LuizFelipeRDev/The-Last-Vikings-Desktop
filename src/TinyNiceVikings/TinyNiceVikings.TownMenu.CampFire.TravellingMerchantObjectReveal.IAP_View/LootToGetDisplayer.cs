using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Gashapon;
using TinyNiceVikings.Gashapon.GashaponCalculator;
using TinyNiceVikings.LootUsage;
using TinyNiceVikings.VikingCharacters.VillagePeople.TravellingMerchent;

namespace TinyNiceVikings.TownMenu.CampFire.TravellingMerchantObjectReveal.IAP_View;

internal class LootToGetDisplayer
{
	private GashaponMiniFrame[] miniframes;

	private StuffBar_ForIAP frame;

	private Vector2 MainLocation;

	public LootToGetDisplayer(TravellingGuyMessageDisplayHandler displayhandler)
	{
		MainLocation = new Vector2(0f, 300f);
		frame = new StuffBar_ForIAP();
		int num = 0;
		if (displayhandler.PremiumCurrency > 0)
		{
			num = 1;
		}
		miniframes = new GashaponMiniFrame[displayhandler.lootlist.lootentries.Count + num];
		if (displayhandler.PremiumCurrency > 0)
		{
			GachaGen gachagen = new GachaGen
			{
				MoneyCount = displayhandler.PremiumCurrency
			};
			miniframes[0] = new GashaponMiniFrame(GashaponCategories.PC, gachagen);
		}
		for (int i = num; i < miniframes.Length; i++)
		{
			GashaponCategories gachaponCategory = GashaponCategories.LootDrop;
			GachaGen gachaGen = new GachaGen
			{
				LootCount = displayhandler.lootlist.lootentries[i - num].GetPieceCount()
			};
			switch (displayhandler.lootlist.lootentries[i - num].loottype)
			{
			case LootType.Wood:
				gachaGen.loottypedrop = LootType.Wood;
				break;
			case LootType.Cloth:
				gachaGen.loottypedrop = LootType.Cloth;
				break;
			case LootType.Nails:
				gachaGen.loottypedrop = LootType.Nails;
				break;
			case LootType.Rope:
				gachaGen.loottypedrop = LootType.Rope;
				break;
			case LootType.heroSoul:
				gachaGen.loottypedrop = LootType.heroSoul;
				break;
			case LootType.Pet:
				gachaGen.loottypedrop = LootType.Pet;
				break;
			}
			if (displayhandler.lootlist.lootentries[i - num].loottype == LootType.Gold)
			{
				gachaponCategory = GashaponCategories.Gold;
				gachaGen.MoneyCount = displayhandler.lootlist.lootentries[i - num].GetPieceCount();
				gachaGen.moneydroptype = MoneyDrop.MoneyPlenty;
			}
			miniframes[i] = new GashaponMiniFrame(gachaponCategory, gachaGen);
		}
		int num2 = 80;
		float num3 = 512 - (miniframes.Length - 1) * num2;
		for (int j = 0; j < miniframes.Length; j++)
		{
			miniframes[j].ForceStopForIAP();
			miniframes[j].vLocation.X = num3 + (float)(j * num2 * 2);
		}
	}

	public void UpdateLootToGetDisplay(float DeltaTime)
	{
		for (int i = 0; i < miniframes.Length; i++)
		{
			miniframes[i].UpdateMiniFrame(DeltaTime, MainLocation);
		}
	}

	public void DrawLootToGetDisplayer(Vector2 Offset, SpriteBatch pointspritebatch)
	{
		frame.DrawStuffBar_ForIAP(MainLocation + Offset + new Vector2(0f, 10f), pointspritebatch);
		for (int i = 0; i < miniframes.Length; i++)
		{
			miniframes[i].DrawMiniFrame(pointspritebatch, MainLocation + Offset);
		}
	}
}
