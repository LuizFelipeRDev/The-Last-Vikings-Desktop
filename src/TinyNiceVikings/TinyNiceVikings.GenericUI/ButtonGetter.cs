using Microsoft.Xna.Framework;
using SEngine;
using SEngine.Localization;

namespace TinyNiceVikings.GenericUI;

internal class ButtonGetter
{
	internal static UITextButton GetBackButton()
	{
		UITextButton uITextButton = new UITextButton(Localization.GetText(432));
		uITextButton.vLocation = new Vector2(150f, 675f);
		return uITextButton;
	}

	internal static UITextButton GetOKButton()
	{
		UITextButton uITextButton = new UITextButton(Localization.GetText(325));
		uITextButton.vLocation = new Vector2(874f, 675f);
		return uITextButton;
	}

	internal static UITextButton GetPurchaseUpgradeButton()
	{
		UITextButton uITextButton = new UITextButton(Localization.GetText(433));
		uITextButton.vLocation = new Vector2(Sengine.ReferenceScreenRes.X * 0.5f, Sengine.ReferenceScreenRes.Y * 0.5f);
		return uITextButton;
	}
}
