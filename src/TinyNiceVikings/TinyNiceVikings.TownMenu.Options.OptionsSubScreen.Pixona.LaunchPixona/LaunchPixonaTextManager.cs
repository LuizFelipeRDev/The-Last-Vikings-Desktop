using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.Pixona.LaunchPixona;

internal class LaunchPixonaTextManager
{
	private TextDisplay textdisplay;

	public LaunchPixonaTextManager()
	{
		textdisplay = new TextDisplay(PixonaTextData.GetLaunchString());
	}

	public void TryToCompleteParagraph()
	{
		textdisplay.AutoCompleteParagraph();
	}

	public void UpdateLaunchPixonaTextManager(float DeltaTime)
	{
		textdisplay.UpdateTextDisplay(DeltaTime);
	}

	public void DrawLaunchPixonaTextManager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		textdisplay.DrawTextDisplay(pointspritebatch, Offset);
	}
}
