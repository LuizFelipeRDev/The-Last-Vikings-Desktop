using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Localization;

namespace TinyNiceVikings.GenericUI.AlchemistTopUp.AlchemistBuyPanel;

internal class AlchemistInfoButtons
{
	private UITextButton button;

	public void AddKeyboardFocusTargets(Vector2 offset, List<KeyboardFocusTarget> targets)
	{
		if (button == null || !button.bActive || button.scale <= 0f)
		{
			return;
		}
		targets.Add(KeyboardFocusTarget.Tap(KeyboardFocusManager.GetButtonScreenRect(button, offset), offset + button.vLocation, useReleaseTap: true, useMultiTouchTap: false));
	}

	public AlchemistInfoButtons(bool CanAfford, bool IsConnectedToWeb_AllowPurchase)
	{
		if (CanAfford)
		{
			button = new UITextButton(Localization.GetText(460), 2f / 3f);
		}
		else if (!IsConnectedToWeb_AllowPurchase)
		{
			button = new UITextButton(Localization.GetText(265));
			button.SetToRed();
			button.bActive = false;
		}
		else
		{
			button = new UITextButton(Localization.GetText(461), 2f / 3f);
		}
		button.vLocation = new Vector2(0f, 350f);
	}

	public bool UpdateAlchemistInfoButtons(Player player, float DeltaTime, Vector2 Offset)
	{
		return button.IsClicked(player.player.touchinput, Offset, 20f, 50f);
	}

	public void DrawUITextButton(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		button.DrawButton(pointspritebatch, Offset);
	}
}
