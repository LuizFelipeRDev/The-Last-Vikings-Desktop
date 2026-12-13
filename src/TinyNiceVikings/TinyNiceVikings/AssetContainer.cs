using System;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter;
using PixelCharacter.Costumes;
using PixelCharacter.Speech;
using SEngine;
using SEngine.FileInOut;
using SpringAdvert;
using TinyNiceVikings.Audio;
using TinyNiceVikings.Economy;
using TinyNiceVikings.ExplodingFrontParticles;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.Iap;
using TinyNiceVikings.SignIn;

namespace TinyNiceVikings;

internal class AssetContainer
{
	internal static Texture2D UISheet;

	internal static Texture2D UISheetTwo;

	internal static Texture2D UISheetThree;

	internal static Texture2D SpriteSheet;

	internal static Texture2D AdvertSheet;

	internal static Texture2D WhaleFrames;

	internal static Texture2D WhaleFrames2;

	internal static Texture2D SerpentFrames;

	internal static Texture2D SpriteSheet2;

	internal static Texture2D EventSheet1;

	internal static Texture2D PeopleSheet;

	internal static Texture2D vikingIslands;

	internal static Texture2D vikingIslands2;

	internal static Texture2D vikingIslands3;

	internal static Texture2D landBattle;

	internal static Texture2D CreepSheet;

	internal static Texture2D vikingCutscene;

	internal static SpringFont GameFont;

	internal static SpringFont PixelFont;

	internal static SpringFont RevisedPixelFont;

	internal static SpringFont OutlinedFont;

	internal static bool[] LoadedFonts;

	internal static bool IsLoadingLanguageFont = false;

	internal static ContentManager contentManager;

	internal static Texture2D BoatSpriteSheet;

	internal static CostumeData costumeData;

	internal static CostumeData m_VillagerCostumeData;

	internal static CostumeData m_GhostCostumeData;

	internal static SkeletonData skeletonData;

	internal static SkeletonData SongkranskeletonData;

	internal static CostumeData SongkranCostumeData;

	internal static CostumeData m_SilverGoldCastleKnightCostumeData;

	internal static CostumeData m_TeepeeVillagerCostumeData;

	internal static CostumeData m_NeolithicVillager2CostumeData;

	internal static CostumeData m_BlackHornVillagerCostumeData;

	internal static CostumeData m_EskimoVillagerCostumeData;

	internal static CostumeData m_ForestDweller2CostumeData;

	internal static CostumeData m_CreepVillager3CostumeData;

	internal static CostumeData m_CastleKnight3CostumeData;

	internal static CostumeData m_ShrineVillagerCostumeData;

	internal static CostumeData m_AnthillVillagerCostumeData;

	internal static CostumeData m_SkyVillagerCostumeData;

	internal static CostumeData m_RedCastleKnightCostumeData;

	internal static CostumeData m_BlueCastleKnightCostumeData;

	internal static CostumeData m_CastleKnight2CostumeData;

	internal static CostumeData m_GoldenCastleKnightCostumeData;

	internal static CostumeData m_CreepVillager2CostumeData;

	internal static CostumeData m_NeolithicVillagerCostumeData;

	internal static CostumeData m_DesertCastleGuardCostumeData;

	internal static CostumeData m_DesertDwellerCostumeData;

	internal static CostumeData m_ValkyrieTribeCostumeData;

	internal static CostumeData m_CastleKnight1CostumeData;

	internal static CostumeData m_ForestDwellerCostumeData;

	internal static CostumeData m_CreepVillagerCostumeData;

	internal static CostumeData m_CreepSnowVillagerCostumeData;

	internal static SkeletonData skeletonCreepVillagerData;

	internal static CostumeData m_CreepFlowerVillagerCostumeData;

	internal static CostumeData m_CreepRockMonsterCostumeData;

	internal static CostumeData m_CreepHayTreeMonsterCostumeData;

	internal static CostumeData m_CreepDarkTreeMonsterCostumeData;

	internal static CostumeData m_CreepTreeMonsterCostumeData;

	internal static SkeletonData skeletonCreepMonsterData;

	internal static CostumeData m_CreepFireTrojanCostumeData;

	internal static CostumeData m_CreepBasicTrojanCostumeData;

	internal static SkeletonData skeletonCreepTrojanData;

