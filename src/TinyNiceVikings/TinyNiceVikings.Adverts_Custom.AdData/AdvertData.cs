using System.Collections.Generic;
using SEngine;
using SEngine.Localization;
using SEngine.Objects;
using TinyNiceVikings.Adverts_Custom.AdWorld;
using TinyNiceVikings.HeroInfo;

namespace TinyNiceVikings.Adverts_Custom.AdData;

internal class AdvertData
{
	private static RandomizeRepeatLimiter randomizerForIntro;

	internal static AdInfo GetAdInfo()
	{
		AdInfo result = SetUpTinyDieDungeon();
		if (randomizerForIntro == null)
		{
			randomizerForIntro = new RandomizeRepeatLimiter(11, 11);
			result = SetUpTinyDieDungeon();
		}
		switch (randomizerForIntro.GetNextIndex(Game1.Rnd))
		{
		case 0:
			result = SetUpTurtles();
			break;
		case 1:
			result = SetUpMonekys();
			break;
		case 2:
			result = SetUpOceans();
			break;
		case 3:
			result = SetUpWhales();
			break;
		case 4:
			result = SetUpAmphibians();
			break;
		case 5:
			result = SetUpFACEBOOK();
			break;
		case 6:
			result = SetUpVikingsAlbum();
			break;
		case 7:
			result = SetUpREddit();
			break;
		case 8:
			result = SetUpWikia();
			break;
		case 9:
			result = SetUpTwitter();
			break;
		case 10:
			result = SetUpTinyDieDungeon();
			break;
		}
		return result;
	}

	private static AdInfo SetUpTinyDieDungeon()
	{
		List<CharacterText> list = new List<CharacterText>();
		list.Add(new CharacterText(Localization.GetText(57), HEROTYPE.EricBloodaxe));
		list.Add(new CharacterText(Localization.GetText(58), HEROTYPE.EricBloodaxe));
		list.Add(new CharacterText(Localization.GetText(59), HEROTYPE.EricBloodaxe));
		list.Add(new CharacterText(Localization.GetText(60), HEROTYPE.EricBloodaxe));
		list.Add(new CharacterText(Localization.GetText(61), HEROTYPE.EricBloodaxe));
		return new AdInfo(AD_WORLD_FLOOR.Beach, ADVERT_SKYTYPE.VikingCutScene, AdverBitsType.Rocket, _HasGrass: false, list, Localization.GetText(62), "", ExternalLinks.TinyDiceDungeon);
	}

	private static AdInfo SetUpTurtles()
	{
		List<CharacterText> list = new List<CharacterText>();
		list.Add(new CharacterText(Localization.GetText(63), HEROTYPE.EV_SurtrBringerOfRagnarok));
		list.Add(new CharacterText(Localization.GetText(64), HEROTYPE.Gacha_Hercules));
		list.Add(new CharacterText(Localization.GetText(65), HEROTYPE.Gacha_Hercules));
		list.Add(new CharacterText(Localization.GetText(66), HEROTYPE.Gacha_Hercules));
		list.Add(new CharacterText(Localization.GetText(67), HEROTYPE.Gacha_Hercules));
		list.Add(new CharacterText(Localization.GetText(68), HEROTYPE.Gacha_Hercules));
		return new AdInfo(AD_WORLD_FLOOR.SandyDirt, ADVERT_SKYTYPE.ABurner, AdverBitsType.Atlantis, _HasGrass: false, list, Localization.GetText(69), "http://www.seaturtlefoundation.org/", ExternalLinks.None);
	}

