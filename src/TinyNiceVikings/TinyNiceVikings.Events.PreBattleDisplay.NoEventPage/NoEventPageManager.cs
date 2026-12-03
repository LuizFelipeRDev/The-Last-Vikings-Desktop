using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter.Speech;
using TinyNiceVikings.Game.Tutorial;

namespace TinyNiceVikings.Events.PreBattleDisplay.NoEventPage;

internal class NoEventPageManager
{
	private ValkyrieWithTextBox hintValkyrie;

	public NoEventPageManager()
	{
		hintValkyrie = new ValkyrieWithTextBox("THERE IS NO EVENT RIGHT NOW... NOT IN THE PAST THE PRESENT OR THE FUTURE!! ESSENTIALLY THERE IS NOTHING... ARE YOU EVEN HERE? WE WILL CONTINUE TO ASK THE INTERNET GODS FOR AN UPDATE ON THIS ISSUE.", new Vector2(800f, 1200f), new Vector2(100f, 200f), SpeechDirection.RIGHT, new Vector2(100f, 0f));
	}

	public void UpdateBoEventPage(float DeltaTime)
	{
		hintValkyrie.UpdateValkyrieWithTextBox(DeltaTime);
	}

	public void DrawBoEventPage(SpriteBatch pointspritebatch)
	{
		hintValkyrie.DrawValkyrieWithTextBox(pointspritebatch);
	}
}
