namespace TinyNiceVikings.TownMenu.Pier.RateOurGame;

internal class RateOurGamesSpeech
{
	public string GetNextString(ref int StringID, out bool BringOnPanel, out bool IsLastString)
	{
		string result = " ";
		IsLastString = false;
		BringOnPanel = false;
		switch (StringID)
		{
		case 0:
			result = "OK, It Says:~~THANK YOU FOR PLAYING THIS GAME, IT WOULD BE AMAZING IF YOU COULD TAKE A MOMENT TO TELL THE WORLD WHAT YOU THINK OF IT~~Do you have any Idea what it means?";
			break;
		case 1:
			result = "Oh my!~~As if that letter wasn't weird enough! What in ragnar is that thing!?~~Look Up There in the sky!? I don't know what it is, can you investigate it for me?! It makes me feel a little uneasy, whatever it is!";
			BringOnPanel = true;
			break;
		case 2:
			result = "Thank goodness it's gone! now we can get back to rebuilding our empire without any more interruptions!~~That is the last time I will act as a mail delivery service for those people in the tunnel of time!";
			IsLastString = true;
			break;
		}
		StringID++;
		return result;
	}
}