	private static AdInfo SetUpMonekys()
	{
		List<CharacterText> list = new List<CharacterText>();
		list.Add(new CharacterText("MONKEYS... THEY ARE AMAZING RIGHT? WRONG.. THEY ARE THE CURSE OF THE PLANET.", HEROTYPE.Gacha_Hercules));
		list.Add(new CharacterText("I THINK YOU MAY HAVE MET MY FRIEND WHO TALKS ABOUT TURTLES... WELL LET ME TELL YOU SOMETHING, I WAS IN THE TUNNEL OF TIME, AND I SAW THESE MOVING IMAGES ON THE TIME TRAVELLER'S PORTABLE DEVICE.", HEROTYPE.EV_SurtrBringerOfRagnarok));
		list.Add(new CharacterText("NOW SIT DOWN. THIS IS SCARY...", HEROTYPE.EV_SurtrBringerOfRagnarok));
		list.Add(new CharacterText("ARE YOU SITTING DOWN? YES? GOOD... OK WHAT I AM ABOUT TO TELL YOU MAY SHOCK YOU.", HEROTYPE.EV_SurtrBringerOfRagnarok));
		list.Add(new CharacterText("IN THE FUTURE, MONKEYS WILL LEARN TO TALK. THEY WILL PICK UP THINGS CALLED GUNS AND ENGAGE IN A BLOODY WAR AGAINST OUR KIND.", HEROTYPE.EV_SurtrBringerOfRagnarok));
		list.Add(new CharacterText("THERE WILL BE A WHOLE PLANET OF APES, AT LEAST THAT'S WHAT THE SCREEN FROM THE FUTURE TOLD ME. APES ARE BAD... THEY WILL DESTROY US ALL!", HEROTYPE.EV_SurtrBringerOfRagnarok));
		list.Add(new CharacterText("THERE WILL BE MANY STORIES TOLD IN THE FUTURE ABOUT THESE PLANETS OF APES, AND IT'S IN OUR BEST INTERESTS TO STOP THE APES NOW, BEFORE THINGS GET OUT OF HAND.", HEROTYPE.EV_SurtrBringerOfRagnarok));
		list.Add(new CharacterText("THERE IS A BUTTON THERE, THAT TAKES YOU TO AN ENEMY WEBSITE. GO THERE AND STUDY THE ENEMY SO YOU MAY DEFEAT IT. PLAYER OF THIS GAME, WHO RESIDES IN THE FUTURE... I ASK YOU TO STOP THIS ORANGE MENACE BEFORE IT'S TOO LATE!", HEROTYPE.EV_SurtrBringerOfRagnarok));
		return new AdInfo(AD_WORLD_FLOOR.Soil, ADVERT_SKYTYPE.NMSky, AdverBitsType.Palms, _HasGrass: true, list, "ORANGUTANS: THE ORANGE MENACE", "https://orangutan.org/", ExternalLinks.None);
	}

	private static AdInfo SetUpOceans()
	{
		List<CharacterText> list = new List<CharacterText>();
		list.Add(new CharacterText("AS A VIKING, I MAKE ALL OF MY LIVING FROM THE OCEAN.", HEROTYPE.PR_BerserkirHaraldr));
		list.Add(new CharacterText("I WANT TO PROTECT MY LIVELIHOOD AND THE INCOME OF MY GREAT GRANDCHILDREN. FIRST LET ME TELL YOU ABOUT PLASTICS.", HEROTYPE.PR_BerserkirHaraldr));
		list.Add(new CharacterText("IN THE VIKING AGE, WE DON'T HAVE PLASTICS, WE DON'T EVEN KNOW WHAT THEY ARE. BUT THEY WILL BE IMPORTANT IN THE FUTURE FOR MAKING NOVELTY VIKING HATS AND OTHER IMPORTANT ITEMS.", HEROTYPE.PR_BerserkirHaraldr));
		list.Add(new CharacterText("UNFORTUNATELY PLASTICS DON'T BREAK DOWN LIKE OTHER THINGS, AND SOMETIMES PLASTIC VIKING HATS ARE LOST AT SEA. THESE ITEMS CAUSE GREAT HARM TO THE OCEANS.", HEROTYPE.PR_BerserkirHaraldr));
		list.Add(new CharacterText("PLASTICS END UP EATEN BY ANIMALS AND ARE ALMOST EVERYWHERE IN THE SEA. THE LEVEL OF THIS POLLUTION IS ASTOUNDING!", HEROTYPE.PR_BerserkirHaraldr));
		list.Add(new CharacterText("SO, AS I AM IN THE PAST, I CAN TELL YOU IN THE FUTURE TO TRY TO DISCOVER PLASTIC IN THE FIRST PLACE... BUT IF YOU DO, THEN PLEASE BE CAREFUL WITH THEM, TRY TO AVOID USING THEM AS MUCH AS POSSIBLE.", HEROTYPE.PR_BerserkirHaraldr));
		list.Add(new CharacterText("I HEAR VIDEO GAME CONSOLES WILL BE MADE FROM PLASTIC. AND THAT WITHOUT THEM, THE WORLD WILL END. SO SOME USES OF PLASTIC ARE OK.", HEROTYPE.PR_BerserkirHaraldr));
		list.Add(new CharacterText("ANYWAY LEARN MORE ABOUT THE SEA BY GOING TO THAT WEBSITE.", HEROTYPE.PR_BerserkirHaraldr));
		return new AdInfo(AD_WORLD_FLOOR.Decking, ADVERT_SKYTYPE.OutRn, AdverBitsType.JeepAndGas, _HasGrass: false, list, "SAVE OUR SEAS", "http://saveourseas.com/", ExternalLinks.None);
	}

