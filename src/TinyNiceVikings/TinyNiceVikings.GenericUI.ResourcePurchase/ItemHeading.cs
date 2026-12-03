using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using SEngine.Objects;
using TinyNiceVikings.LootUsage;

namespace TinyNiceVikings.GenericUI.ResourcePurchase;

internal class ItemHeading : GameObject
{
	private string Text;

	private bool IsBuyAndCanAfford;

	public ItemHeading(LootType loottype, float _Scale, int Cost, int CurrentResource)
	{
		scale = AssetContainer.TextScaleFour;
		SetAllColours(ColourData.GoldTextColour);
		if (loottype == LootType.None)
		{
			Text = Localization.GetText(430);
			vLocation.Y += _Scale * 1f * Sengine.ScreenRatioUpwardsMultiplier.Y;
		}
		else
		{
			vLocation.Y -= _Scale * 10f * Sengine.ScreenRatioUpwardsMultiplier.Y;
			Text = LootTypes.GetLootTypeToString(loottype);
		}
	}

	public void SetUpAffordability(bool CanAfford)
	{
		if (CanAfford)
		{
			SetAllColours(ColourData.MainGreen);
			IsBuyAndCanAfford = true;
		}
		else
		{
			SetAllColours(ColourData.MainRed);
			IsBuyAndCanAfford = false;
		}
	}

	public void UpdateItemHeading(float DeltaTime)
	{
		if (IsBuyAndCanAfford)
		{
			fAlpha = 0.7f + 0.3f * FlashingAlpha.Fast.fAlpha;
		}
	}

	public void DrawItemHeading(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		TextFunctions.DrawJustifiedText(Text, scale, vLocation + Offset, GetColour(), fAlpha, AssetContainer.PixelFont, pointspritebatch);
	}
}
