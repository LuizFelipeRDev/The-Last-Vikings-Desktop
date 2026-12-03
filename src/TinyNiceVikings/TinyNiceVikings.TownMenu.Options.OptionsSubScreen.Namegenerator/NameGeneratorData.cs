namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.Namegenerator;

internal class NameGeneratorData
{
	internal static string[] FemaleNames;

	internal static string[] Adjectives;

	internal static string[] Nouns;

	internal static string[] MaleNames;

	private static void SetUpArrays()
	{
		MaleNames = new string[111]
		{
			"James", "John", "Arne", "Ulf", "Chiny", "Sonic", "Mario", "Thor", "Vikar", "Ketilbiorn",
			"Hreidar", "Modolf", "Harald", "Eirik", "Arne", "Olav", "Sigurd", "Yngve", "Olaf", "Kolbjorn",
			"Asgot", "Aslak", "Ivar", "Aegir", "Asvald", "Alf", "Alvis", "Alfrothul", "Asbjorn", "Baug",
			"Bjornolf", "Bjorn", "Brian", "Davin", "Egil", "Eldgrim", "Eskil", "Finn", "Garrett", "Geirleif",
			"Gunnolf", "Hoskuld", "Hrosskel", "Hafnar", "Kari", "Kjartan", "Norbert", "Oleif", "Oliver", "Oscar",
			"Rognvald", "Sigmund", "Sveyn", "Thorin", "Thorstein", "Tryggr", "Ugbjorn", "Wybjorn", "Mason", "Michael",
			"Daniel", "Jacob", "William", "Alexander", "Ben", "Aiden", "Jayden", "Gabriel", "Luke", "Henry",
			"Owen", "Ryan", "Jack", "Isaac", "Robert", "Tyler", "Jason", "Max", "Carlos", "Ezra",
			"Gandalf", "Fritjof", "Jerrik", "Loki", "Odin", "Randolph", "Tyr", "Bjarni", "Brynjar", "Asterix",
			"Halgirr", "Ragna", "Magnus", "Bari", "Batar", "Bartimus", "Guthki", "Alfrad", "Bekan", "Blane",
			"Bodir", "Korvin", "Knorr", "Ivan", "Ivarr", "Johan", "Mathias", "Sam", "Paula", "Leon",
			"Ivan"
		};
		FemaleNames = new string[104]
		{
			"Lemon", "Jacquelyn", "Michelle", "Froggy", "Shuyun", "Cindy", "Astrid", "Freydis", "Lydia", "Gunhild",
			"Ingrid", "Ragnhild", "Thora", "Eir", "Brynhildr", "Reginleif", "Sigrdrifa", "Emma", "Olivia", "Isabella",
			"Ava", "Charlotte", "Sofia", "Amelia", "Ella", "Lily", "Scarlett", "Violet", "Bella", "Mila",
			"Brianna", "Ruby", "Kayla", "Geirskogul", "Geiravor", "Herja", "Kara", "Hlokk", "Sanngrior", "Herfjotur",
			"Hrist", "Valkryja", "Skaga", "Svanhvit", "Alfhildr", "Arnbjorg", "Angrboda", "Freyja", "Hildr", "Astrid",
			"Kelda", "Sigfridr", "Tyra", "Agadra", "Arja", "Alvilda", "Erika", "Gunhild", "Hertha", "Oydis",
			"Sylvi", "Siri", "Thyra", "Thora", "Tordis", "Toril", "Ylva", "Dora", "Adnul", "Adena",
			"Marga", "Thia", "Valda", "Fiona", "Cassie", "Dolja", "Agetha", "Kali", "Kria", "Katja",
			"Erietta", "Jana", "Fridda", "Gisla", "Nafni", "Valka", "Sonja", "Sonya", "Helga", "Brosa",
			"Eyja", "Olli", "Luna", "Alith", "Andrea", "Brielle", "Enyo", "Grizel", "Annora", "Anika",
			"Nora", "Maeve", "Kaira", "Amara"
		};
		Nouns = new string[223]
		{
			"Peace", "Rain", "Spirit", "Master", "Furball", "Dog", "Guitar", "Viking", "Pirate", "Dragon",
			"Warrior", "Shaman", "Witch", "Fairy", "Elf", "Wolf", "Melon", "Farmer", "Lock", "Sludge",
			"Feast", "Beast", "Horror", "Buzzo", "Criminal", "Snake", "Man", "Boy", "Fish", "Robot",
			"Bard", "Valkyrie", "Owl", "Lord", "Ruler", "Boss", "Sword", "Bow", "Protector", "Shield",
			"Arrow", "Axe", "Cat", "Wind", "Paladin", "Merchant", "Crusader", "Explorer", "Professor", "Oak",
			"Researcher", "Blade", "Twilight", "Redshirtguy", "Wind", "Alvarsson", "Bjarnesen", "Bjornsson", "Ericsson", "Hansson",
			"Skywalker", "Holmstrom", "Lofgren", "Nordskov", "Patriksson", "Skovgaard", "Stendahl", "Seeker", "Porkribs", "Water",
			"River", "Zepelin", "Kolsrud", "Gustavson", "Rosenkranz", "Hjelmstad", "Skau", "Gladd", "Thotenson", "Storm",
			"Adventurer", "King", "Flower", "Crown", "Rock", "Cockroach", "Wanderer", "Fortuneteller", "Knight", "Warlord",
			"Hero", "Samurai", "Summoner", "Necromancer", "Rogue", "Assassin", "Ninja", "Shadow", "Moon", "Sun",
			"Scout", "Cleric", "Priest", "Monk", "Ice", "Fire", "Templar", "Ranger", "Beastmaster", "Alchemist",
			"Dwarf", "Troll", "Berg", "Haugen", "Snorradottir", "Thomasson", "Baker", "Fox", "Bear", "Hunter",
			"Barkeep", "Bartender", "Warbringer", "Champion", "Traitor", "Captain", "Bearclaw", "Wolfpelt", "Quickstep", "Elder",
			"Bully", "Acolyte", "Blacksmith", "Frostblade", "Gildenhart", "Pillow", "Sharpshooter", "Blackbeard", "Whitebeard", "Beard",
			"Nose", "Monster", "Nightstalker", "Rose", "Frost", "Brewerson", "Sailor", "Brittlebones", "Oakken", "Guard",
			"Brawler", "Raven", "Storyteller", "Caveborn", "Thunderfist", "Sthairson", "Liefdottir", "Hawk", "Eye", "Warcry",
			"Firefly", "Night", "Stars", "Whitefur", "Grizzlebeard", "Thief", "Barnard", "FireFist", "Pudge", "Skydancer",
			"Sunshine", "Bloodaxe", "Doombringer", "Defender", "Longsword", "Glory", "Sky", "Oracle", "Epictales", "Longbeard",
			"Jewel", "Gemstone", "Panda", "Talon", "Tail", "Bunny", "Tiger", "Cloud", "Rustysword", "Face",
			"Light", "Crafter", "Frownface", "Bolt", "Egg", "Panther", "Cyclone", "Forest", "Winter", "Autumn",
			"Spring", "Summer", "Lettuce", "Witch", "Copper", "Tortellini", "Poison", "Ghost", "Ocean", "Band",
			"Hacksaw", "Power", "Nature", "Player", "Lake", "Leader", "Girl", "Lady", "Villager", "Breath",
			"Chocolate", "Youth", "Metal"
		};
		Adjectives = new string[365]
		{
			"Crouching", "Red", "Vicious", "Cheating", "Angry", "Happy", "Violent", "Sad", "Naked", "Funny",
			"Enchanted", "Adorable", "Amazing", "Ancient", "Angelic", "Anxious", "Artistic", "Attractive", "Awesome", "Awkward",
			"Awful", "Bad", "Big", "Beautiful", "Bitter", "Black", "Blind", "Blue", "Bold", "Brave",
			"Bright", "Brilliant", "Broken", "Bubbly", "Buoyant", "Calm", "Careful", "Cautious", "Charming", "Cheap",
			"Cheerful", "Chubby", "Clean", "Clever", "Cooked", "Content", "Cool", "Corny", "Corrupt", "Crazy",
			"Creepy", "Crooked", "Cuddly", "Dangerous", "Daring", "Dark", "Deadly", "Devoted", "Dirty", "Dishonest",
			"Dizzy", "Dopey", "Elegant", "Energetic", "Enraged", "Evil", "Excited", "Expert", "Fabulous", "Famous",
			"Fancy", "Fantastic", "Fast", "Fat", "Fatal", "Fearless", "Fickle", "Filthy", "Fine", "Flawless",
			"Flashy", "Fluffy", "Free", "Foolish", "Friendly", "Frizzy", "Frozen", "Fuzzy", "General", "Generous",
			"Gentle", "Genuine", "Giant", "Gifted", "Glamorous", "Glum", "Gloomy", "Good", "Gorgeous", "Graceful",
			"Grand", "Gray", "Great", "Greedy", "Grim", "Gross", "Grotesque", "Grubby", "Grumpy", "Guilty",
			"Gullible", "Hairy", "Half", "Handsome", "Harmful", "Harmless", "Harsh", "Hateful", "Heavenly", "Helpful",
			"Hideous", "High", "Homely", "Honest", "Honoured", "Horrible", "Hopeful", "Hot", "Holy", "Huge",
			"Humble", "Hungry", "Husky", "Icy", "Idolized", "Imaginary", "Impolite", "Impressive", "Incredible", "Infamous",
			"Innocent", "Insecure", "Intelligent", "Interesting", "Irresponsible", "Irritating", "Itchy", "Jaded", "Jealous", "Jolly",
			"Joyful", "Kind", "Klutzy", "Knobby", "Large", "Last", "Lawful", "Lazy", "Lively", "Lonely",
			"Lost", "Loud", "Lovable", "Lovely", "Loyal", "Lucky", "Mad", "Magnificient", "Majestic", "Masculine",
			"Mature", "Mega", "Mean", "Meek", "Mellow", "Merry", "Messy", "Metallic", "Miserable", "Muddy",
			"Muffled", "Mysterious", "Naive", "Nasty", "Natural", "Naughty", "Neat", "Negative", "Nervous", "Nice",
			"Nimble", "Noisy", "Normal", "Nutty", "Obedient", "Obese", "Odd", "Offensive", "Old", "Optimal",
			"Ordinary", "Outgoing", "Outrageous", "Outstanding", "Pale", "Pink", "Passionate", "Peaceful", "Perfect", "Perky",
			"Petty", "Plain", "Playful", "Pleasant", "Polite", "Poor", "Popular", "Posh", "Positive", "Powerful",
			"Pretty", "Proper", "Punctual", "Pungent", "Pure", "Purple", "Quicky", "Questionable", "Quiet", "Quirky",
			"Radiant", "Rash", "Rapid", "Reckless", "Reasonable", "Reliable", "Remarkable", "Respectful", "Responsible", "Repulsive",
			"Rich", "Rotten", "Rough", "Round", "Rowdy", "Royal", "Robotic", "Rude", "Salty", "Sarcastic",
			"Scary", "Scrawny", "Selfish", "Serene", "Serious", "Shabby", "Shady", "Shallow", "Shameless", "Shiny",
			"Shoddy", "Short", "Shy", "Silent", "Silly", "Silver", "Simple", "Single", "Skinny", "Sleepy",
			"Slow", "Small", "Smart", "Smooth", "Smug", "Sneaky", "Sociable", "Sophisticated", "Sorrowful", "Sour",
			"Spectacular", "Speedy", "Spicy", "Spirited", "Splendid", "Square", "Stale", "Stingy", "Strange", "Strict",
			"Striking", "Strong", "Stunning", "Stupid", "Stylish", "Super", "Superb", "Superior", "Surprised", "Suspicious",
			"Sweaty", "Sweet", "Swift", "Sympathetic", "Tall", "Talkative", "Tame", "Tattered", "Tense", "Terrible",
			"Terrific", "Thirsty", "Thrifty", "Tidy", "Tiny", "Tired", "Tragic", "Trained", "Tricky", "Troubled",
			"Trustworthy", "Trusty", "Tubby", "Turbo", "Ugly", "Ultimate", "Unfit", "Unhappy", "Unfortunate", "Unique",
			"Unkempt", "Unlucky", "Upset", "Vague", "Vain", "Vengeful", "Victorious", "Vigilant", "Violet", "Villainous",
			"Virtual", "Warm", "Warped", "Wealthy", "Weak", "Weary", "Weird", "Whimsical", "White", "Wicked",
			"Wide", "Wild", "Winged", "Wise", "Witty", "Wonderful", "Worldly", "Worried", "Worthy", "Wrathful",
			"Wretched", "Wrong", "Yellow", "Young", "Zealous"
		};
	}

