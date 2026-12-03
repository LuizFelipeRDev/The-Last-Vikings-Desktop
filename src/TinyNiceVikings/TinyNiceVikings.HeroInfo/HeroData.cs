using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.BeachBattle.BattleSimulator;
using TinyNiceVikings.HeroInfo.HeroSpecials;
using TinyNiceVikings.VikingCharacters.VillagePeople;

namespace TinyNiceVikings.HeroInfo;

internal class HeroData
{
	private static List<int> HeroIndexesForStore;

	private static HeroInfoPack[] heroinfo;

	internal static int MaximumHeroLevel_StartsAtZero = 5;

	internal static Rectangle GetPooRectangle()
	{
		return new Rectangle(886, 448, 15, 24);
	}

	internal static Rectangle GetHeroPortraitRectangle(HEROTYPE herotype, ref Texture2D DrawWithThisTexture, bool IsEvolved = false)
	{
		DrawWithThisTexture = AssetContainer.PeopleSheet;
		Rectangle rectangle = new Rectangle(0, 0, 1000, 1000);
		rectangle = VillagePeopleData.GetVillagePeopleRectum(VillagePeoplePerson.DefaaultPlayerViking);
		switch (herotype)
		{
		case HEROTYPE.EricBloodaxe:
			rectangle = new Rectangle(124, 734, 20, 16);
			if (IsEvolved)
			{
				rectangle = new Rectangle(886, 717, 25, 27);
			}
			break;
		case HEROTYPE.SweynForkbeard:
			rectangle = new Rectangle(488, 956, 30, 25);
			if (IsEvolved)
			{
				rectangle = new Rectangle(748, 858, 33, 26);
			}
			break;
		case HEROTYPE.BorisOfBeard:
			rectangle = new Rectangle(593, 852, 30, 24);
			if (IsEvolved)
			{
				rectangle = new Rectangle(91, 708, 29, 25);
			}
			break;
		case HEROTYPE.RagnarTheVulgar:
			rectangle = new Rectangle(634, 903, 22, 27);
			if (IsEvolved)
			{
				rectangle = new Rectangle(721, 539, 29, 28);
			}
			break;
		case HEROTYPE.TrogdoorTheBold:
			rectangle = new Rectangle(556, 654, 32, 30);
			if (IsEvolved)
			{
				rectangle = new Rectangle(36, 563, 37, 31);
			}
			break;
		case HEROTYPE.ThorOfLightning:
			rectangle = new Rectangle(192, 934, 32, 29);
			if (IsEvolved)
			{
				rectangle = new Rectangle(26, 532, 39, 30);
			}
			break;
		case HEROTYPE.Poseidon:
			rectangle = new Rectangle(308, 992, 32, 27);
			if (IsEvolved)
			{
				rectangle = new Rectangle(36, 503, 37, 28);
			}
			break;
		case HEROTYPE.CharlotteBraids:
			rectangle = new Rectangle(469, 905, 32, 25);
			if (IsEvolved)
			{
				rectangle = new Rectangle(56, 476, 35, 26);
			}
			break;
		case HEROTYPE.OldorTwinSwords:
			rectangle = new Rectangle(597, 877, 29, 25);
			if (IsEvolved)
			{
				rectangle = new Rectangle(71, 448, 32, 27);
			}
			break;
		case HEROTYPE.ColinTheAcurate:
			rectangle = new Rectangle(597, 800, 24, 25);
			if (IsEvolved)
			{
				rectangle = new Rectangle(880, 690, 28, 26);
			}
			break;
		case HEROTYPE.BjornIronside:
			rectangle = new Rectangle(582, 827, 32, 24);
			if (IsEvolved)
			{
				rectangle = new Rectangle(873, 618, 29, 29);
			}
			break;
		case HEROTYPE.LaelTheMighty:
			rectangle = new Rectangle(721, 774, 32, 25);
			if (IsEvolved)
			{
				rectangle = new Rectangle(46, 420, 37, 27);
			}
			break;
		case HEROTYPE.UkritTheSupreme:
			rectangle = new Rectangle(721, 722, 32, 25);
			if (IsEvolved)
			{
				rectangle = new Rectangle(66, 393, 37, 26);
			}
			break;
		case HEROTYPE.EdgarLongSpear:
			rectangle = new Rectangle(726, 696, 20, 25);
			if (IsEvolved)
			{
				rectangle = new Rectangle(721, 511, 31, 27);
			}
			break;
		case HEROTYPE.ZikmundTheVictorious:
			rectangle = new Rectangle(721, 670, 31, 25);
			if (IsEvolved)
			{
				rectangle = new Rectangle(721, 482, 32, 28);
			}
			break;
		case HEROTYPE.HackettTheUgly:
			rectangle = new Rectangle(304, 905, 32, 28);
			if (IsEvolved)
			{
				rectangle = new Rectangle(0, 295, 37, 32);
			}
			break;
		case HEROTYPE.GalinaOfSerenity:
			rectangle = new Rectangle(721, 748, 32, 25);
			if (IsEvolved)
			{
				rectangle = new Rectangle(190, 301, 34, 28);
			}
			break;
		case HEROTYPE.PrincessValda:
			rectangle = new Rectangle(723, 644, 27, 25);
			if (IsEvolved)
			{
				rectangle = new Rectangle(866, 227, 30, 26);
			}
			break;
		case HEROTYPE.SharpArrowYaegar:
			rectangle = new Rectangle(721, 800, 30, 25);
			if (IsEvolved)
			{
				rectangle = new Rectangle(61, 192, 34, 29);
			}
			break;
		case HEROTYPE.BobelixTheLarge:
			rectangle = new Rectangle(312, 874, 32, 30);
			if (IsEvolved)
			{
				rectangle = new Rectangle(61, 160, 34, 31);
			}
			break;
		case HEROTYPE.HelmetHjalmar:
			rectangle = new Rectangle(747, 826, 19, 25);
			if (IsEvolved)
			{
				rectangle = new Rectangle(886, 501, 25, 27);
			}
			break;
		case HEROTYPE.VioletWaiola:
			rectangle = new Rectangle(357, 934, 24, 32);
			if (IsEvolved)
			{
				rectangle = new Rectangle(866, 195, 29, 31);
			}
			break;
		case HEROTYPE.TheodorTheFriendly:
			rectangle = new Rectangle(354, 967, 26, 24);
			if (IsEvolved)
			{
				rectangle = new Rectangle(866, 169, 29, 25);
			}
			break;
		case HEROTYPE.FafnirOfGreed:
			rectangle = new Rectangle(143, 992, 32, 32);
			if (IsEvolved)
			{
				rectangle = new Rectangle(0, 128, 36, 31);
			}
			break;
		case HEROTYPE.EgilOverlord:
			rectangle = new Rectangle(179, 904, 24, 29);
			if (IsEvolved)
			{
				rectangle = new Rectangle(870, 138, 30, 30);
			}
			break;
		case HEROTYPE.DivineProtectorAsmundr:
			rectangle = new Rectangle(557, 768, 32, 29);
			if (IsEvolved)
			{
				rectangle = new Rectangle(0, 96, 32, 31);
			}
			break;
		case HEROTYPE.BrunhildOfArmor:
			rectangle = new Rectangle(576, 685, 28, 26);
			if (IsEvolved)
			{
				rectangle = new Rectangle(81, 268, 29, 26);
			}
			break;
		case HEROTYPE.PiperKokopelli:
			rectangle = new Rectangle(576, 712, 28, 25);
			if (IsEvolved)
			{
				rectangle = new Rectangle(721, 163, 28, 25);
			}
			break;
		case HEROTYPE.EV_WestWindZephyrus:
			rectangle = new Rectangle(554, 738, 33, 29);
			if (IsEvolved)
			{
				rectangle = new Rectangle(401, 203, 30, 32);
			}
			break;
		case HEROTYPE.EV_PrincessVolva:
			rectangle = new Rectangle(377, 767, 35, 30);
			if (IsEvolved)
			{
				rectangle = new Rectangle(231, 269, 29, 31);
			}
			break;
		case HEROTYPE.ShakaMulu:
			rectangle = new Rectangle(394, 737, 31, 29);
			if (IsEvolved)
			{
				rectangle = new Rectangle(880, 529, 28, 29);
			}
			break;
		case HEROTYPE.Gacha_Hercules:
			rectangle = new Rectangle(366, 705, 41, 31);
			if (IsEvolved)
			{
				rectangle = new Rectangle(721, 285, 33, 32);
			}
			break;
		case HEROTYPE.EV_Virgo:
			rectangle = new Rectangle(202, 767, 34, 30);
			if (IsEvolved)
			{
				rectangle = new Rectangle(245, 238, 29, 30);
			}
			break;
		case HEROTYPE.HorusNebra:
			rectangle = new Rectangle(247, 798, 30, 23);
			if (IsEvolved)
			{
				rectangle = new Rectangle(556, 166, 32, 24);
			}
			break;
		case HEROTYPE.EV_HaconGrizzlebeard:
			rectangle = new Rectangle(886, 415, 26, 32);
			if (IsEvolved)
			{
				rectangle = new Rectangle(880, 559, 28, 32);
			}
			break;
		case HEROTYPE.Mustachio:
			rectangle = new Rectangle(157, 873, 30, 30);
			if (IsEvolved)
			{
				rectangle = new Rectangle(721, 254, 30, 30);
			}
			break;
		case HEROTYPE.EV_SagittariusChiron:
			rectangle = new Rectangle(189, 964, 32, 27);
			if (IsEvolved)
			{
				rectangle = new Rectangle(881, 592, 26, 25);
			}
			break;
		case HEROTYPE.MaarkuGodOfWar:
			rectangle = new Rectangle(401, 798, 35, 31);
			if (IsEvolved)
			{
				rectangle = new Rectangle(0, 64, 32, 31);
			}
			break;
		case HEROTYPE.KacperTreasureHunter:
			rectangle = new Rectangle(558, 623, 32, 30);
			if (IsEvolved)
			{
				rectangle = new Rectangle(556, 68, 34, 31);
			}
			break;
		case HEROTYPE.IcarusOfPeace:
			rectangle = new Rectangle(482, 933, 32, 22);
			if (IsEvolved)
			{
				rectangle = new Rectangle(239, 0, 31, 28);
			}
			break;
		case HEROTYPE.EV_SurtrBringerOfRagnarok:
			rectangle = new Rectangle(229, 739, 32, 27);
			if (IsEvolved)
			{
				rectangle = new Rectangle(391, 268, 32, 27);
			}
			break;
		case HEROTYPE.Gacha_JotunnFrostKnight:
			rectangle = new Rectangle(241, 705, 24, 32);
			if (IsEvolved)
			{
				rectangle = new Rectangle(556, 133, 32, 32);
			}
			break;
		case HEROTYPE.HeydarTheLion:
			rectangle = new Rectangle(184, 672, 28, 32);
			if (IsEvolved)
			{
				rectangle = new Rectangle(721, 189, 28, 32);
			}
			break;
		case HEROTYPE.Gacha_BoreasNorthWind:
			rectangle = new Rectangle(391, 582, 32, 32);
			if (IsEvolved)
			{
				rectangle = new Rectangle(721, 351, 32, 32);
			}
			break;
		case HEROTYPE.EV_ThemisLibra:
			rectangle = new Rectangle(391, 549, 32, 32);
			if (IsEvolved)
			{
				rectangle = new Rectangle(556, 249, 32, 32);
			}
			break;
		case HEROTYPE.EV_Pisces:
			rectangle = new Rectangle(401, 516, 30, 32);
			if (IsEvolved)
			{
				rectangle = new Rectangle(401, 332, 30, 32);
			}
			break;
		case HEROTYPE.EV_Scorpio:
			rectangle = new Rectangle(556, 516, 32, 19);
			if (IsEvolved)
			{
				rectangle = new Rectangle(721, 318, 32, 32);
			}
			break;
		case HEROTYPE.EV_GeminiPollux:
			rectangle = new Rectangle(556, 536, 32, 31);
			if (IsEvolved)
			{
				rectangle = new Rectangle(721, 222, 28, 31);
			}
			break;
		case HEROTYPE.EV_GeminiCastor:
			rectangle = new Rectangle(556, 568, 32, 22);
			if (IsEvolved)
			{
				rectangle = new Rectangle(556, 191, 32, 26);
			}
			break;
		case HEROTYPE.EV_Aries:
			rectangle = new Rectangle(556, 591, 32, 31);
			if (IsEvolved)
			{
				rectangle = new Rectangle(721, 450, 32, 31);
			}
			break;
		case HEROTYPE.EV_Taurus:
			rectangle = new Rectangle(556, 483, 32, 32);
			if (IsEvolved)
			{
				rectangle = new Rectangle(721, 384, 32, 32);
			}
			break;
		case HEROTYPE.EV_Capricorn:
			rectangle = new Rectangle(401, 484, 30, 31);
			if (IsEvolved)
			{
				rectangle = new Rectangle(396, 236, 31, 31);
			}
			break;
		case HEROTYPE.EV_Cancer:
			rectangle = new Rectangle(556, 451, 32, 31);
			if (IsEvolved)
			{
				rectangle = new Rectangle(721, 417, 32, 32);
			}
			break;
		case HEROTYPE.EV_Aquarius:
			rectangle = new Rectangle(171, 609, 32, 31);
			if (IsEvolved)
			{
				rectangle = new Rectangle(556, 218, 32, 30);
			}
			break;
		case HEROTYPE.EV_Medusa:
			rectangle = new Rectangle(171, 641, 32, 30);
			if (IsEvolved)
			{
				rectangle = new Rectangle(381, 296, 34, 32);
			}
			break;
		case HEROTYPE.SpikeBallOlek:
			rectangle = new Rectangle(720, 595, 31, 22);
			if (IsEvolved)
			{
				rectangle = new Rectangle(559, 42, 30, 25);
			}
			break;
		case HEROTYPE.VanceOfTheMoors:
			rectangle = new Rectangle(721, 568, 32, 26);
			if (IsEvolved)
			{
				rectangle = new Rectangle(394, 30, 32, 28);
			}
			break;
		case HEROTYPE.BorghildThePoisoner:
			rectangle = new Rectangle(236, 493, 32, 32);
			if (IsEvolved)
			{
				rectangle = new Rectangle(556, 100, 32, 32);
			}
			break;
		case HEROTYPE.PR_DaveRodden:
			rectangle = new Rectangle(723, 618, 29, 25);
			if (IsEvolved)
			{
				rectangle = new Rectangle(231, 60, 31, 26);
			}
			break;
		case HEROTYPE.PR_QueenThornbjorg:
			rectangle = new Rectangle(226, 554, 32, 30);
			if (IsEvolved)
			{
				rectangle = new Rectangle(241, 142, 29, 31);
			}
			break;
		case HEROTYPE.PR_CurlyHornKari:
			rectangle = new Rectangle(226, 526, 32, 27);
			if (IsEvolved)
			{
				rectangle = new Rectangle(236, 174, 30, 28);
			}
			break;
		case HEROTYPE.PR_Vermundr:
			rectangle = new Rectangle(236, 464, 32, 28);
			if (IsEvolved)
			{
				rectangle = new Rectangle(391, 59, 32, 28);
			}
			break;
		case HEROTYPE.PR_SinfjotliWolfHide:
			rectangle = new Rectangle(236, 439, 32, 24);
			if (IsEvolved)
			{
				rectangle = new Rectangle(371, 113, 36, 25);
			}
			break;
		case HEROTYPE.PR_HakiSeaKing:
			rectangle = new Rectangle(256, 408, 28, 30);
			if (IsEvolved)
			{
				rectangle = new Rectangle(721, 131, 28, 31);
			}
			break;
		case HEROTYPE.PR_HagbardSeaKing:
			rectangle = new Rectangle(266, 382, 26, 25);
			if (IsEvolved)
			{
				rectangle = new Rectangle(886, 473, 26, 27);
			}
			break;
		case HEROTYPE.PR_HalfdanRagnarsson:
			rectangle = new Rectangle(266, 358, 26, 23);
			if (IsEvolved)
			{
				rectangle = new Rectangle(721, 106, 27, 24);
			}
			break;
		case HEROTYPE.BlacksmithRegin:
			rectangle = new Rectangle(276, 329, 24, 28);
			if (IsEvolved)
			{
				rectangle = new Rectangle(116, 328, 31, 29);
			}
			break;
		case HEROTYPE.ShieldMaidenLagertha:
			rectangle = new Rectangle(401, 365, 30, 32);
			if (IsEvolved)
			{
				rectangle = new Rectangle(216, 109, 30, 32);
			}
			break;
		case HEROTYPE.PR_BerserkirHaraldr:
			rectangle = new Rectangle(401, 398, 30, 32);
			if (IsEvolved)
			{
				rectangle = new Rectangle(870, 105, 30, 32);
			}
			break;
		case HEROTYPE.PR_AlfhildrLightElf:
			rectangle = new Rectangle(401, 431, 30, 19);
			if (IsEvolved)
			{
				rectangle = new Rectangle(216, 87, 31, 21);
			}
			break;
		case HEROTYPE.EV_SantosClaws:
			rectangle = new Rectangle(218, 849, 30, 23);
			if (IsEvolved)
			{
				rectangle = new Rectangle(215, 824, 30, 24);
			}
			break;
		case HEROTYPE.PR_FasTheDruid:
			rectangle = new Rectangle(406, 451, 29, 32);
			if (IsEvolved)
			{
				rectangle = new Rectangle(236, 203, 32, 32);
			}
			break;
		case HEROTYPE.PR_ErikTheRed:
			rectangle = new Rectangle(556, 418, 32, 32);
			if (IsEvolved)
			{
				rectangle = new Rectangle(391, 170, 32, 32);
			}
			break;
		case HEROTYPE.PR_Eddie:
			rectangle = new Rectangle(556, 399, 32, 18);
			if (IsEvolved)
			{
				rectangle = new Rectangle(75, 248, 33, 20);
			}
			break;
		case HEROTYPE.PR_VidarFighterInWoods:
			rectangle = new Rectangle(556, 366, 32, 32);
			if (IsEvolved)
			{
				rectangle = new Rectangle(391, 139, 32, 30);
			}
			break;
		case HEROTYPE.PR_FlygjurGuardianSpirit:
			rectangle = new Rectangle(556, 338, 32, 27);
			if (IsEvolved)
			{
				rectangle = new Rectangle(81, 222, 30, 25);
			}
			break;
		case HEROTYPE.PR_KingVikarr:
			rectangle = new Rectangle(556, 315, 32, 22);
			if (IsEvolved)
			{
				rectangle = new Rectangle(376, 88, 35, 24);
			}
			break;
		case HEROTYPE.PR_JotunStarkadder:
			rectangle = new Rectangle(556, 282, 32, 32);
			if (IsEvolved)
			{
				rectangle = new Rectangle(556, 133, 32, 32);
			}
			break;
		case HEROTYPE.EV_SongTheCultivar:
			rectangle = new Rectangle(891, 286, 22, 31);
			if (IsEvolved)
			{
				rectangle = new Rectangle(239, 29, 30, 30);
			}
			break;
		case HEROTYPE.EV_PoyMalusDomestica:
			rectangle = new Rectangle(886, 318, 24, 25);
			if (IsEvolved)
			{
				rectangle = new Rectangle(875, 254, 29, 30);
			}
			break;
		case HEROTYPE.EV_SiebjornWulfmangler:
			rectangle = new Rectangle(564, 4, 32, 23);
			if (IsEvolved)
			{
				rectangle = new Rectangle(399, 0, 32, 28);
			}
			break;
		case HEROTYPE.PR_Kelso:
			rectangle = new Rectangle(545, 29, 32, 27);
			if (IsEvolved)
			{
				rectangle = new Rectangle(545, 0, 32, 28);
			}
			DrawWithThisTexture = AssetContainer.vikingCutscene;
			break;
		case HEROTYPE.PR_CharlesBarkley:
			rectangle = new Rectangle(895, 194, 25, 16);
			if (IsEvolved)
			{
				rectangle = new Rectangle(870, 110, 30, 26);
			}
			DrawWithThisTexture = AssetContainer.vikingCutscene;
			break;
		case HEROTYPE.PR_Lemon:
			rectangle = new Rectangle(890, 170, 26, 23);
			if (IsEvolved)
			{
				rectangle = new Rectangle(860, 22, 32, 26);
			}
			DrawWithThisTexture = AssetContainer.vikingCutscene;
			break;
		case HEROTYPE.EV_Coco:
			rectangle = new Rectangle(720, 43, 27, 28);
			if (IsEvolved)
			{
				rectangle = new Rectangle(860, 49, 32, 29);
			}
			DrawWithThisTexture = AssetContainer.vikingCutscene;
			break;
		case HEROTYPE.PR_Klo:
			rectangle = new Rectangle(710, 0, 29, 19);
			if (IsEvolved)
			{
				rectangle = new Rectangle(860, 0, 32, 21);
			}
			DrawWithThisTexture = AssetContainer.vikingCutscene;
			break;
		case HEROTYPE.PR_Heimdallr:
			rectangle = new Rectangle(710, 20, 29, 22);
			if (IsEvolved)
			{
				rectangle = new Rectangle(870, 79, 30, 30);
			}
			DrawWithThisTexture = AssetContainer.vikingCutscene;
			break;
		case HEROTYPE.PR_Skaukatts:
			rectangle = new Rectangle(900, 211, 24, 23);
			if (IsEvolved)
			{
				rectangle = new Rectangle(885, 137, 27, 32);
			}
			DrawWithThisTexture = AssetContainer.vikingCutscene;
			break;
		case HEROTYPE.EV_ChickenLicken:
			rectangle = new Rectangle(530, 57, 37, 32);
			if (IsEvolved)
			{
				rectangle = new Rectangle(530, 90, 37, 34);
			}
			DrawWithThisTexture = AssetContainer.vikingCutscene;
			break;
		case HEROTYPE.EV_DogHero:
			rectangle = new Rectangle(530, 152, 32, 26);
			if (IsEvolved)
			{
				rectangle = new Rectangle(530, 125, 38, 26);
			}
			DrawWithThisTexture = AssetContainer.vikingCutscene;
			break;
		}
		return rectangle;
	}