	internal static float TextBoxTextSize = 3f;

	internal static float TextScaleFour = 4f;

	internal static float TextScaleFive = 5f;

	internal static float TextScaleSix = 6f;

	internal static float TextScaleTwo = 2f;

	internal static bool IsChristmas = false;

	internal static SpriteBatch pointspritebatch;

	internal static void LoadAssets(ContentManager contentmanager)
	{
		contentManager = contentmanager;
		IsChristmas = false;
		GameFlags.IsSongkran = false;
		if (DateTime.Now.Month == 12)
		{
		}
		if (DateTime.Now.Month != 4 || DateTime.Now.Day >= 19 || DateTime.Now.Day > 8)
		{
		}
		if (DateTime.Now.Year != 2017 || (DateTime.Now.Month == 1 && DateTime.Now.Day >= 24) || DateTime.Now.Month != 2 || DateTime.Now.Day <= 6)
		{
		}
		if (DateTime.Now.Year != 2017 || DateTime.Now.Month != 2 || DateTime.Now.Day < 3 || DateTime.Now.Month != 2 || DateTime.Now.Day <= 15)
		{
		}
		if (DateTime.Now.Year != 2017 || DateTime.Now.Month != 4 || DateTime.Now.Day <= 24)
		{
		}
		if (DateTime.Now.Year != 2018 || DateTime.Now.Month != 2 || DateTime.Now.Day < 16 || DateTime.Now.Month != 2 || DateTime.Now.Day <= 25)
		{
		}
		bool isDefaultSpriteSheet = false;
		if (IsChristmas)
		{
			SpriteSheet = contentmanager.Load<Texture2D>("SpriteSheet_Xmas");
		}
		else if (GameFlags.IsSongkran)
		{
			SpriteSheet = contentmanager.Load<Texture2D>("SpriteSheet_SongKran");
		}
		else if (GameFlags.IsCNY || GameFlags.IsCNYTwo)
		{
			SpriteSheet = contentmanager.Load<Texture2D>("SpriteSheet_CNY");
		}
		else
		{
			SpriteSheet = contentmanager.Load<Texture2D>("SpriteSheet");
			isDefaultSpriteSheet = true;
		}
		if (GameFlags.IsEaster)
		{
			SpriteSheet = contentmanager.Load<Texture2D>("SpriteSheet_Easter");
			isDefaultSpriteSheet = false;
		}
		if (isDefaultSpriteSheet)
		{
			LootCaveSignPatch.Apply(SpriteSheet);
		}
		SoundEffectsManager.LoadSplashSound();
	}

	internal static void CheckFont(ContentManager contentmanager)
	{
	}

	internal static void LoadAssetsDuringSplash(ContentManager contentmanager)
	{
		Game1.iaprealcostholder = new IAP_RealMoneyCostHolder();
		vikingCutscene = contentmanager.Load<Texture2D>("vikingCutscene");
		SpriteSheet2 = contentmanager.Load<Texture2D>("vikingSpriteSheet2");
		PeopleSheet = contentmanager.Load<Texture2D>("PeopleSheet");
		vikingIslands = contentmanager.Load<Texture2D>("vikingIslands");
		vikingIslands2 = contentmanager.Load<Texture2D>("vikingIslands2");
		vikingIslands3 = contentmanager.Load<Texture2D>("vikingIslands3");
		landBattle = contentmanager.Load<Texture2D>("LandBattle");
		if (IsChristmas)
		{
			UISheet = contentmanager.Load<Texture2D>("UISheet_Xmas");
		}
		else
		{
			UISheet = contentmanager.Load<Texture2D>("UISheet");
		}
		CheckFont(contentmanager);
		UISheetTwo = contentmanager.Load<Texture2D>("UISheetTwo");
		UISheetThree = contentmanager.Load<Texture2D>("UISheetThree");
		CreepSheet = contentmanager.Load<Texture2D>("CreepSheet");
		BoatSpriteSheet = contentmanager.Load<Texture2D>("BoatSheet");
		TextBoxWithAnchor.SetSpringFontToUse(PixelFont);
		TextBoxWithAnchor.SetTextureToUse(SpriteSheet2);
		TextBoxWithAnchor.SetDefaultSpeechBubbleParams(VikingSpeechBubbleGenerator.GetVikingsSpeechBubbleParams());
		Game1.signincontroller = new SigninController();
		SoundEffectsManager.LoadSFX();
		Game1.levelupcosts = new LevelUpCost();
		ExplodingCoinsManager.GetInstance().Init();
		float num = SEngine.Game1.ScreenResolution.X / Sengine.ReferenceScreenRes.X;
		TextBoxTextSize = (float)Math.Round(3f * num) * (Sengine.ReferenceScreenRes.X / SEngine.Game1.ScreenResolution.X);
		TextScaleFour = (float)Math.Round(4f * num) * (Sengine.ReferenceScreenRes.X / SEngine.Game1.ScreenResolution.X);
		TextScaleFive = (float)Math.Round(5f * num) * (Sengine.ReferenceScreenRes.X / SEngine.Game1.ScreenResolution.X);
		TextScaleSix = (float)Math.Round(6f * num) * (Sengine.ReferenceScreenRes.X / SEngine.Game1.ScreenResolution.X);
		TextScaleTwo = (float)Math.Round(2f * num) * (Sengine.ReferenceScreenRes.X / SEngine.Game1.ScreenResolution.X);
		if (!AdvertManager.ThereAreVideoAdsToShow() && !AdvertManager.IsCheckingForAvailableAds())
		{
			AdvertManager.FetchVideoAds();
		}
	}

