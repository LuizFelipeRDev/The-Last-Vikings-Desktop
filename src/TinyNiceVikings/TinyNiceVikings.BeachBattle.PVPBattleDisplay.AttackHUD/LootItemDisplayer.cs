using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Lerp;
using TinyNiceVikings.Gashapon.BlackHandGachaGenerator;
using TinyNiceVikings.Gashapon.GachaRevealScreen.Chest.ItemGet;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.LootUsage;
using TinyNiceVikings.PVPRaid.BattleScreen.NemesisBattle;

namespace TinyNiceVikings.BeachBattle.PVPBattleDisplay.AttackHUD;

internal class LootItemDisplayer
{
	public ItemGFX itemgfx;

	private LerpHandler_Float lerper;

	private string TextToDrawZero;

	private string TextToDrawOne;

	private string TextToDrawTwo;

	private GameObject TextObj;

	private List<PopLerper> poplerpers;

	private List<float> timers;

	public LootItemDisplayer(NemesisInventoryManager nemesisinventory, int OriginalCount, int NewCount)
	{
		GachaPair gachaPair = new GachaPair
		{
			loottype = nemesisinventory.loottypetaken,
			CountOrIndex = nemesisinventory.OriginalCount - nemesisinventory.NewCount
		};
		if (gachaPair.loottype != LootType.Gold)
		{
			gachaPair.SetGachaType(GACHATYPE.Resource);
		}
		itemgfx = new ItemGFX(gachaPair);
		itemgfx.vLocation = new Vector2(768f, 400f);
		itemgfx.TargetScale = 5f;
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, -1024f, 0f, 3f);
		TextToDrawTwo = " ";
		TextToDrawZero = Game1.NemesisPercentX4 / 4 + "% " + LootTypes.GetLootTypeToString(nemesisinventory.loottypetaken) + " Lost";
		if (OriginalCount == 0)
		{
			TextToDrawOne = "Luckily, you had no " + LootTypes.GetLootTypeToString(nemesisinventory.loottypetaken) + " to lose!";
		}
		else if (OriginalCount == NewCount)
		{
			TextToDrawOne = "Luckily, you lost 0 " + LootTypes.GetLootTypeToString(nemesisinventory.loottypetaken) + "!";
		}
		else
		{
			TextToDrawOne = OriginalCount - NewCount + " Lost " + LootTypes.GetLootTypeToString(nemesisinventory.loottypetaken) + " of " + OriginalCount;
			TextToDrawTwo = "Total remaining " + LootTypes.GetLootTypeToString(nemesisinventory.loottypetaken) + ": " + NewCount;
		}
		poplerpers = new List<PopLerper>();
		timers = new List<float>();
		for (int i = 0; i < 3; i++)
		{
			poplerpers.Add(new PopLerper());
			timers.Add(0.6f + (float)i * 0.2f);
		}
		TextObj = new GameObject();
		TextObj.scale = AssetContainer.TextScaleFour;
		TextObj.SetAllColours(ColourData.GoldTextColour);
		TextObj.vLocation = new Vector2(0f, 100f);
	}

	public void UpdateLootItemDisplayer(float DeltaTime)
	{
		lerper.UpdateLerpHandler(DeltaTime);
		for (int i = 0; i < poplerpers.Count; i++)
		{
			timers[i] -= DeltaTime;
			if (timers[i] <= 0f)
			{
				poplerpers[i].OnUpdate(DeltaTime);
			}
		}
		itemgfx.updateItemGFX(DeltaTime);
	}

	public void DrawLootItemDisplayer(SpriteBatch pointspritebatch)
	{
		itemgfx.DrawItemGFX(pointspritebatch, Vector2.Zero);
		TextFunctions.DrawJustifiedText(TextToDrawZero, TextObj.scale * poplerpers[0].CurrentValue, itemgfx.vLocation + TextObj.vLocation, TextObj.GetColour(), TextObj.fAlpha, AssetContainer.PixelFont, pointspritebatch);
		TextFunctions.DrawJustifiedText(TextToDrawOne, TextObj.scale * poplerpers[1].CurrentValue, itemgfx.vLocation + TextObj.vLocation + new Vector2(0f, 50f), TextObj.GetColour(), TextObj.fAlpha, AssetContainer.PixelFont, pointspritebatch);
		TextFunctions.DrawJustifiedText(TextToDrawTwo, TextObj.scale * poplerpers[2].CurrentValue, itemgfx.vLocation + TextObj.vLocation + new Vector2(0f, 100f), TextObj.GetColour(), TextObj.fAlpha, AssetContainer.PixelFont, pointspritebatch);
	}
}
