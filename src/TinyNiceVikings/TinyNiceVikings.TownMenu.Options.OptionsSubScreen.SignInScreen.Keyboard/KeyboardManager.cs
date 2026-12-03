using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.SignInScreen.Keyboard;

internal class KeyboardManager
{
	private Key[] keys;

	public KeyboardManager()
	{
		keys = new Key[11];
		for (int i = 0; i < 11; i++)
		{
			keys[i] = new Key(i);
		}
	}

	public int UpdateKeyboardManager(Player player, Vector2 Offset, float DeltaTime, bool CanPressButtons, bool StringAtMaxLength)
	{
		int result = -1;
		for (int i = 0; i < keys.Length; i++)
		{
			if (keys[i].UpdateKey(Offset, player, DeltaTime, CanPressButtons, StringAtMaxLength))
			{
				result = i;
			}
		}
		return result;
	}

	public void DrawKeyboardManager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		for (int i = 0; i < keys.Length; i++)
		{
			keys[i].DrawKey(pointspritebatch, Offset);
		}
	}
}
