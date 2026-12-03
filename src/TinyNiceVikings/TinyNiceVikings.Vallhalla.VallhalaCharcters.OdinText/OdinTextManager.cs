using PixelCharacter.Speech;
using SEngine.Localization;
using SEngine.Objects;
using TinyNiceVikings.HeroInfo;

namespace TinyNiceVikings.Vallhalla.VallhalaCharcters.OdinText;

internal class OdinTextManager
{
	private ODINCURRENTLINE conversationstate = ODINCURRENTLINE.None;

	private static RandomizeRepeatLimiter randomizerForDeathText;

	private static RandomizeRepeatLimiter randomizerForSmashedRelicText;

	private static RandomizeRepeatLimiter randomizerForReincarnationText;

	private static RandomizeRepeatLimiter randomizerSparedHero;

	private int HeroTaken;

	private int RelicTaken;

	public bool HeroWasKiled;

	private bool HasStartedTeleportingAway;

	public bool TeleportAwayNow;

	public OdinTextManager(int _RelicTaken, int _HeroTaken, bool HeroKilled)
	{
		if (randomizerForDeathText == null)
		{
			randomizerForDeathText = new RandomizeRepeatLimiter(16, 16);
			randomizerForSmashedRelicText = new RandomizeRepeatLimiter(16, 16);
			randomizerForReincarnationText = new RandomizeRepeatLimiter(18, 18);
			randomizerSparedHero = new RandomizeRepeatLimiter(14, 14);
		}
		HeroTaken = _HeroTaken;
		RelicTaken = _RelicTaken;
		HeroWasKiled = HeroKilled;
		HasStartedTeleportingAway = false;
		TeleportAwayNow = false;
	}

	public void UpdateOdinTextManager(Odin odin, Player player, bool ValkyriesHaveFlownOff, HeroGuy heroguy)
	{
		if (!ValkyriesHaveFlownOff)
		{
			return;
		}
		if (conversationstate == ODINCURRENTLINE.None)
		{
			conversationstate = ODINCURRENTLINE.AnnouncingDeath;
			odin.Odincharacter.SayThis(AssetContainer.RevisedPixelFont, SpeechDirection.RIGHT, AssetContainer.TextBoxTextSize, GetIntroText());
		}
		TeleportAwayNow = false;
		bool paragraphIsComplete = odin.Odincharacter.personalTextBox.textbox.paragraph.ParagraphIsComplete;
		bool flag = player.player.touchinput.MultiTouchTapArray[0].X >= 0f;
		if (conversationstate == ODINCURRENTLINE.AnnouncingDeath)
		{
			if (flag && !paragraphIsComplete)
			{
				flag = false;
				odin.Odincharacter.personalTextBox.textbox.paragraph.AutoCompleteParagraph();
				odin.Odincharacter.personalTextBox.textbox.AutoCompleteParagraph();
			}
			else if (flag)
			{
				if (RelicTaken > -1)
				{
					conversationstate = ODINCURRENTLINE.SmashingRelic;
					odin.SmashRelicNow();
					odin.Odincharacter.SayThis(AssetContainer.RevisedPixelFont, SpeechDirection.RIGHT, AssetContainer.TextBoxTextSize, GetSmahsedRelicText());
				}
				else
				{
					GoToVikingDeathState(heroguy, odin, player);
				}
				flag = false;
			}
		}
		else if (conversationstate == ODINCURRENTLINE.SmashingRelic)
		{
			if (flag && !paragraphIsComplete)
			{
				flag = false;
				odin.Odincharacter.personalTextBox.textbox.paragraph.AutoCompleteParagraph();
			}
			else if (flag)
			{
				GoToVikingDeathState(heroguy, odin, player);
			}
		}
		else if (conversationstate == ODINCURRENTLINE.KillingHero)
		{
			if (flag && !paragraphIsComplete)
			{
				flag = false;
				odin.Odincharacter.personalTextBox.textbox.paragraph.AutoCompleteParagraph();
			}
			else if (flag)
			{
				odin.Odincharacter.StopTalkingAndCloseTextBox(instantClose: true);
				conversationstate = ODINCURRENTLINE.Complete;
			}
		}
		else if (conversationstate == ODINCURRENTLINE.SparedViking)
		{
			if (flag && !paragraphIsComplete)
			{
				flag = false;
				odin.Odincharacter.personalTextBox.textbox.paragraph.AutoCompleteParagraph();
			}
			else if (flag)
			{
				odin.Odincharacter.StopTalkingAndCloseTextBox(instantClose: true);
				conversationstate = ODINCURRENTLINE.Complete;
			}
		}
		else if (conversationstate == ODINCURRENTLINE.Complete && !HasStartedTeleportingAway)
		{
			HasStartedTeleportingAway = true;
			TeleportAwayNow = true;
		}
	}

	private void GoToVikingDeathState(HeroGuy heroguy, Odin odin, Player player)
	{
		if (HeroWasKiled)
		{
			conversationstate = ODINCURRENTLINE.KillingHero;
			odin.Odincharacter.SayThis(AssetContainer.RevisedPixelFont, SpeechDirection.RIGHT, AssetContainer.TextBoxTextSize, GetReincarnationText(player));
			heroguy.TurnInToStar();
		}
		else
		{
			odin.Odincharacter.SayThis(AssetContainer.RevisedPixelFont, SpeechDirection.RIGHT, AssetContainer.TextBoxTextSize, GetSparedHeroText());
			conversationstate = ODINCURRENTLINE.SparedViking;
			heroguy.WalkAwayToFreedom();
		}
	}

