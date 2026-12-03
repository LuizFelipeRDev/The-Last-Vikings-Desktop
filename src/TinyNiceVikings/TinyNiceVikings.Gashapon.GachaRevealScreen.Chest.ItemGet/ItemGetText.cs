using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.Gashapon.BlackHandGachaGenerator;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.Gashapon.GachaRevealScreen.Chest.ItemGet;

internal class ItemGetText : GameObject
{
	private string MainText;

	private CrashLerper crashlerp;

	private Vector2 ExtraOffset;

	public ItemGetText(GachaPair gachapair)
	{
		bActive = false;
		MainText = " ";
		switch (gachapair.rarity_droptype)
		{
		case RarityDropType.Rare:
			MainText = Localization.GetText(424);
			break;
		case RarityDropType.VeryRare:
			MainText = Localization.GetText(425);
			break;
		case RarityDropType.UltraRare:
			MainText = Localization.GetText(426);
			break;
		}
		crashlerp = new CrashLerper();
		crashlerp.SetCrashLerper();
		ExtraOffset = new Vector2(0f, 0f);
		vLocation = new Vector2(512f, -200f);
		SetAllColours(ColourData.GoldTextColour);
	}

	public void ActivateTextDrop()
	{
		bActive = true;
	}

	public void StartLerpyExit()
	{
	}

	public void UpdateItemGetText(float DeltaTime)
	{
		if (bActive)
		{
			crashlerp.UpdateCrashLerper(DeltaTime * 0.5f);
			ExtraOffset.Y = crashlerp.CurrentValue * 300f;
		}
	}

	public void DrawItemGetText(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		if (bActive)
		{
			scale = 8f;
			TextFunctions.DrawJustifiedText(MainText, scale, vLocation + ExtraOffset + Offset, GetColour(), fAlpha, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: true);
		}
	}
}