	internal static void LoadSkeletonAndCostumeData()
	{
		InitSkeletonData();
		InitCostumeData();
	}

	private static void InitSkeletonData()
	{
		CSVFileReader reader = new CSVFileReader();
		LoadOne(reader);
		LoadTwo(reader);
		LoadThree(reader);
		LoadFour(reader);
	}

	private static void LoadOne(CSVFileReader reader)
	{
		reader.Read("SkeletonCSV.csv");
		skeletonData = SkeletonCSVParser.ParseSkeletonData(reader, Game1.Rnd);
		reader.Read("SongkranSkeletonCSV.csv");
		SongkranskeletonData = SkeletonCSVParser.ParseSkeletonData(reader, Game1.Rnd);
	}

	private static void LoadTwo(CSVFileReader reader)
	{
		reader.Read("CreepVillagerSkeletonCSV.csv");
		skeletonCreepVillagerData = SkeletonCSVParser.ParseSkeletonData(reader, Game1.Rnd);
	}

	private static void LoadThree(CSVFileReader reader)
	{
		reader.Read("CreepMonsterSkeletonCSV.csv");
		skeletonCreepMonsterData = SkeletonCSVParser.ParseSkeletonData(reader, Game1.Rnd);
	}

	private static void LoadFour(CSVFileReader reader)
	{
		reader.Read("CreepTrojanSkeletonCSV.csv");
		skeletonCreepTrojanData = SkeletonCSVParser.ParseSkeletonData(reader, Game1.Rnd);
	}

	private static void InitCostumeData()
	{
		CSVFileReader reader = new CSVFileReader();
		Init1(reader);
		Init2(reader);
		Init3(reader);
		Init4(reader);
		Init5(reader);
		Init6(reader);
		Init7(reader);
		Init8(reader);
		Init9(reader);
		Init10(reader);
		Init11(reader);
		Init12(reader);
		Init13(reader);
		Init14(reader);
		Init15(reader);
		Init16(reader);
		Init17(reader);
		Init18(reader);
		Init19(reader);
		Init20(reader);
		Init21(reader);
		Init22(reader);
		Init23(reader);
		Init24(reader);
		Init25(reader);
		Init26(reader);
		Init27(reader);
		Init28(reader);
		Init29(reader);
		Init30(reader);
		Init31(reader);
		Init32(reader);
		Init33(reader);
		Init34(reader);
	}

	private static void Init1(CSVFileReader reader)
	{
		reader.Read("CostumeCSV.csv");
		costumeData = CostumeCSVParser.ParseCSVData(reader, skeletonData);
		reader.Read("SongkranCostumeCSV.csv");
		SongkranCostumeData = CostumeCSVParser.ParseCSVData(reader, skeletonData);
	}

	private static void Init2(CSVFileReader reader)
	{
		reader.Read("VillagerCostumeCSV.csv");
		m_VillagerCostumeData = CostumeCSVParser.ParseCSVData(reader, skeletonData);
	}

