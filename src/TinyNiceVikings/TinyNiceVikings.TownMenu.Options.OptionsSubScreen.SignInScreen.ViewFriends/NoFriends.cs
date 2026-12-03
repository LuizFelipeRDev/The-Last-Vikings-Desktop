using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.SignInScreen.ViewFriends;

internal class NoFriends
{
	private MessageOnlySubScreen messagescreen;

	public NoFriends(Player player)
	{
		string text = "YOU HAVE NO FRIENDS!~WELL THAT ISN'T TRUE, I AM SURE YOU HAVE MANY!~YOU JUST AREN'T CONNECTED TO ANYONE IN THIS GAME.~~YOU CAN CONNECT WITH PLAYERS WITH FACEBOOK, ";
		text += "GOOGLE PLAY ";
		text += "OR BY USING FRIEND CODES.";
		messagescreen = new MessageOnlySubScreen(text);
	}

	public bool UpdateNoFriends(float DeltaTime, Vector2 LateralOffset, Player player)
	{
		return messagescreen.UpdateMessageOnlySubScreen(DeltaTime, LateralOffset, player);
	}

	public void DrawNoFriends(Vector2 LateralOffset, SpriteBatch pointspritebatch)
	{
		messagescreen.DrawMessageOnlySubScreen(pointspritebatch);
	}
}
