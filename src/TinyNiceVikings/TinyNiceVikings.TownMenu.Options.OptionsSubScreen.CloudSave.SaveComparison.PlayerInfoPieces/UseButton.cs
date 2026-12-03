using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Localization;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.CloudSave.SaveComparison.PlayerInfoPieces;

internal class UseButton
{
	private UITextButton button;

	public UseButton(bool IsLeft)
	{
		string text = Localization.GetText(1733);
		button = new UITextButton(text, 0.6666f);
		if (IsLeft)
		{
			button.SetText(Localization.GetText(1734));
		}
		button.vLocation = new Vector2(256f, 600f);
	}

	public bool UpdateUseButton(Player player, Vector2 Offset)
	{
		bool result = false;
		if (Offset.X == 0f || Offset.X == 512f)
		{
			result = button.IsClicked(player.player.touchinput, new Vector2(Offset.X, 0f), 10f, 15f);
		}
		return result;
	}

	public void DrawUseButton(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Offset.Y = 0f;
		button.DrawButton(pointspritebatch, Offset);
	}
}
