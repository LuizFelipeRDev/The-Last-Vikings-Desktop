using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.MercenaryGacha.NewBlackHand.VomitBalls.VomitBallButtons;

internal class VomitButton_Button
{
	private UITextButton OpenButton;

	public VomitButton_Button()
	{
		OpenButton = new UITextButton(Localization.GetText(2036));
		OpenButton.vLocation = new Vector2(0f, 64f * Sengine.ScreenRatioUpwardsMultiplier.Y * Sengine.UltraWideSreenDownardsMultiplier);
	}

	public void UpdateVomitButton_Button(Vector2 Offset, Player player)
	{
		OpenButton.IsClicked(player.player.touchinput, Offset);
	}

	public void DrawVomitButton_Button(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		OpenButton.DrawButton(pointspritebatch, Offset);
	}
}
