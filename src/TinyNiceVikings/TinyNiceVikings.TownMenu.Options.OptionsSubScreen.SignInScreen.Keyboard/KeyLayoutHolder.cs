using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.SignInScreen.Keyboard;

internal class KeyLayoutHolder
{
	private KeyboardManager keyboardlayoutmanager;

	private LerpHandler_Float lerper;

	public string CurrentString;

	private TextDisplayForKeyBoard textfisplayforkeys;

	private Vector2 Position;

	private int MaxCharacters;

	private float CursorTimer;

	public bool StringIsAtMaximum;

	public KeyLayoutHolder(int _MaxCharacters)
	{
		keyboardlayoutmanager = new KeyboardManager();
		lerper = new LerpHandler_Float();
		Position = new Vector2(0f, 500f);
		textfisplayforkeys = new TextDisplayForKeyBoard(AssetContainer.TextScaleSix, _MaxCharacters);
		MaxCharacters = _MaxCharacters;
		CurrentString = "";
		StringIsAtMaximum = false;
	}

	public bool UpdateKeyLayoutHolder(Player player, Vector2 Offset, float DeltaTime)
	{
		bool result = false;
		lerper.UpdateLerpHandler(DeltaTime);
		int num = keyboardlayoutmanager.UpdateKeyboardManager(player, Offset + new Vector2(0f, lerper.Value) + Position, DeltaTime, lerper.Value == 0f && Offset.X == 0f, CurrentString.Length >= MaxCharacters);
		if (num > -1)
		{
			result = true;
			player.player.touchinput.EmptyTouchInput();
			CursorTimer = 0.6f;
			if (num < 10)
			{
				if (CurrentString.Length < MaxCharacters)
				{
					CurrentString += num;
				}
			}
			else
			{
				string text = "";
				for (int i = 0; i < CurrentString.Length - 1; i++)
				{
					text += CurrentString[i];
				}
				CurrentString = text;
			}
			StringIsAtMaximum = CurrentString.Length == MaxCharacters;
		}
		CursorTimer -= DeltaTime;
		if (CursorTimer < 0f)
		{
			CursorTimer = 0.6f;
		}
		return result;
	}

	public void DrawKeyLayoutHolder(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		keyboardlayoutmanager.DrawKeyboardManager(pointspritebatch, Offset + new Vector2(0f, lerper.Value) + Position);
		string text = CurrentString;
		if (CursorTimer <= 0.2f && text.Length < MaxCharacters)
		{
			text += "_";
		}
		textfisplayforkeys.DrawTextDisplayForKeyBoard(pointspritebatch, text, Offset + new Vector2(0f, lerper.Value) + Position);
	}
}
