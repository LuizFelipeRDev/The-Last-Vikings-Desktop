using System.Collections.Generic;

namespace TinyNiceVikings.Network.Messages.MessageTypes;

internal class LOCALMESSAGE_SocialSignInError : MessageBase
{
	public LOCALMESSAGE_SocialSignInError(string OriginalID, string CurrentID, bool isLoggedin)
	{
		if (isLoggedin)
		{
			Message_DisplayTextForUser = new List<string>();
			string item = "It looks like you're trying to sign in to our game using the facebook account (" + CurrentID + ").";
			Message_DisplayTextForUser.Add(item);
			item = "To continue playing, please sign into your orignal account (" + OriginalID + ") on facebook and restart the game.";
			Message_DisplayTextForUser.Add(item);
		}
		else
		{
			Message_DisplayTextForUser = new List<string>();
			string item2 = "It looks like you're trying to play our game that is signed into facebook without actually signing in.";
			Message_DisplayTextForUser.Add(item2);
			item2 = "To continue playing, please sign into your orignal account (" + OriginalID + ") on facebook and restart the game.";
			Message_DisplayTextForUser.Add(item2);
		}
	}
}
