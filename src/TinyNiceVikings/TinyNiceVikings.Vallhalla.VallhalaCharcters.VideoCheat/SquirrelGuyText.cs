using SEngine.Localization;
using SEngine.Objects;
using SpringAdvert;

namespace TinyNiceVikings.Vallhalla.VallhalaCharcters.VideoCheat;

internal class SquirrelGuyText
{
	private static RandomizeRepeatLimiter randomizerForVideo;

	private static RandomizeRepeatLimiter randomizerForPremiumSpend;

	private static RandomizeRepeatLimiter randomizerForVideoFailedToFinish;

	private static RandomizeRepeatLimiter randomizerForVideoPlayed_VikingReturned;

	private static RandomizeRepeatLimiter randomizerForVideoFailedToStart;

	internal static string GetTextForSquirrelGuyIntro(bool IsVideo)
	{
		if (randomizerForPremiumSpend == null)
		{
			randomizerForVideo = new RandomizeRepeatLimiter(10, 10);
			randomizerForPremiumSpend = new RandomizeRepeatLimiter(10, 10);
		}
		string text = Localization.GetText(2199);
		if (IsVideo)
		{
			switch (randomizerForVideo.GetNextIndex(Game1.Rnd))
			{
			case 0:
				text = Localization.GetText(2200);
				break;
			case 1:
				text = Localization.GetText(2201);
				break;
			case 2:
				text = Localization.GetText(2202);
				break;
			case 3:
				text = Localization.GetText(2203);
				break;
			case 4:
				text = Localization.GetText(2204);
				break;
			case 5:
				text = Localization.GetText(2205);
				break;
			case 6:
				text = Localization.GetText(2206);
				break;
			case 7:
				text = Localization.GetText(2207);
				break;
			case 8:
				text = Localization.GetText(2208);
				break;
			case 9:
				text = Localization.GetText(2209);
				break;
			}
		}
		else
		{
			switch (randomizerForPremiumSpend.GetNextIndex(Game1.Rnd))
			{
			case 0:
				text = Localization.GetText(2210);
				break;
			case 1:
				text = Localization.GetText(2211);
				break;
			case 2:
				text = Localization.GetText(2212);
				break;
			case 3:
				text = Localization.GetText(2213);
				break;
			case 4:
				text = Localization.GetText(2214);
				break;
			case 5:
				text = Localization.GetText(2215);
				break;
			case 6:
				text = Localization.GetText(2216);
				break;
			case 7:
				text = Localization.GetText(2217);
				break;
			case 8:
				text = Localization.GetText(2218);
				break;
			case 9:
				text = Localization.GetText(2219);
				break;
			}
		}
		return text;
	}

	internal static string GetTextForSquirrelGuyVideoComplete()
	{
		if (randomizerForVideoFailedToFinish == null)
		{
			randomizerForVideoFailedToFinish = new RandomizeRepeatLimiter(10, 10);
			randomizerForVideoPlayed_VikingReturned = new RandomizeRepeatLimiter(20, 20);
			randomizerForVideoFailedToStart = new RandomizeRepeatLimiter(5, 5);
		}
		string result = Localization.GetText(2220);
		if (AdvertManager.GetAdvertResult() != AdvertResult.CompletedSuccessfully)
		{
			result = ((AdvertManager.GetAdvertResult() == AdvertResult.Error_FailedToPlay || AdvertManager.GetAdvertResult() == AdvertResult.Error_ManagerNotInitialized || AdvertManager.GetAdvertResult() == AdvertResult.Error_NotConnectedToNet || AdvertManager.GetAdvertResult() == AdvertResult.Error_VideosDepleted) ? (randomizerForVideoFailedToStart.GetNextIndex(Game1.Rnd) switch
			{
				0 => Localization.GetText(2240), 
				1 => Localization.GetText(2241), 
				2 => Localization.GetText(2242), 
				3 => Localization.GetText(2243), 
				_ => Localization.GetText(2244), 
			}) : (randomizerForVideoFailedToFinish.GetNextIndex(Game1.Rnd) switch
			{
				0 => Localization.GetText(2245), 
				1 => Localization.GetText(2246), 
				2 => Localization.GetText(2247), 
				3 => Localization.GetText(2248), 
				4 => Localization.GetText(2249), 
				5 => Localization.GetText(2250), 
				6 => Localization.GetText(2251), 
				7 => Localization.GetText(2252), 
				8 => Localization.GetText(2253), 
				_ => Localization.GetText(2254), 
			}));
		}
		else
		{
			switch (randomizerForVideoPlayed_VikingReturned.GetNextIndex(Game1.Rnd))
			{
			case 0:
				result = Localization.GetText(2221);
				break;
			case 1:
				result = Localization.GetText(2222);
				break;
			case 2:
				result = Localization.GetText(2223);
				break;
			case 3:
				result = Localization.GetText(2224);
				break;
			case 4:
				result = Localization.GetText(2225);
				break;
			case 5:
				result = Localization.GetText(2226);
				break;
			case 6:
				result = Localization.GetText(2227);
				break;
			case 7:
				result = Localization.GetText(2228);
				break;
			case 8:
				result = Localization.GetText(2229);
				break;
			case 9:
				result = Localization.GetText(2230);
				break;
			case 11:
				result = Localization.GetText(2231);
				break;
			case 12:
				result = Localization.GetText(2232);
				break;
			case 13:
				result = Localization.GetText(2233);
				break;
			case 14:
				result = Localization.GetText(2234);
				break;
			case 15:
				result = Localization.GetText(2235);
				break;
			case 16:
				result = Localization.GetText(2236);
				break;
			case 17:
				result = Localization.GetText(2237);
				break;
			case 18:
				result = Localization.GetText(2238);
				break;
			case 19:
				result = Localization.GetText(2239);
				break;
			}
		}
		return result;
	}
}