	internal static List<int> GetHeroDisplayIndexesForStore(Player player)
	{
		HeroIndexesForStore = new List<int>();
		for (int i = 0; i < player.herostatusinfo.herostatuses.Length; i++)
		{
			if (i < 55)
			{
				HeroIndexesForStore.Add(i);
				continue;
			}
			switch (i)
			{
			case 55:
				HeroIndexesForStore.Add(i);
				continue;
			case 56:
				HeroIndexesForStore.Add(i);
				continue;
			case 57:
				HeroIndexesForStore.Add(i);
				continue;
			case 58:
				HeroIndexesForStore.Add(i);
				continue;
			case 59:
				HeroIndexesForStore.Add(i);
				continue;
			}
			if (player.herostatusinfo.herostatuses[i].Getherocollectedstatus() != HeroCollectedState.NeverBeenFound)
			{
				HeroIndexesForStore.Add(i);
			}
		}
		return HeroIndexesForStore;
	}

	internal static GenericAttackUnit GetThisHero(HEROTYPE heroptype, int Level, int EvolutionLevel)
	{
		EvolutionLevel++;
		HeroInfoPack heroInfo = GetHeroInfo(heroptype);
		GenericAttackUnit genericAttackUnit = new GenericAttackUnit();
		genericAttackUnit.AttackDmg = heroInfo.HeroAttackStatsMin.AttackDmg + (heroInfo.HeroAttackStatsMax.AttackDmg - heroInfo.HeroAttackStatsMin.AttackDmg) / (float)MaximumHeroLevel_StartsAtZero * (float)Level;
		genericAttackUnit.Critical = heroInfo.HeroAttackStatsMin.Critical + (heroInfo.HeroAttackStatsMax.Critical - heroInfo.HeroAttackStatsMin.Critical) / (float)MaximumHeroLevel_StartsAtZero * (float)Level;
		genericAttackUnit.Evade = heroInfo.HeroAttackStatsMin.Evade + (heroInfo.HeroAttackStatsMax.Evade - heroInfo.HeroAttackStatsMin.Evade) / (float)MaximumHeroLevel_StartsAtZero * (float)Level;
		if (EvolutionLevel > 1)
		{
			genericAttackUnit.AttackDmg *= EvolutionLevel;
			genericAttackUnit.Critical *= EvolutionLevel;
			genericAttackUnit.Evade *= EvolutionLevel;
		}
		return genericAttackUnit;
	}