	internal static string GetName(bool Male, bool Female)
	{
		string text = " ";
		bool male = Male;
		if ((Male && Female) || (!Male && !Female))
		{
			male = false;
			if (Game1.Rnd.Next(0, 2) == 0)
			{
				male = true;
			}
		}
		else if (Female)
		{
			male = false;
		}
		string text2 = " ";
		return Game1.Rnd.Next(0, 7) switch
		{
			0 => GetNoun() + " " + GetNoun(), 
			1 => GetName(male) + " " + GetNoun(), 
			2 => GetNoun() + " " + GetName(male), 
			3 => GetName(male) + " " + GetNoun(), 
			4 => GetAdjective() + " " + GetName(male), 
			_ => GetAdjective() + " " + GetNoun(), 
		};
	}

	private static string GetNoun()
	{
		if (Nouns == null)
		{
			SetUpArrays();
		}
		return Nouns[Game1.Rnd.Next(0, Nouns.Length)];
	}

	private static string GetAdjective()
	{
		if (Nouns == null)
		{
			SetUpArrays();
		}
		return Adjectives[Game1.Rnd.Next(0, Adjectives.Length)];
	}

	private static string GetName(bool Male)
	{
		if (Nouns == null)
		{
			SetUpArrays();
		}
		if (Male)
		{
			return MaleNames[Game1.Rnd.Next(0, MaleNames.Length)];
		}
		return FemaleNames[Game1.Rnd.Next(0, FemaleNames.Length)];
	}
}