	private static AdInfo SetUpWhales()
	{
		List<CharacterText> list = new List<CharacterText>();
		list.Add(new CharacterText("WHAT IS BIGGER THAN A VIKING SHIP? THE HELLISH BEAST KNOWN AS A WHALE!!", HEROTYPE.PrincessValda));
		list.Add(new CharacterText("WHILE I DON'T TAKE TOO KINDLY TO WHALES COMING UP AND NUZZLING MY BOAT, I DO RESPECT THAT THEY HAVE A RIGHT TO BE DOING WHAT EVER IT IS THEY LIKE TO DO IN THE OCEAN.", HEROTYPE.PrincessValda));
		list.Add(new CharacterText("SO, WHY IS IT THAT THIS WEBSITE HAS ONLY COLLECTED 2500 SIGNATURES TO STOP PEOPLE BATTLING WHALES? I DON'T KNOW. BUT YOU COULD ADD TO THEM.", HEROTYPE.PrincessValda));
		list.Add(new CharacterText("WHALES, LIKE DRAGONS NEED TO BE KEPT AROUND FOREVER. CAN YOU IMAGINE A WORLD WITHOUT DRAGONS? I SHUDDER WHEN I THINK ABOUT IT, THAT MAJESTIC BEAUTY AND POWER, ALL BUT A MEMORY.", HEROTYPE.PrincessValda));
		return new AdInfo(AD_WORLD_FLOOR.Water, ADVERT_SKYTYPE.VikingCutScene, AdverBitsType.FarGreyBuildings, _HasGrass: false, list, "WHALES THE DRAGONS OF THE SEA", "http://us.whales.org/act-right-now", ExternalLinks.None);
	}

	private static AdInfo SetUpAmphibians()
	{
		List<CharacterText> list = new List<CharacterText>();
		list.Add(new CharacterText("I HAVE A THEORY ABOUT LIZARDS, THEY ARE MADE OF LIQUID... I THINK I HAVE PROOF, SO HEAR ME OUT.", HEROTYPE.MaarkuGodOfWar));
		list.Add(new CharacterText("A MILLION OR SO YEARS AGO, THERE WERE THESE BIG BIG LIZARDS CALLED DINOSAURS, THEN A HUGE ROCK FELL FROM THE SKY AND BLASTED THEM ALL IN TO PIECES.", HEROTYPE.GalinaOfSerenity));
		list.Add(new CharacterText("BUT WHAT PEOPLE DON'T KNOW, IS THAT THEY DIDNT DIE! THEY JUST BECAME LOTS OF SMALLER LIZARDS. SO WHILE THERE MIGHT NOT BE ANY MORE T-REX TO BE TERRIFIED OF, THEY ARE STILL HERE.", HEROTYPE.GalinaOfSerenity));
		list.Add(new CharacterText("GO TO A HOT COUNTRY AND YOU WILL SEE LITTLE LIZARDS ALL OVER THE PLACE! NOW DON'T TELL ME THEY JUST EVOLVED LIKE THAT, I KNOW THE TRUTH, THEY ARE ALL LIVING DINOSAUR FRAGMENTS WAITING TO BECOME ONE AGAIN.", HEROTYPE.GalinaOfSerenity));
		list.Add(new CharacterText("SO, IF YOU GET ENOUGH SMALL LIZARDS TOGETHER THEY WILL FORM A TRICERATOPS, JUST LIKE DROPS OF WATER FORM AN OCEAN. IF YOU DON'T BELIVE ME, YOU CAN STUDY THEM FOR YOURSELF AT THAT WATER LIZARD FOCUSED WEBSITE FLOATING IN THE SKY.", HEROTYPE.GalinaOfSerenity));
		return new AdInfo(AD_WORLD_FLOOR.SandyDirt, ADVERT_SKYTYPE.NMSky, AdverBitsType.RedTrees, _HasGrass: true, list, "AMPHIBIANS", "http://www.amphibians.org/", ExternalLinks.None);
	}

