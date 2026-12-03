using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Lerp;

namespace TinyNiceVikings.TownMenu.MercenaryGacha.NewBlackHand.PremiumCurrencyDisplay;

internal class TextDisplay
{
	private NumberLerp numberlerper;

	public TextDisplay()
	{
		numberlerper = new NumberLerp();
	}

	public void UpdateTextDisplay(float DeltaTime, Player player)
	{
		if (player.inventory.Gipc() != numberlerper.CurrentTargetValue_DoNotDraw)
		{
			numberlerper.SetNewValue(player.inventory.Gipc());
		}
		numberlerper.UpdateNumberLerp(DeltaTime);
	}

	public void DrawTextDisplay(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Offset.Y += 10f;
		TextFunctions.DrawJustifiedText(((int)numberlerper.CurrentTransitioningValue).ToString() ?? "", 4f, Offset, Color.White, 1f, AssetContainer.PixelFont, pointspritebatch);
	}
}
