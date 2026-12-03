using SEngine.Objects;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.Pixona.SignInFailed;

internal class SignInFailedStringData
{
	private static RandomizeRepeatLimiter randomizerForText;

	internal static string GetFacebookFailToSignInText()
	{
		if (randomizerForText == null)
		{
			randomizerForText = new RandomizeRepeatLimiter(5, 5);
		}
		int nextIndex = randomizerForText.GetNextIndex(Game1.Rnd);
		string result = "FACEBOOK SIGN IN FAILED! THIS COULD BE FOR ALL KINDS OF REASONS, TRY AGAIN LATER!";
		switch (nextIndex)
		{
		case 0:
			result = "YOU FAILED TO SIGN IN TO FACEBOOK, THE NORSE GODS DO NOT SMILE ON YOU TODAY.";
			break;
		case 1:
			result = "THE FACEBOOK SIGN IN FAILED. THERE IS A SPECIAL PLACE IN VALHALLA FOR THINGS LIKE THIS.";
			break;
		case 2:
			result = "FACEBOOK SIGN IN DID NOT SUCCEED, THERE IS PROBABLY A REASON BEHIND THIS, BUT FOR NOW, ONLY THOR REALLY KNOWS WHAT THAT IS... OR MAYBE YOU DO TOO?";
			break;
		case 3:
			result = "SIGN IN FAILED! THE NORSEMEN ARE NOT HAPPY ABOUT THIS TEMPORARY SET BACK... THEY SUGGEST YOU TRY AGAIN LATER!";
			break;
		}
		return result;
	}

	internal static string GetFacebookConflictText(string OriginalDisplayName)
	{
		return "THERE IS A USER CONFLICT, " + OriginalDisplayName + " is associated with ths game save, please exit the game and re-sign in as " + OriginalDisplayName + ". Otheriwise please delete and reinstall the game";
	}
}