	private static AdInfo SetUpFACEBOOK()
	{
		List<CharacterText> list = new List<CharacterText>();
		list.Add(new CharacterText("DO YOU LIKE THIS GAME OR HATE IT? I ONLY FOUND OUT IT WAS A GAME THE OTHER DAY, AND I WAS TOLD NOT TO TELL ANYONE ELSE AS IT WOULD CAUSE WIDESPREAD PANIC.", HEROTYPE.HelmetHjalmar));
		list.Add(new CharacterText("IMAGINE FINDING OUT THAT THE REALITY YOU THOUGHT WAS REAL IS IN FACT NOT REAL... BUT IT IS REAL, JUST A DIFFERENT KIND OF REAL... IT'S PRETTY CONFUSING, BUT MY EXCEPTIONALY TALL BRAIN IS MORE THAN CAPABLE OF HANDLING SUCH THINGS.", HEROTYPE.HelmetHjalmar));
		list.Add(new CharacterText("ANYWAY, TO HELP SUPPORT US IN OUR UNEXPECTED PREDICAMENT OF BEING REAL BUT NOT REAL, YOU CAN GO AND LIKE OUR FACEBOOK PAGE.", HEROTYPE.HelmetHjalmar));
		list.Add(new CharacterText("FACEBOOK, IT'S THE WEIRDEST BOOK I HAVE EVER SEEN... I READ THIS THING - THE GREATEST VIKING LEADERS, AND IT TOLD ME I WOULDN'T BELIEVE WHO WAS NUMBER TEN. WELL I DID, AS IT WAS ME. I AM PLEASED FACEBOOK IS TRAPPED IN THE FUTURE, WHERE IT BELONGS.", HEROTYPE.HelmetHjalmar));
		return new AdInfo(AD_WORLD_FLOOR.Soil, ADVERT_SKYTYPE.OutRn, AdverBitsType.VeryFarGreyBuildings, _HasGrass: false, list, "THE LAST VIKINGS, FACEBOOK PAGE", "https://www.facebook.com/thelastvikings", ExternalLinks.None);
	}

	private static AdInfo SetUpVikingsAlbum()
	{
		List<CharacterText> list = new List<CharacterText>();
		list.Add(new CharacterText("THE MUSICIANS IN THE TAVERN ARE REALLY LOUD. I KNOW WE NEVER SEE THEM, BUT WOW, CAN WE HEAR THEM!", HEROTYPE.GalinaOfSerenity));
		list.Add(new CharacterText("EVERYWHERE I GO I HEAR THEIR MUSIC WHETHER IT BE IN THE TOWN, OUT IN A BATTLE, OR EVEN IN THE LAND OF ODIN! THEY JUST NEVER EVER STOP PLAYING!", HEROTYPE.MaarkuGodOfWar));
		list.Add(new CharacterText("WHAT MAKES IT WORSE IS THAT THEY ONLY SEEM TO KNOW TEN OR SO PIECES OF MUSIC! I WISH THEY WOULD STOP.", HEROTYPE.MaarkuGodOfWar));
		list.Add(new CharacterText("IF YOU WANT TO KNOW WHAT I AM TALKING ABOUT WHY NOT GO AND DOWNLOAD THEIR MUSIC SO YOU CAN SHARE MY PAIN! IT'S JUST AWFUL!", HEROTYPE.MaarkuGodOfWar));
		return new AdInfo(AD_WORLD_FLOOR.PortSide, ADVERT_SKYTYPE.ABurner, AdverBitsType.ShopHouses, _HasGrass: false, list, "THE LAST VIKINGS, SOUNDTRACK ON BANDCAMP", "https://springloadedgames.bandcamp.com/album/the-last-vikings", ExternalLinks.None);
	}

