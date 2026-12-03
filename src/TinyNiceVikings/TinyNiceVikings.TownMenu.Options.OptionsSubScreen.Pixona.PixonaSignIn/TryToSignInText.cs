using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.Pixona.PixonaSignIn;

internal class TryToSignInText
{
	private TextDisplay textdisplay;

	public TryToSignInText()
	{
		textdisplay = new TextDisplay(PixonaTextData.GetSignInString());
	}

	public void TryToCompleteParagraph()
	{
		textdisplay.AutoCompleteParagraph();
	}

	public void UpdateTryToSignInText(float DeltaTime)
	{
		textdisplay.UpdateTextDisplay(DeltaTime);
	}

	public void DrawTryToSignInText(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		textdisplay.DrawTextDisplay(pointspritebatch, Offset);
	}
}