	private static void Init3(CSVFileReader reader)
	{
		reader.Read("ZombieCostumeCSV.csv");
		m_GhostCostumeData = CostumeCSVParser.ParseCSVData(reader, skeletonData);
	}

	private static void Init4(CSVFileReader reader)
	{
		reader.Read("CreepVillagerCostumeCSV.csv");
		m_CreepVillagerCostumeData = CostumeCSVParser.ParseCSVData(reader, skeletonCreepVillagerData);
	}

	private static void Init5(CSVFileReader reader)
	{
		reader.Read("CreepForestDwellerCostumeCSV.csv");
		m_ForestDwellerCostumeData = CostumeCSVParser.ParseCSVData(reader, skeletonCreepVillagerData);
	}

	private static void Init6(CSVFileReader reader)
	{
		reader.Read("CreepCastleKnight1CostumeCSV.csv");
		m_CastleKnight1CostumeData = CostumeCSVParser.ParseCSVData(reader, skeletonCreepVillagerData);
	}

	private static void Init7(CSVFileReader reader)
	{
		reader.Read("CreepValkyrieTribeCostumeCSV.csv");
		m_ValkyrieTribeCostumeData = CostumeCSVParser.ParseCSVData(reader, skeletonCreepVillagerData);
	}

	private static void Init8(CSVFileReader reader)
	{
		reader.Read("CreepDesertDwellerCostumeCSV.csv");
		m_DesertDwellerCostumeData = CostumeCSVParser.ParseCSVData(reader, skeletonCreepVillagerData);
	}

	private static void Init9(CSVFileReader reader)
	{
		reader.Read("CreepDesertCastleGuardCostumeCSV.csv");
		m_DesertCastleGuardCostumeData = CostumeCSVParser.ParseCSVData(reader, skeletonCreepVillagerData);
	}

	private static void Init10(CSVFileReader reader)
	{
		reader.Read("CreepTreeMonsterCostumeCSV.csv");
		m_CreepTreeMonsterCostumeData = CostumeCSVParser.ParseCSVData(reader, skeletonCreepMonsterData);
	}

	private static void Init11(CSVFileReader reader)
	{
		reader.Read("CreepDarkTreeMonsterCostumeCSV.csv");
		m_CreepDarkTreeMonsterCostumeData = CostumeCSVParser.ParseCSVData(reader, skeletonCreepMonsterData);
	}

	private static void Init12(CSVFileReader reader)
	{
		reader.Read("CreepHayTreeMonsterCostumeCSV.csv");
		m_CreepHayTreeMonsterCostumeData = CostumeCSVParser.ParseCSVData(reader, skeletonCreepMonsterData);
	}

	private static void Init13(CSVFileReader reader)
	{
		reader.Read("CreepRockMonsterCostumeCSV.csv");
		m_CreepRockMonsterCostumeData = CostumeCSVParser.ParseCSVData(reader, skeletonCreepMonsterData);
	}

	private static void Init14(CSVFileReader reader)
	{
		reader.Read("CreepFlowerVillagerCostumeCSV.csv");
		m_CreepFlowerVillagerCostumeData = CostumeCSVParser.ParseCSVData(reader, skeletonCreepMonsterData);
	}

	private static void Init15(CSVFileReader reader)
	{
		reader.Read("CreepBasicTrojanCostumeCSV.csv");
		m_CreepBasicTrojanCostumeData = CostumeCSVParser.ParseCSVData(reader, skeletonCreepTrojanData);
	}

	private static void Init16(CSVFileReader reader)
	{
		reader.Read("CreepFireTrojanCostumeCSV.csv");
		m_CreepFireTrojanCostumeData = CostumeCSVParser.ParseCSVData(reader, skeletonCreepTrojanData);
	}

	private static void Init17(CSVFileReader reader)
	{
		reader.Read("CreepNeolithicVillagerCostumeCSV.csv");
		m_NeolithicVillagerCostumeData = CostumeCSVParser.ParseCSVData(reader, skeletonCreepVillagerData);
	}

	private static void Init18(CSVFileReader reader)
	{
		reader.Read("CreepVillager2CostumeCSV.csv");
		m_CreepVillager2CostumeData = CostumeCSVParser.ParseCSVData(reader, skeletonCreepVillagerData);
	}