	internal static HEROSKILL GetThisHeroesLandBattleHeroSkill(HEROTYPE herotypetoretrieve)
	{
		HEROSKILL result = HEROSKILL.None;
		HeroInfoPack heroInfo = GetHeroInfo(herotypetoretrieve);
		bool flag = false;
		for (int i = 0; i < heroInfo.heroskills.Count; i++)
		{
			if (!flag && HeroSpecialsLandBattle.IsThisHeroSkillALandBattleSkill(heroInfo.heroskills[i].heroskill))
			{
				result = heroInfo.heroskills[i].heroskill;
			}
		}
		return result;
	}

	internal static HeroInfoPack GetHeroInfo(HEROTYPE herotypetoretrieve)
	{
		if (heroinfo == null)
		{
			SetUpEmptyHeroInfo();
		}
		if (heroinfo[(int)herotypetoretrieve] == null)
		{
			SetUpThisHeroInfo(herotypetoretrieve);
		}
		return heroinfo[(int)herotypetoretrieve];
	}

	private static void SetUpEmptyHeroInfo()
	{
		heroinfo = new HeroInfoPack[91];
	}

	private static void SetUpThisHeroInfo(HEROTYPE herotype)
	{
		switch (herotype)
		{
		case HEROTYPE.EricBloodaxe:
			heroinfo[0] = new HeroInfoPack(0, 0, 1, 1, 1, 10, 5, 5);
			heroinfo[0].heroskills.Add(new HeroSkillAndStats(HEROSKILL.CanonStrike_LB, 50f, 100f));
			break;
		case HEROTYPE.SweynForkbeard:
			heroinfo[1] = new HeroInfoPack(75, 0, 1, 2, 4, 5, 14, 8);
			heroinfo[1].heroskills.Add(new HeroSkillAndStats(HEROSKILL.MerchantSUpport_Barry__SWEEP, 10f, 50f));
			heroinfo[1].heroskills.Add(new HeroSkillAndStats(HEROSKILL.Nordicalypse_LB, 50f, 100f));
			break;
		case HEROTYPE.TrogdoorTheBold:
			heroinfo[2] = new HeroInfoPack(50, 0, 3, 3, 0, 20, 24, 0);
			heroinfo[2].heroskills.Add(new HeroSkillAndStats(HEROSKILL.MoreAmmoCapacity, 2f, 10f));
			heroinfo[2].heroskills.Add(new HeroSkillAndStats(HEROSKILL.MoreStartingAmmo, 1f, 5f));
			break;
		case HEROTYPE.RagnarTheVulgar:
			heroinfo[3] = new HeroInfoPack(65, 0, 0, 3, 1, 0, 20, 7);
			heroinfo[3].heroskills.Add(new HeroSkillAndStats(HEROSKILL.MoreAmmoCapacity, 3f, 15f));
			heroinfo[3].heroskills.Add(new HeroSkillAndStats(HEROSKILL.Trident_Wave_LB, 50f, 100f));
			break;
		case HEROTYPE.BorisOfBeard:
			heroinfo[4] = new HeroInfoPack(50, 0, 0, 3, 3, 0, 22, 10);
			heroinfo[4].heroskills.Add(new HeroSkillAndStats(HEROSKILL.FireWave_LB, 50f, 100f));
			break;
		case HEROTYPE.ThorOfLightning:
			heroinfo[5] = new HeroInfoPack(10, 0, 2, 4, 4, 6, 28, 8);
			heroinfo[5].heroskills.Add(new HeroSkillAndStats(HEROSKILL.LightningSpecialAttack_LB, 5f, 25f));
			break;
		case HEROTYPE.Poseidon:
			heroinfo[6] = new HeroInfoPack(10, 0, 0, 6, 3, 0, 40, 5);
			heroinfo[6].heroskills.Add(new HeroSkillAndStats(HEROSKILL.PercentageBoatDonotStopWhenMissRow__TRAIL, 20f, 100f));
			heroinfo[6].heroskills.Add(new HeroSkillAndStats(HEROSKILL.PercentChanceOfOneHitKill__EXPLOSION_ONHIT, 2f, 10f));
			heroinfo[6].heroskills.Add(new HeroSkillAndStats(HEROSKILL.GodOfWater_WaterSpecialAttack_LB, 50f, 100f));
			break;
		case HEROTYPE.CharlotteBraids:
			heroinfo[7] = new HeroInfoPack(85, 0, 1, 4, 0, 7, 20, 0);
			heroinfo[7].heroskills.Add(new HeroSkillAndStats(HEROSKILL.BoatStartingSpeed, 10f, 50f));
			heroinfo[7].heroskills.Add(new HeroSkillAndStats(HEROSKILL.BiggerBoostZone, 10f, 30f));
			break;
		case HEROTYPE.OldorTwinSwords:
			heroinfo[8] = new HeroInfoPack(70, 0, 1, 1, 3, 8, 15, 8);
			heroinfo[8].heroskills.Add(new HeroSkillAndStats(HEROSKILL.PercentageDamageBoostAgainstVehicles__EXPLOSION_ONHIT, 10f, 30f));
			break;
		case HEROTYPE.ColinTheAcurate:
			heroinfo[9] = new HeroInfoPack(70, 0, 1, 1, 2, 15, 10, 8);
			heroinfo[9].heroskills.Add(new HeroSkillAndStats(HEROSKILL.Nordicalypse_LB, 50f, 100f));
			break;
		case HEROTYPE.BjornIronside:
			heroinfo[10] = new HeroInfoPack(35, 0, 2, 4, 1, 8, 20, 3);
			heroinfo[10].heroskills.Add(new HeroSkillAndStats(HEROSKILL.EarnPercentMoreResources_LB, 5f, 25f));
			break;
		case HEROTYPE.BobelixTheLarge:
			heroinfo[11] = new HeroInfoPack(50, 0, 0, 3, 2, 0, 23, 7);
			heroinfo[11].heroskills.Add(new HeroSkillAndStats(HEROSKILL.BiggerBoostZone, 10f, 30f));
			heroinfo[11].heroskills.Add(new HeroSkillAndStats(HEROSKILL.BoatSpeed__TRAIL, 10f, 50f));
			heroinfo[11].heroskills.Add(new HeroSkillAndStats(HEROSKILL.MeteeorStorm_LB, 50f, 100f));
			break;
		case HEROTYPE.TheodorTheFriendly:
			heroinfo[12] = new HeroInfoPack(10, 0, 1, 5, 2, 3, 30, 8);
			heroinfo[12].heroskills.Add(new HeroSkillAndStats(HEROSKILL.PercentChanceOfOneHitKill__EXPLOSION_ONHIT, 2f, 10f));
			heroinfo[12].heroskills.Add(new HeroSkillAndStats(HEROSKILL.MoonPull_LB, 50f, 100f));
			break;
		case HEROTYPE.LaelTheMighty:
			heroinfo[13] = new HeroInfoPack(60, 0, 1, 4, 0, 8, 25, 0);
			heroinfo[13].heroskills.Add(new HeroSkillAndStats(HEROSKILL.PercentageBoatDonotStopWhenMissRow__TRAIL, 20f, 100f));
			heroinfo[13].heroskills.Add(new HeroSkillAndStats(HEROSKILL.FireWave_LB, 50f, 100f));
			break;
		case HEROTYPE.HackettTheUgly:
			heroinfo[14] = new HeroInfoPack(75, 0, 5, 2, 0, 22, 12, 0);
			heroinfo[14].heroskills.Add(new HeroSkillAndStats(HEROSKILL.WindsOfNjord__TRAIL_LB, 50f, 100f));
			break;
		case HEROTYPE.EdgarLongSpear:
			heroinfo[15] = new HeroInfoPack(95, 0, 0, 2, 2, 0, 15, 10);
			heroinfo[15].heroskills.Add(new HeroSkillAndStats(HEROSKILL.BiggerAmmoZone, 10f, 30f));
			break;
		case HEROTYPE.UkritTheSupreme:
			heroinfo[16] = new HeroInfoPack(10, 0, 1, 5, 2, 5, 31, 10);
			heroinfo[16].heroskills.Add(new HeroSkillAndStats(HEROSKILL.TeleportToNextCity, 3f, 15f));
			heroinfo[16].heroskills.Add(new HeroSkillAndStats(HEROSKILL.CanonStrike_LB, 50f, 100f));
			break;
		case HEROTYPE.VioletWaiola:
			heroinfo[17] = new HeroInfoPack(8, 0, 1, 7, 2, 8, 32, 8);
			heroinfo[17].heroskills.Add(new HeroSkillAndStats(HEROSKILL.AmmunitionCollectionIncreasedByX, 1f, 5f));
			heroinfo[17].heroskills.Add(new HeroSkillAndStats(HEROSKILL.MoreAmmoCapacity, 2f, 10f));
			heroinfo[17].heroskills.Add(new HeroSkillAndStats(HEROSKILL.FloralBarrage_LB, 50f, 100f));
			break;
		case HEROTYPE.ZikmundTheVictorious:
			heroinfo[18] = new HeroInfoPack(60, 0, 1, 3, 1, 5, 20, 5);
			heroinfo[18].heroskills.Add(new HeroSkillAndStats(HEROSKILL.PercentageChanceGet10AmmoEveryTimeYouTakeDamage, 50f, 100f));
			heroinfo[18].heroskills.Add(new HeroSkillAndStats(HEROSKILL.ValkyrieShield__SHIELD_LB, 50f, 100f));
			break;
		case HEROTYPE.FafnirOfGreed:
			heroinfo[19] = new HeroInfoPack(25, 0, 4, 4, 3, 12, 25, 4);
			heroinfo[19].heroskills.Add(new HeroSkillAndStats(HEROSKILL.GodOfWeapons_MoreChanceOfFindingWeapons, 2f, 10f));
			heroinfo[19].heroskills.Add(new HeroSkillAndStats(HEROSKILL.VortextOfShadows_LB, 50f, 100f));
			break;
		case HEROTYPE.IcarusOfPeace:
			heroinfo[20] = new HeroInfoPack(85, 0, 4, 2, 0, 20, 10, 0);
			heroinfo[20].heroskills.Add(new HeroSkillAndStats(HEROSKILL.BiggerBoostZone, 10f, 30f));
			heroinfo[20].heroskills.Add(new HeroSkillAndStats(HEROSKILL.WindsOfNjord__TRAIL_LB, 50f, 100f));
			break;
		case HEROTYPE.GalinaOfSerenity:
			heroinfo[21] = new HeroInfoPack(20, 0, 1, 5, 3, 5, 28, 10);
			heroinfo[21].heroskills.Add(new HeroSkillAndStats(HEROSKILL.ChanceAmmunitionWontBeSpentWhenFiring, 10f, 50f));
			heroinfo[21].heroskills.Add(new HeroSkillAndStats(HEROSKILL.PercentageChanceGet10AmmoEveryTimeYouTakeDamage, 50f, 100f));
			break;
		case HEROTYPE.PrincessValda:
			heroinfo[22] = new HeroInfoPack(30, 0, 2, 4, 2, 7, 30, 5);
			heroinfo[22].heroskills.Add(new HeroSkillAndStats(HEROSKILL.ValkyrieShield__SHIELD_LB, 50f, 100f));
			break;
		case HEROTYPE.SharpArrowYaegar:
			heroinfo[23] = new HeroInfoPack(5, 0, 1, 6, 3, 8, 32, 12);
			heroinfo[23].heroskills.Add(new HeroSkillAndStats(HEROSKILL.PercentChanceOfOneHitKill__EXPLOSION_ONHIT, 2f, 10f));
			heroinfo[23].heroskills.Add(new HeroSkillAndStats(HEROSKILL.MoonPull_LB, 50f, 100f));
			break;
		case HEROTYPE.KacperTreasureHunter:
			heroinfo[24] = new HeroInfoPack(10, 0, 1, 6, 1, 5, 35, 7);
			heroinfo[24].heroskills.Add(new HeroSkillAndStats(HEROSKILL.GodOfWeapons_MoreChanceOfFindingWeapons, 1f, 5f));
			heroinfo[24].heroskills.Add(new HeroSkillAndStats(HEROSKILL.GodOfWealthbetterGoldLootDrop, 5f, 25f));
			break;
		case HEROTYPE.EgilOverlord:
			heroinfo[25] = new HeroInfoPack(60, 0, 1, 4, 0, 5, 28, 0);
			heroinfo[25].heroskills.Add(new HeroSkillAndStats(HEROSKILL.FireWave_LB, 50f, 100f));
			break;
		case HEROTYPE.MaarkuGodOfWar:
			heroinfo[26] = new HeroInfoPack(5, 0, 1, 6, 3, 5, 38, 8);
			heroinfo[26].heroskills.Add(new HeroSkillAndStats(HEROSKILL.AutoFireRateOfFire, 2f, 0.4f));
			break;
		case HEROTYPE.DivineProtectorAsmundr:
			heroinfo[27] = new HeroInfoPack(5, 0, 2, 5, 3, 12, 33, 7);
			heroinfo[27].heroskills.Add(new HeroSkillAndStats(HEROSKILL.ValkyrieShield__SHIELD_LB, 50f, 100f));
			break;
		case HEROTYPE.HelmetHjalmar:
			heroinfo[28] = new HeroInfoPack(35, 0, 1, 5, 0, 5, 22, 3);
			heroinfo[28].heroskills.Add(new HeroSkillAndStats(HEROSKILL.PercentageBoostsAreUpgraded, 10f, 50f));
			heroinfo[28].heroskills.Add(new HeroSkillAndStats(HEROSKILL.PercentageBoatDonotStopWhenMissRow__TRAIL, 10f, 50f));
			break;
		case HEROTYPE.BrunhildOfArmor:
			heroinfo[29] = new HeroInfoPack(25, 0, 4, 4, 3, 12, 25, 4);
			heroinfo[29].heroskills.Add(new HeroSkillAndStats(HEROSKILL.PercentageBoatDonotStopWhenMissRow__TRAIL, 10f, 50f));
			heroinfo[29].heroskills.Add(new HeroSkillAndStats(HEROSKILL.ValkyrieShield__SHIELD_LB, 50f, 100f));
			break;
		case HEROTYPE.PiperKokopelli:
			heroinfo[30] = new HeroInfoPack(20, 0, 1, 6, 2, 5, 27, 8);
			heroinfo[30].heroskills.Add(new HeroSkillAndStats(HEROSKILL.PercentageDamageBoostAgainstVehicles__EXPLOSION_ONHIT, 10f, 50f));
			heroinfo[30].heroskills.Add(new HeroSkillAndStats(HEROSKILL.MeteeorStorm_LB, 50f, 100f));
			break;
		case HEROTYPE.EV_WestWindZephyrus:
			heroinfo[31] = new HeroInfoPack(0, 0, 1, 3, 3, 6, 25, 10);
			heroinfo[31].heroskills.Add(new HeroSkillAndStats(HEROSKILL.BoatSpeed__TRAIL, 2f, 25f));
			heroinfo[31].heroskills.Add(new HeroSkillAndStats(HEROSKILL.BoatStartingSpeed, 10f, 50f));
			heroinfo[31].heroskills.Add(new HeroSkillAndStats(HEROSKILL.PercentageBoostsAreUpgraded, 5f, 25f));
			heroinfo[31].heroskills.Add(new HeroSkillAndStats(HEROSKILL.WindsOfNjord__TRAIL_LB, 50f, 100f));
			break;
		case HEROTYPE.EV_PrincessVolva:
			heroinfo[32] = new HeroInfoPack(0, 0, 1, 4, 2, 4, 28, 8);
			heroinfo[32].heroskills.Add(new HeroSkillAndStats(HEROSKILL.GodOfWealthbetterGoldLootDrop, 4f, 20f));
			break;
		case HEROTYPE.ShakaMulu:
			heroinfo[33] = new HeroInfoPack(35, 0, 0, 6, 0, 0, 35, 0);
			heroinfo[33].heroskills.Add(new HeroSkillAndStats(HEROSKILL.PercentageChanceGet10AmmoEveryTimeYouTakeDamage, 50f, 100f));
			heroinfo[33].heroskills.Add(new HeroSkillAndStats(HEROSKILL.AmmunitionCollectionIncreasedByX, 1f, 5f));
			break;
		case HEROTYPE.Gacha_Hercules:
			heroinfo[34] = new HeroInfoPack(0, 0, 3, 5, 1, 20, 28, 5);
			heroinfo[34].heroskills.Add(new HeroSkillAndStats(HEROSKILL.ValkyrieShield__SHIELD_LB, 50f, 100f));
			heroinfo[34].heroskills.Add(new HeroSkillAndStats(HEROSKILL.PercentageChanceGet10AmmoEveryTimeYouTakeDamage, 50f, 100f));
			heroinfo[34].heroskills.Add(new HeroSkillAndStats(HEROSKILL.Nordicalypse_LB, 50f, 100f));
			break;
		case HEROTYPE.EV_Virgo:
			heroinfo[35] = new HeroInfoPack(0, 0, 1, 7, 2, 8, 36, 8);
			heroinfo[35].heroskills.Add(new HeroSkillAndStats(HEROSKILL.PercentageDamageBoostAgainstVehicles__EXPLOSION_ONHIT, 10f, 50f));
			heroinfo[35].heroskills.Add(new HeroSkillAndStats(HEROSKILL.AutoFireRateOfFire, 2f, 0.4f));
			heroinfo[35].heroskills.Add(new HeroSkillAndStats(HEROSKILL.VortextOfShadows_LB, 50f, 100f));
			break;
		case HEROTYPE.HorusNebra:
			heroinfo[36] = new HeroInfoPack(5, 0, 0, 5, 5, 3, 30, 15);
			heroinfo[36].heroskills.Add(new HeroSkillAndStats(HEROSKILL.ExtraStatIncreasePerBoatSeat__VIKINGPARTICLES, 0.1f, 0.5f));
			break;
		case HEROTYPE.EV_HaconGrizzlebeard:
			heroinfo[37] = new HeroInfoPack(0, 0, 1, 5, 3, 5, 28, 10);
			heroinfo[37].heroskills.Add(new HeroSkillAndStats(HEROSKILL.ExtraStatIncreasePerBoatSeat__VIKINGPARTICLES, 0.1f, 0.5f));
			heroinfo[37].heroskills.Add(new HeroSkillAndStats(HEROSKILL.ChanceAmmunitionWontBeSpentWhenFiring, 10f, 50f));
			heroinfo[37].heroskills.Add(new HeroSkillAndStats(HEROSKILL.Nordicalypse_LB, 50f, 100f));
			break;
		case HEROTYPE.Mustachio:
			heroinfo[38] = new HeroInfoPack(45, 0, 2, 3, 1, 10, 24, 5);
			heroinfo[38].heroskills.Add(new HeroSkillAndStats(HEROSKILL.MoreAmmoCapacity, 2f, 10f));
			heroinfo[38].heroskills.Add(new HeroSkillAndStats(HEROSKILL.BiggerBoostZone, 10f, 30f));
			heroinfo[38].heroskills.Add(new HeroSkillAndStats(HEROSKILL.RainOfSpiders_LB, 50f, 100f));
			break;
		case HEROTYPE.EV_SagittariusChiron:
			heroinfo[39] = new HeroInfoPack(0, 0, 1, 7, 2, 8, 36, 8);
			heroinfo[39].heroskills.Add(new HeroSkillAndStats(HEROSKILL.AutoFireRateOfFire, 2f, 0.4f));
			heroinfo[39].heroskills.Add(new HeroSkillAndStats(HEROSKILL.GodOfWater_WaterSpecialAttack_LB, 50f, 100f));
			break;
		case HEROTYPE.EV_SurtrBringerOfRagnarok:
			heroinfo[40] = new HeroInfoPack(0, 0, 1, 4, 5, 5, 25, 20);
			heroinfo[40].heroskills.Add(new HeroSkillAndStats(HEROSKILL.AutoFireRateOfFire, 2f, 0.4f));
			heroinfo[40].heroskills.Add(new HeroSkillAndStats(HEROSKILL.LightningSpecialAttack_LB, 3f, 15f));
			break;
		case HEROTYPE.Gacha_JotunnFrostKnight:
			heroinfo[41] = new HeroInfoPack(0, 0, 2, 4, 2, 8, 27, 8);
			heroinfo[41].heroskills.Add(new HeroSkillAndStats(HEROSKILL.PercentageDamageBoostAgainstVehicles__EXPLOSION_ONHIT, 10f, 50f));
			heroinfo[41].heroskills.Add(new HeroSkillAndStats(HEROSKILL.PercentChanceOfOneHitKill__EXPLOSION_ONHIT, 2f, 10f));
			heroinfo[41].heroskills.Add(new HeroSkillAndStats(HEROSKILL.VortextOfShadows_LB, 50f, 100f));
			break;
		case HEROTYPE.HeydarTheLion:
			heroinfo[42] = new HeroInfoPack(35, 0, 0, 5, 2, 0, 29, 8);
			heroinfo[42].heroskills.Add(new HeroSkillAndStats(HEROSKILL.MoreAmmoCapacity, 2f, 10f));
			heroinfo[42].heroskills.Add(new HeroSkillAndStats(HEROSKILL.PercentageBoatDonotStopWhenMissRow__TRAIL, 10f, 50f));
			heroinfo[42].heroskills.Add(new HeroSkillAndStats(HEROSKILL.FireWave_LB, 50f, 100f));
			break;
		case HEROTYPE.Gacha_BoreasNorthWind:
			heroinfo[43] = new HeroInfoPack(0, 0, 1, 3, 4, 3, 26, 12);
			heroinfo[43].heroskills.Add(new HeroSkillAndStats(HEROSKILL.BoatSpeed__TRAIL, 5f, 25f));
			heroinfo[43].heroskills.Add(new HeroSkillAndStats(HEROSKILL.BoatStartingSpeed, 10f, 50f));
			heroinfo[43].heroskills.Add(new HeroSkillAndStats(HEROSKILL.BiggerBoostZone, 10f, 30f));
			heroinfo[43].heroskills.Add(new HeroSkillAndStats(HEROSKILL.WindsOfNjord__TRAIL_LB, 5f, 25f));
			break;
		case HEROTYPE.EV_ThemisLibra:
			heroinfo[44] = new HeroInfoPack(0, 0, 1, 6, 3, 6, 33, 10);
			heroinfo[44].heroskills.Add(new HeroSkillAndStats(HEROSKILL.ExtraStatIncreasePerBoatSeat__VIKINGPARTICLES, 0.1f, 0.5f));
			heroinfo[44].heroskills.Add(new HeroSkillAndStats(HEROSKILL.FloralBarrage_LB, 50f, 100f));
			break;
		case HEROTYPE.EV_Pisces:
			heroinfo[45] = new HeroInfoPack(0, 0, 1, 7, 2, 8, 36, 8);
			heroinfo[45].heroskills.Add(new HeroSkillAndStats(HEROSKILL.PercentageDamageBoostAgainstVehicles__EXPLOSION_ONHIT, 15f, 75f));
			heroinfo[45].heroskills.Add(new HeroSkillAndStats(HEROSKILL.AxeCrescendo_LB, 50f, 100f));
			break;
		case HEROTYPE.EV_Scorpio:
			heroinfo[46] = new HeroInfoPack(0, 0, 2, 7, 1, 12, 36, 5);
			heroinfo[46].heroskills.Add(new HeroSkillAndStats(HEROSKILL.AutoFireRateOfFire, 2f, 0.4f));
			heroinfo[46].heroskills.Add(new HeroSkillAndStats(HEROSKILL.FloralBarrage_LB, 50f, 100f));
			break;
		case HEROTYPE.EV_GeminiPollux:
			heroinfo[47] = new HeroInfoPack(0, 0, 0, 7, 3, 0, 33, 14);
			heroinfo[47].heroskills.Add(new HeroSkillAndStats(HEROSKILL.EarnPercentMoreResources_LB, 5f, 25f));
			break;
		case HEROTYPE.EV_GeminiCastor:
			heroinfo[48] = new HeroInfoPack(0, 0, 3, 7, 0, 18, 34, 0);
			heroinfo[48].heroskills.Add(new HeroSkillAndStats(HEROSKILL.EarnPercentMoreResources_LB, 5f, 25f));
			break;
		case HEROTYPE.EV_Aries:
			heroinfo[49] = new HeroInfoPack(0, 0, 1, 8, 1, 5, 40, 5);
			heroinfo[49].heroskills.Add(new HeroSkillAndStats(HEROSKILL.AutoFireRateOfFire, 2f, 0.4f));
			break;
		case HEROTYPE.EV_Taurus:
			heroinfo[50] = new HeroInfoPack(0, 0, 1, 8, 1, 5, 38, 6);
			heroinfo[50].heroskills.Add(new HeroSkillAndStats(HEROSKILL.AutoFireRateOfFire, 2f, 0.4f));
			heroinfo[50].heroskills.Add(new HeroSkillAndStats(HEROSKILL.ValkyrieShield__SHIELD_LB, 50f, 100f));
			break;
		case HEROTYPE.EV_Capricorn:
			heroinfo[51] = new HeroInfoPack(0, 0, 1, 7, 2, 9, 35, 8);
			heroinfo[51].heroskills.Add(new HeroSkillAndStats(HEROSKILL.AutoFireRateOfFire, 2f, 0.4f));
			heroinfo[51].heroskills.Add(new HeroSkillAndStats(HEROSKILL.TeleportToNextCity, 3f, 15f));
			break;
		case HEROTYPE.EV_Cancer:
			heroinfo[52] = new HeroInfoPack(0, 0, 1, 7, 2, 10, 34, 8);
			heroinfo[52].heroskills.Add(new HeroSkillAndStats(HEROSKILL.AutoFireRateOfFire, 2f, 0.4f));
			heroinfo[52].heroskills.Add(new HeroSkillAndStats(HEROSKILL.GodOfFire_FireSpecialAttack_LB, 50f, 100f));
			break;
		case HEROTYPE.EV_Aquarius:
			heroinfo[53] = new HeroInfoPack(0, 0, 1, 6, 3, 6, 33, 10);
			heroinfo[53].heroskills.Add(new HeroSkillAndStats(HEROSKILL.AutoFireRateOfFire, 2f, 0.4f));
			heroinfo[53].heroskills.Add(new HeroSkillAndStats(HEROSKILL.GodOfWater_WaterSpecialAttack_LB, 50f, 100f));
			break;
		case HEROTYPE.EV_Medusa:
			heroinfo[54] = new HeroInfoPack(0, 0, 0, 5, 4, 0, 32, 15);
			heroinfo[54].heroskills.Add(new HeroSkillAndStats(HEROSKILL.FloralBarrage_LB, 50f, 100f));
			heroinfo[54].heroskills.Add(new HeroSkillAndStats(HEROSKILL.PercentChanceOfOneHitKill__EXPLOSION_ONHIT, 2f, 10f));
			heroinfo[54].heroskills.Add(new HeroSkillAndStats(HEROSKILL.GodOfWealthbetterGoldLootDrop, 4f, 20f));
			break;
		case HEROTYPE.SpikeBallOlek:
			heroinfo[55] = new HeroInfoPack(60, 0, 1, 4, 1, 5, 22, 4);
			heroinfo[55].heroskills.Add(new HeroSkillAndStats(HEROSKILL.MoreAmmoCapacity, 1f, 5f));
			heroinfo[55].heroskills.Add(new HeroSkillAndStats(HEROSKILL.BiggerBoostZone, 5f, 15f));
			break;
		case HEROTYPE.VanceOfTheMoors:
			heroinfo[56] = new HeroInfoPack(45, 0, 2, 3, 2, 8, 24, 7);
			heroinfo[56].heroskills.Add(new HeroSkillAndStats(HEROSKILL.BiggerAmmoZone, 5f, 15f));
			heroinfo[56].heroskills.Add(new HeroSkillAndStats(HEROSKILL.BiggerBoostZone, 5f, 15f));
			break;
		case HEROTYPE.BorghildThePoisoner:
			heroinfo[57] = new HeroInfoPack(0, 35, 2, 4, 2, 6, 18, 12);
			heroinfo[57].heroskills.Add(new HeroSkillAndStats(HEROSKILL.EarnPercentMoreResources_LB, 5f, 25f));
			break;
		case HEROTYPE.PR_DaveRodden:
			heroinfo[60] = new HeroInfoPack(0, 0, 2, 5, 3, 10, 28, 10);
			heroinfo[60].heroskills.Add(new HeroSkillAndStats(HEROSKILL.PercentageBoostsAreUpgraded, 10f, 50f));
			heroinfo[60].heroskills.Add(new HeroSkillAndStats(HEROSKILL.CrossOver_LB, 50f, 100f));
			break;
		case HEROTYPE.PR_QueenThornbjorg:
			heroinfo[61] = new HeroInfoPack(0, 0, 1, 3, 5, 3, 20, 20);
			heroinfo[61].heroskills.Add(new HeroSkillAndStats(HEROSKILL.GodOfWealthbetterGoldLootDrop, 5f, 25f));
			break;
		case HEROTYPE.PR_CurlyHornKari:
			heroinfo[62] = new HeroInfoPack(0, 0, 5, 2, 2, 15, 24, 8);
			heroinfo[62].heroskills.Add(new HeroSkillAndStats(HEROSKILL.MerchantSUpport_Barry__SWEEP, 20f, 100f));
			heroinfo[62].heroskills.Add(new HeroSkillAndStats(HEROSKILL.WindsOfNjord__TRAIL_LB, 50f, 100f));
			break;
		case HEROTYPE.PR_Vermundr:
			heroinfo[63] = new HeroInfoPack(0, 0, 1, 7, 2, 9, 32, 8);
			heroinfo[63].heroskills.Add(new HeroSkillAndStats(HEROSKILL.AxeCrescendo_LB, 50f, 100f));
			break;
		case HEROTYPE.PR_SinfjotliWolfHide:
			heroinfo[64] = new HeroInfoPack(0, 0, 1, 6, 3, 8, 30, 6);
			heroinfo[64].heroskills.Add(new HeroSkillAndStats(HEROSKILL.AmmunitionCollectionIncreasedByX, 1f, 5f));
			heroinfo[64].heroskills.Add(new HeroSkillAndStats(HEROSKILL.VortextOfShadows_LB, 50f, 100f));
			break;
		case HEROTYPE.PR_HakiSeaKing:
			heroinfo[65] = new HeroInfoPack(0, 0, 2, 5, 3, 10, 28, 10);
			heroinfo[65].heroskills.Add(new HeroSkillAndStats(HEROSKILL.BiggerAmmoZone, 5f, 15f));
			heroinfo[65].heroskills.Add(new HeroSkillAndStats(HEROSKILL.BiggerBoostZone, 5f, 15f));
			heroinfo[65].heroskills.Add(new HeroSkillAndStats(HEROSKILL.MoreAmmoCapacity, 1f, 5f));
			break;
		case HEROTYPE.PR_HagbardSeaKing:
			heroinfo[66] = new HeroInfoPack(0, 0, 1, 4, 4, 3, 25, 14);
			heroinfo[66].heroskills.Add(new HeroSkillAndStats(HEROSKILL.PercentageBoostsAreUpgraded, 5f, 25f));
			heroinfo[66].heroskills.Add(new HeroSkillAndStats(HEROSKILL.BiggerBoostZone, 5f, 15f));
			break;
		case HEROTYPE.PR_HalfdanRagnarsson:
			heroinfo[67] = new HeroInfoPack(0, 0, 1, 6, 2, 8, 29, 10);
			heroinfo[67].heroskills.Add(new HeroSkillAndStats(HEROSKILL.ChanceAmmunitionWontBeSpentWhenFiring, 10f, 50f));
			heroinfo[67].heroskills.Add(new HeroSkillAndStats(HEROSKILL.PercentageChanceGet10AmmoEveryTimeYouTakeDamage, 10f, 50f));
			break;
		case HEROTYPE.BlacksmithRegin:
			heroinfo[58] = new HeroInfoPack(10, 0, 1, 4, 3, 5, 30, 6);
			heroinfo[58].heroskills.Add(new HeroSkillAndStats(HEROSKILL.PercentageBoostsAreUpgraded, 25f, 100f));
			heroinfo[58].heroskills.Add(new HeroSkillAndStats(HEROSKILL.CanonStrike_LB, 50f, 100f));
			break;
		case HEROTYPE.ShieldMaidenLagertha:
			heroinfo[59] = new HeroInfoPack(30, 0, 1, 5, 1, 5, 22, 5);
			heroinfo[59].heroskills.Add(new HeroSkillAndStats(HEROSKILL.AmmunitionCollectionIncreasedByX, 1f, 5f));
			break;
		case HEROTYPE.PR_BerserkirHaraldr:
			heroinfo[68] = new HeroInfoPack(0, 0, 1, 8, 1, 4, 36, 4);
			heroinfo[68].heroskills.Add(new HeroSkillAndStats(HEROSKILL.MerchantSUpport_Barry__SWEEP, 20f, 100f));
			heroinfo[68].heroskills.Add(new HeroSkillAndStats(HEROSKILL.AxeCrescendo_LB, 50f, 100f));
			break;
		case HEROTYPE.PR_AlfhildrLightElf:
			heroinfo[69] = new HeroInfoPack(0, 0, 1, 6, 2, 6, 30, 10);
			heroinfo[69].heroskills.Add(new HeroSkillAndStats(HEROSKILL.TeleportToNextCity, 5f, 25f));
			heroinfo[69].heroskills.Add(new HeroSkillAndStats(HEROSKILL.MoonPull_LB, 50f, 100f));
			break;
		case HEROTYPE.EV_SantosClaws:
			heroinfo[70] = new HeroInfoPack(0, 0, 0, 5, 1, 2, 25, 6);
			heroinfo[70].heroskills.Add(new HeroSkillAndStats(HEROSKILL.GodOfWealthbetterGoldLootDrop, 10f, 50f));
			break;
		case HEROTYPE.PR_FasTheDruid:
			heroinfo[71] = new HeroInfoPack(0, 0, 4, 1, 5, 15, 19, 20);
			heroinfo[71].heroskills.Add(new HeroSkillAndStats(HEROSKILL.PercentageBoostsAreUpgraded, 25f, 100f));
			heroinfo[71].heroskills.Add(new HeroSkillAndStats(HEROSKILL.FloralBarrage_LB, 50f, 100f));
			break;
		case HEROTYPE.PR_ErikTheRed:
			heroinfo[72] = new HeroInfoPack(0, 0, 0, 7, 1, 3, 34, 7);
			heroinfo[72].heroskills.Add(new HeroSkillAndStats(HEROSKILL.BiggerAmmoZone, 10f, 30f));
			heroinfo[72].heroskills.Add(new HeroSkillAndStats(HEROSKILL.AxeCrescendo_LB, 50f, 100f));
			break;
		case HEROTYPE.PR_Eddie:
			heroinfo[73] = new HeroInfoPack(0, 0, 1, 5, 2, 6, 27, 11);
			heroinfo[73].heroskills.Add(new HeroSkillAndStats(HEROSKILL.MerchantSUpport_Barry__SWEEP, 20f, 100f));
			heroinfo[73].heroskills.Add(new HeroSkillAndStats(HEROSKILL.MeteeorStorm_LB, 50f, 100f));
			break;
		case HEROTYPE.PR_VidarFighterInWoods:
			heroinfo[74] = new HeroInfoPack(0, 0, 0, 8, 0, 1, 40, 1);
			heroinfo[74].heroskills.Add(new HeroSkillAndStats(HEROSKILL.BoatSpeed__TRAIL, 5f, 25f));
			heroinfo[74].heroskills.Add(new HeroSkillAndStats(HEROSKILL.BoatStartingSpeed, 10f, 50f));
			heroinfo[74].heroskills.Add(new HeroSkillAndStats(HEROSKILL.BiggerBoostZone, 10f, 30f));
			break;
		case HEROTYPE.PR_FlygjurGuardianSpirit:
			heroinfo[75] = new HeroInfoPack(0, 0, 0, 7, 3, 0, 33, 14);
			heroinfo[75].heroskills.Add(new HeroSkillAndStats(HEROSKILL.PercentageBoostsAreUpgraded, 15f, 75f));
			heroinfo[75].heroskills.Add(new HeroSkillAndStats(HEROSKILL.VortextOfShadows_LB, 50f, 100f));
			break;
		case HEROTYPE.PR_KingVikarr:
			heroinfo[76] = new HeroInfoPack(0, 0, 3, 7, 0, 16, 35, 0);
			heroinfo[76].heroskills.Add(new HeroSkillAndStats(HEROSKILL.MerchantSUpport_Barry__SWEEP, 10f, 50f));
			heroinfo[76].heroskills.Add(new HeroSkillAndStats(HEROSKILL.GodOfWealthbetterGoldLootDrop, 4f, 20f));
			break;
		case HEROTYPE.PR_JotunStarkadder:
			heroinfo[77] = new HeroInfoPack(0, 0, 2, 7, 1, 8, 36, 5);
			heroinfo[77].heroskills.Add(new HeroSkillAndStats(HEROSKILL.PercentageChanceGet10AmmoEveryTimeYouTakeDamage, 50f, 100f));
			heroinfo[77].heroskills.Add(new HeroSkillAndStats(HEROSKILL.AmmunitionCollectionIncreasedByX, 6f, 10f));
			break;
		case HEROTYPE.EV_SongTheCultivar:
			heroinfo[78] = new HeroInfoPack(0, 0, 2, 3, 3, 8, 25, 7);
			heroinfo[78].heroskills.Add(new HeroSkillAndStats(HEROSKILL.BiggerAmmoZone, 4f, 20f));
			heroinfo[78].heroskills.Add(new HeroSkillAndStats(HEROSKILL.Trident_Wave_LB, 50f, 100f));
			break;
		case HEROTYPE.EV_PoyMalusDomestica:
			heroinfo[79] = new HeroInfoPack(0, 0, 3, 3, 2, 7, 25, 8);
			heroinfo[79].heroskills.Add(new HeroSkillAndStats(HEROSKILL.BiggerAmmoZone, 4f, 20f));
			heroinfo[79].heroskills.Add(new HeroSkillAndStats(HEROSKILL.Trident_Wave_LB, 50f, 100f));
			break;
		case HEROTYPE.EV_SiebjornWulfmangler:
			heroinfo[80] = new HeroInfoPack(0, 0, 1, 4, 3, 6, 28, 8);
			heroinfo[80].heroskills.Add(new HeroSkillAndStats(HEROSKILL.MoreAmmoCapacity, 1f, 5f));
			heroinfo[80].heroskills.Add(new HeroSkillAndStats(HEROSKILL.PercentageBoatDonotStopWhenMissRow__TRAIL, 10f, 50f));
			heroinfo[80].heroskills.Add(new HeroSkillAndStats(HEROSKILL.MoonPull_LB, 10f, 50f));
			break;
		case HEROTYPE.PR_Kelso:
			heroinfo[81] = new HeroInfoPack(0, 0, 1, 4, 4, 5, 22, 13);
			heroinfo[81].heroskills.Add(new HeroSkillAndStats(HEROSKILL.GodOfFire_FireSpecialAttack_LB, 50f, 100f));
			break;
		case HEROTYPE.PR_CharlesBarkley:
			heroinfo[82] = new HeroInfoPack(0, 0, 1, 6, 3, 7, 31, 9);
			heroinfo[82].heroskills.Add(new HeroSkillAndStats(HEROSKILL.WindsOfNjord__TRAIL_LB, 50f, 100f));
			break;
		case HEROTYPE.PR_Lemon:
			heroinfo[83] = new HeroInfoPack(0, 0, 1, 3, 5, 3, 22, 17);
			heroinfo[83].heroskills.Add(new HeroSkillAndStats(HEROSKILL.GodOfWater_WaterSpecialAttack_LB, 50f, 100f));
			break;
		case HEROTYPE.EV_Coco:
			heroinfo[84] = new HeroInfoPack(0, 0, 3, 4, 3, 10, 28, 12);
			heroinfo[84].heroskills.Add(new HeroSkillAndStats(HEROSKILL.FloralBarrage_LB, 50f, 100f));
			break;
		case HEROTYPE.PR_Klo:
			heroinfo[85] = new HeroInfoPack(0, 0, 0, 3, 6, 0, 22, 20);
			heroinfo[85].heroskills.Add(new HeroSkillAndStats(HEROSKILL.MoonPull_LB, 50f, 100f));
			break;
		case HEROTYPE.PR_Heimdallr:
			heroinfo[86] = new HeroInfoPack(0, 0, 5, 4, 1, 15, 25, 8);
			heroinfo[86].heroskills.Add(new HeroSkillAndStats(HEROSKILL.RainOfSpiders_LB, 50f, 100f));
			break;
		case HEROTYPE.PR_Skaukatts:
			heroinfo[87] = new HeroInfoPack(0, 0, 1, 7, 1, 3, 36, 6);
			heroinfo[87].heroskills.Add(new HeroSkillAndStats(HEROSKILL.AxeCrescendo_LB, 50f, 100f));
			break;
		case HEROTYPE.EV_ChickenLicken:
			heroinfo[88] = new HeroInfoPack(0, 0, 0, 4, 2, 2, 22, 8);
			heroinfo[88].heroskills.Add(new HeroSkillAndStats(HEROSKILL.GodOfWealthbetterGoldLootDrop, 10f, 50f));
			break;
		case HEROTYPE.EV_DogHero:
			heroinfo[89] = new HeroInfoPack(0, 0, 1, 4, 1, 5, 22, 4);
			heroinfo[89].heroskills.Add(new HeroSkillAndStats(HEROSKILL.GodOfWealthbetterGoldLootDrop, 10f, 50f));
			break;
		}
	}
}
