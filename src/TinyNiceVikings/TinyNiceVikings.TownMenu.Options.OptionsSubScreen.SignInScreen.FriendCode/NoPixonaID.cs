using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Localization;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.SignInScreen.FriendCode;

internal class NoPixonaID
{
	private MessageOnlySubScreen messagescreen;

	public NoPixonaID()
	{
		string text = Localization.GetText(1665);
		text += "GOOGLE PLAY ";
		text += Localization.GetText(1666);
		messagescreen = new MessageOnlySubScreen(text);
	}

	public bool UpdateNoPixonaID(float DeltaTime, Vector2 LateralOffset, Player player)
	{
		return messagescreen.UpdateMessageOnlySubScreen(DeltaTime, LateralOffset, player);
	}

	public void DrawNoPixonaID(Vector2 LateralOffset, SpriteBatch pointspritebatch)
	{
		messagescreen.DrawMessageOnlySubScreen(pointspritebatch);
	}
}