	private static void Init19(CSVFileReader reader)
	{
		reader.Read("CreepGoldenCastleKnightCostumeCSV.csv");
		m_GoldenCastleKnightCostumeData = CostumeCSVParser.ParseCSVData(reader, skeletonCreepVillagerData);
	}

	private static void Init20(CSVFileReader reader)
	{
		reader.Read("CreepCastleKnight2CostumeCSV.csv");
		m_CastleKnight2CostumeData = CostumeCSVParser.ParseCSVData(reader, skeletonCreepVillagerData);
	}

	private static void Init21(CSVFileReader reader)
	{
		reader.Read("CreepBlueCastleKnightCostumeCSV.csv");
		m_BlueCastleKnightCostumeData = CostumeCSVParser.ParseCSVData(reader, skeletonCreepVillagerData);
	}

	private static void Init22(CSVFileReader reader)
	{
		reader.Read("CreepRedCastleKnightCostumeCSV.csv");
		m_RedCastleKnightCostumeData = CostumeCSVParser.ParseCSVData(reader, skeletonCreepVillagerData);
	}

	private static void Init23(CSVFileReader reader)
	{
		reader.Read("CreepSkyVillagerCostumeCSV.csv");
		m_SkyVillagerCostumeData = CostumeCSVParser.ParseCSVData(reader, skeletonCreepVillagerData);
	}

	private static void Init24(CSVFileReader reader)
	{
		reader.Read("CreepAnthillVillagerCostumeCSV.csv");
		m_AnthillVillagerCostumeData = CostumeCSVParser.ParseCSVData(reader, skeletonCreepVillagerData);
	}

	private static void Init25(CSVFileReader reader)
	{
		reader.Read("CreepShrineVillagerCostumeCSV.csv");
		m_ShrineVillagerCostumeData = CostumeCSVParser.ParseCSVData(reader, skeletonCreepVillagerData);
	}

	private static void Init26(CSVFileReader reader)
	{
		reader.Read("CreepCastleKnight3CostumeCSV.csv");
		m_CastleKnight3CostumeData = CostumeCSVParser.ParseCSVData(reader, skeletonCreepVillagerData);
	}

	private static void Init27(CSVFileReader reader)
	{
		reader.Read("CreepVillager3CostumeCSV.csv");
		m_CreepVillager3CostumeData = CostumeCSVParser.ParseCSVData(reader, skeletonCreepVillagerData);
	}

	private static void Init28(CSVFileReader reader)
	{
		reader.Read("CreepForestDweller2CostumeCSV.csv");
		m_ForestDweller2CostumeData = CostumeCSVParser.ParseCSVData(reader, skeletonCreepVillagerData);
	}

	private static void Init29(CSVFileReader reader)
	{
		reader.Read("CreepEskimoVillagerCostumeCSV.csv");
		m_EskimoVillagerCostumeData = CostumeCSVParser.ParseCSVData(reader, skeletonCreepVillagerData);
	}

	private static void Init30(CSVFileReader reader)
	{
		reader.Read("CreepBlackHornVillagerCostumeCSV.csv");
		m_BlackHornVillagerCostumeData = CostumeCSVParser.ParseCSVData(reader, skeletonCreepVillagerData);
	}

	private static void Init31(CSVFileReader reader)
	{
		reader.Read("CreepNeolithicVillager2CostumeCSV.csv");
		m_NeolithicVillager2CostumeData = CostumeCSVParser.ParseCSVData(reader, skeletonCreepVillagerData);
	}

	private static void Init32(CSVFileReader reader)
	{
		reader.Read("CreepTeepeeVillagerCostumeCSV.csv");
		m_TeepeeVillagerCostumeData = CostumeCSVParser.ParseCSVData(reader, skeletonCreepVillagerData);
	}

	private static void Init33(CSVFileReader reader)
	{
		reader.Read("CreepSilverGoldCastleKnightCostumeCSV.csv");
		m_SilverGoldCastleKnightCostumeData = CostumeCSVParser.ParseCSVData(reader, skeletonCreepVillagerData);
	}

	private static void Init34(CSVFileReader reader)
	{
		reader.Read("CreepSnowVillagerCostumeCSV.csv");
		m_CreepSnowVillagerCostumeData = CostumeCSVParser.ParseCSVData(reader, skeletonCreepVillagerData);
	}
}
