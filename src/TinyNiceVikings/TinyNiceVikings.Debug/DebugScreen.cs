using System.Text.RegularExpressions;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Input;

namespace TinyNiceVikings.Debug;

internal class DebugScreen
{
	private void RegexTest()
	{
		string text = "                 abcdefghijklmnopqrstuvwxyz1234567890                ";
		Regex regex = new Regex("[^ -~]");
		regex = new Regex("[^ a-zA-Z0-9.,!?]");
		string text2 = text.Trim();
		string text3 = regex.Replace(text, "!");
	}

	public void UpdateDebugScreen(float deltaTime, TouchInput touchInput, Player player)
	{
	}

	public void DrawDebugScreen(SpriteBatch pointspritebatch)
	{
	}
}