	private static AdInfo SetUpREddit()
	{
		List<CharacterText> list = new List<CharacterText>();
		list.Add(new CharacterText("WHY IS IT CALLED REDDIT?", HEROTYPE.EV_Taurus));
		list.Add(new CharacterText("THERE IS A LAST VIKINGS PAGE THERE, HAVE YOU READ IT?~~I GUESS THAT'S WHY IT'S CALLED REDDIT, BECAUSE OF READ IT.~I HAD NEVER REALLY THOUGHT ABOUT IT BEFORE NOW.", HEROTYPE.EV_Taurus));
		list.Add(new CharacterText("WHAT OTHER CLEVER NAMES ARE THERE? MAYBE LONG BOAT, BUT NO, THAT'S LESS CLEVER AND MORE LITERAL. YOU PEOPLE OF THE FUTURE MUST THINK OUR GRASP OF ENGLISH IS TERRIBLE AND UNIMAGINATVE... WELL LET ME TELL YOU SOMETHING...", HEROTYPE.EV_Taurus));
		list.Add(new CharacterText("VIKINGS DON'T SPEAK ENGLISH!! ALL THE WORDS IN THIS GAME WERE CAREFULLY TRANSLATED IN TO ENGLISH FROM DONSK TUNGA, OR AS YOU WOULD CALL IT OLD NORSE.", HEROTYPE.EV_Taurus));
		list.Add(new CharacterText("FUNNY THING IS, BEFORE ENGLISH WAS ENGLISH, PEOPLE IN THE BRITSIH ISLES (THE ISLANDS OF OUR ENEMIES) SPOKE OLD NORSE.~~OUR LANGUAGE IS EVERYWHERE, IF IT WERENT FOR THE FATE THAT BEFELL US INSIDE THIS GAME, YOU WOULD PROBABLY ALL BE SPEAKING DONSK TUNGA NOW!", HEROTYPE.EV_Taurus));
		list.Add(new CharacterText("THIS GAME IS ACTUALLY A TRICK, THE MORE OF US YOU SAVE, THE MORE YOU CHANGE HISTORY. LIKE THAT MOVIE WITH MICHAEL J FOX(Y) AS YOU PLAY, MORE OF US ARE SAVED, AND YOUR FUTURE SLOWLY CHANGES, THE WORDS YOU UNDERSTAND WILL CHANGE FROM ORO SKIIJA MAL.", HEROTYPE.EV_Taurus));
		return new AdInfo(AD_WORLD_FLOOR.Beach, ADVERT_SKYTYPE.OutRn, AdverBitsType.SandMountains, _HasGrass: false, list, "THE LAST VIKINGS REDDIT", "https://www.reddit.com/r/TheLastVikings/", ExternalLinks.None);
	}

	private static AdInfo SetUpWikia()
	{
		List<CharacterText> list = new List<CharacterText>();
		list.Add(new CharacterText("YOU KNOW WHAT WOULD BE GOOD, IF THERE WAS AN ENCYCLOPEDIA OF OUR WORLD! A PLACE WHERE EVERY SMALL FACT WAS COLLECTED, SO PEOPLE LIKE ME COULD INSTANTLY KNOW EVERYTHING ABOUT EVERYTHING, WITH THAT KIND OF KNOWLEDGE, I COULD RULE THE WORLD!", HEROTYPE.EV_HaconGrizzlebeard));
		list.Add(new CharacterText("I HEARD THAT THE PEOPLE OF THE FUTURE ARE COMBINING THEIR STRENGTHS TO MAKE SUCH A TOME OF INFORMATION. BUT I HEAR I CANNOT READ IT AS A TRADITIONAL BOOK.", HEROTYPE.EV_HaconGrizzlebeard));
		list.Add(new CharacterText("THE INFORMATION IS COLLATED IN A WIKI, THE KNOWLEDGE CONTAINED THEREIN WOULD MAKE ME MORE POWERFUL THAN ODIN HIMSELF!", HEROTYPE.EV_HaconGrizzlebeard));
		list.Add(new CharacterText("ALL I KNOW IS I NEED SOMETHING CALLED THE INTERNET TO READ IT. IF ONLY I HAD THE INTERNET... DO YOU HAVE THE INTERNET?", HEROTYPE.EV_HaconGrizzlebeard));
		return new AdInfo(AD_WORLD_FLOOR.Soil, ADVERT_SKYTYPE.ABurner, AdverBitsType.Palms, _HasGrass: true, list, "THE LAST VIKINGS WIKI", "http://thelastvikings.wikia.com/wiki/The_Last_Vikings_Wikia", ExternalLinks.None);
	}

	private static AdInfo SetUpTwitter()
	{
		List<CharacterText> list = new List<CharacterText>();
		list.Add(new CharacterText("I TELL YOU WHAT, I AM TIRED. I JUST FIND IT TIRING THINKING OF NEW THINGS TO SAY. MAYBE YOU DON'T? BUT FOR ME, THINKING IS TIRING. THIS IS WHY YOU WILL SEE US ALL REPEATING OURSELVES QUITE A LOT!", HEROTYPE.PR_BerserkirHaraldr));
		list.Add(new CharacterText("YEP! NOTHING TO SAY APART FROM, I WISH THERE WERE SOME VIDEOS TO WATCH SO I DIDN'T HAVE TO THINK. I AM GUESSING OTHER PEOPLE HAVE THINGS TO SAY... FOR NOW JUST IGNORE ME!", HEROTYPE.PR_BerserkirHaraldr));
		return new AdInfo(AD_WORLD_FLOOR.Water, ADVERT_SKYTYPE.VikingCutScene, AdverBitsType.SandMountains, _HasGrass: true, list, "WHERE PEOPLE SAY THINGS", "https://twitter.com/SpringloadedDev", ExternalLinks.None);
	}
}