	private string GetIntroText()
	{
		string text = Localization.GetText(2256);
		switch (randomizerForDeathText.GetNextIndex(Game1.Rnd))
		{
		case 0:
			text = Localization.GetText(2257);
			break;
		case 1:
			text = Localization.GetText(2258);
			break;
		case 2:
			text = Localization.GetText(2259);
			break;
		case 3:
			text = Localization.GetText(2260);
			break;
		case 4:
			text = Localization.GetText(2261);
			break;
		case 5:
			text = Localization.GetText(2262);
			break;
		case 6:
			text = Localization.GetText(2263);
			break;
		case 7:
			text = Localization.GetText(2264);
			break;
		case 8:
			text = Localization.GetText(2265);
			break;
		case 9:
			text = Localization.GetText(2266);
			break;
		case 10:
			text = Localization.GetText(2267);
			break;
		case 11:
			text = Localization.GetText(2268);
			break;
		case 12:
			text = Localization.GetText(2269);
			break;
		case 13:
			text = Localization.GetText(2270);
			break;
		case 14:
			text = Localization.GetText(2271);
			break;
		}
		return text;
	}

	private string GetSmahsedRelicText()
	{
		string text = Localization.GetText(2272);
		switch (randomizerForDeathText.GetNextIndex(Game1.Rnd))
		{
		case 0:
			text = Localization.GetText(2273);
			break;
		case 1:
			text = Localization.GetText(2274);
			break;
		case 2:
			text = Localization.GetText(2275);
			break;
		case 3:
			text = Localization.GetText(2276);
			break;
		case 4:
			text = Localization.GetText(2277);
			break;
		case 5:
			text = Localization.GetText(2278);
			break;
		case 6:
			text = Localization.GetText(2279);
			break;
		case 7:
			text = Localization.GetText(2280);
			break;
		case 8:
			text = Localization.GetText(2281);
			break;
		case 9:
			text = Localization.GetText(2282);
			break;
		case 10:
			text = Localization.GetText(2283);
			break;
		case 11:
			text = Localization.GetText(2284);
			break;
		case 12:
			text = Localization.GetText(2285);
			break;
		case 13:
			text = Localization.GetText(2286);
			break;
		case 14:
			text = Localization.GetText(2287);
			break;
		}
		return text;
	}

	private string GetReincarnationText(Player player)
	{
		string heroTypeToString = HeroNames.GetHeroTypeToString((HEROTYPE)HeroTaken);
		string result = Localization.GetText(2288);
		switch (randomizerForDeathText.GetNextIndex(Game1.Rnd))
		{
		case 0:
			result = Localization.GetText(2289);
			break;
		case 1:
			result = Localization.GetText(2290);
			break;
		case 2:
			result = Localization.GetText(2291);
			break;
		case 3:
			result = Localization.GetText(2292);
			break;
		case 4:
			result = Localization.GetText(2293);
			break;
		case 5:
			result = Localization.GetText(2294);
			break;
		case 6:
			result = string.Format(Localization.GetText(2295), heroTypeToString);
			break;
		case 7:
			result = string.Format(Localization.GetText(2297), heroTypeToString);
			break;
		case 8:
			if (player.socialData.DisplayNameHasBeenSet)
			{
				result = string.Format(Localization.GetText(2298), heroTypeToString, player.socialData.GetMainDisplayName()) + Localization.GetText(2300);
			}
			break;
		case 9:
			result = string.Format(Localization.GetText(2301), heroTypeToString);
			break;
		case 10:
			result = Localization.GetText(2303);
			break;
		case 11:
			result = Localization.GetText(2304);
			break;
		case 12:
			result = Localization.GetText(2305) + string.Format(Localization.GetText(2306), heroTypeToString);
			break;
		case 13:
			result = string.Format(Localization.GetText(2307), heroTypeToString);
			break;
		case 14:
			result = Localization.GetText(2309);
			break;
		case 15:
			result = string.Format(Localization.GetText(2310), heroTypeToString);
			break;
		case 16:
			result = Localization.GetText(2312) + string.Format(Localization.GetText(2313), heroTypeToString);
			break;
		}
		return result;
	}

	private string GetSparedHeroText()
	{
		string heroTypeToString = HeroNames.GetHeroTypeToString((HEROTYPE)HeroTaken);
		string result = string.Format(Localization.GetText(2314), heroTypeToString);
		switch (randomizerSparedHero.GetNextIndex(Game1.Rnd))
		{
		case 0:
			result = Localization.GetText(2316) + string.Format(Localization.GetText(2317), heroTypeToString);
			break;
		case 1:
			result = Localization.GetText(2318);
			break;
		case 2:
			result = Localization.GetText(2319);
			break;
		case 3:
			result = Localization.GetText(2320);
			break;
		case 4:
			result = Localization.GetText(2321);
			break;
		case 5:
			result = Localization.GetText(2322);
			break;
		case 6:
			result = Localization.GetText(2323);
			break;
		case 7:
			result = Localization.GetText(2324);
			break;
		case 8:
			result = Localization.GetText(2325);
			break;
		case 9:
			result = Localization.GetText(2326);
			break;
		case 10:
			result = Localization.GetText(2327);
			break;
		case 11:
			result = Localization.GetText(2328);
			break;
		}
		return result;
	}
}
