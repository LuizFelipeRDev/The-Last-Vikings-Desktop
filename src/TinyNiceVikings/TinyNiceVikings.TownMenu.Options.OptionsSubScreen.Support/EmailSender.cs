using Microsoft.Xna.Framework;
using Spring.Comms;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.Support;

internal class EmailSender
{
	public void Setup(Player player)
	{
		bool HasThisID = false;
		string text = player.socialData.GetThisUID(SocialType.Vikings_UID, out HasThisID);
		if (!HasThisID)
		{
			text = "Not Yet Set";
		}
		string text2 = "Hi Springloaded!\n\nI need some help, or have some suggestions about the last vikings! my server identifier number is " + text + " You will need that to do any maintanenence on my account!, anyway here are my thoughts:";
		SEngine.Email_Sender.SendEmail("The Last Vikings - Enquiry", text2, "support@springloadedsoftware.com");
	}
}
