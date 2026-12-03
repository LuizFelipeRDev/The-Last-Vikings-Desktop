using System.Collections.Generic;
using TinyNiceVikings.Game.World.Data;
using TinyNiceVikings.HeroInfo.Locations;

namespace TinyNiceVikings.HeroInfo;

internal class HeroLocations
{
	internal static HeroLocationInfo[] herolocation_Info;

	private HeroesPerTown[] HeroesByTown;

	internal static void SetUpHeroLocations()
	{
		herolocation_Info = new HeroLocationInfo[90];
		for (int i = 0; i < herolocation_Info.Length; i++)
		{
			switch ((HEROTYPE)i)
			{
			case HEROTYPE.EricBloodaxe:
				herolocation_Info[i] = new HeroLocationInfo(0, 0, 0, 0, 0, 0);
				break;
			case HEROTYPE.SweynForkbeard:
				herolocation_Info[i] = new HeroLocationInfo(-1, -1, -1, -1, -1, -1);
				break;
			case HEROTYPE.TrogdoorTheBold:
				herolocation_Info[i] = new HeroLocationInfo(0, 4, 13, 3, 60, 50);
				break;
			case HEROTYPE.RagnarTheVulgar:
				herolocation_Info[i] = new HeroLocationInfo(0, 4, 6, 3, 75, 65);
				break;
			case HEROTYPE.BorisOfBeard:
				herolocation_Info[i] = new HeroLocationInfo(0, 3, 8, 2, 80, 50);
				break;
			case HEROTYPE.ThorOfLightning:
				herolocation_Info[i] = new HeroLocationInfo(2, 5, 16, 1, 50, 10);
				break;
			case HEROTYPE.Poseidon:
				herolocation_Info[i] = new HeroLocationInfo(3, 6, 8, 1, 50, 10);
				break;
			case HEROTYPE.CharlotteBraids:
				herolocation_Info[i] = new HeroLocationInfo(0, -1, 9, 4, 75, 85);
				break;
			case HEROTYPE.OldorTwinSwords:
				herolocation_Info[i] = new HeroLocationInfo(1, 4, 2, 4, 60, 70);
				break;
			case HEROTYPE.ColinTheAcurate:
				herolocation_Info[i] = new HeroLocationInfo(0, 5, 17, 4, 65, 70);
				break;
			case HEROTYPE.BjornIronside:
				herolocation_Info[i] = new HeroLocationInfo(2, 5, 18, 2, 65, 35);
				break;
			case HEROTYPE.BobelixTheLarge:
				herolocation_Info[i] = new HeroLocationInfo(1, 4, 7, 3, 50, 50);
				break;
			case HEROTYPE.TheodorTheFriendly:
				herolocation_Info[i] = new HeroLocationInfo(3, 5, 13, 3, 50, 10);
				break;
			case HEROTYPE.LaelTheMighty:
				herolocation_Info[i] = new HeroLocationInfo(0, 3, 15, 3, 70, 60);
				break;
			case HEROTYPE.HackettTheUgly:
				herolocation_Info[i] = new HeroLocationInfo(0, 3, 14, 4, 60, 75);
				break;
			case HEROTYPE.EdgarLongSpear:
				herolocation_Info[i] = new HeroLocationInfo(0, -1, 5, 5, 80, 95);
				break;
			case HEROTYPE.UkritTheSupreme:
				herolocation_Info[i] = new HeroLocationInfo(4, -1, 13, 2, 80, 10);
				break;
			case HEROTYPE.VioletWaiola:
				herolocation_Info[i] = new HeroLocationInfo(4, 7, 21, 1, 90, 8);
				break;
			case HEROTYPE.ZikmundTheVictorious:
				herolocation_Info[i] = new HeroLocationInfo(2, 5, 4, 3, 55, 60);
				break;
			case HEROTYPE.FafnirOfGreed:
				herolocation_Info[i] = new HeroLocationInfo(3, -1, 6, 2, 50, 25);
				break;
			case HEROTYPE.IcarusOfPeace:
				herolocation_Info[i] = new HeroLocationInfo(0, -1, 19, 5, 60, 85);
				break;
			case HEROTYPE.GalinaOfSerenity:
				herolocation_Info[i] = new HeroLocationInfo(0, 4, 21, 1, 75, 20);
				break;
			case HEROTYPE.PrincessValda:
				herolocation_Info[i] = new HeroLocationInfo(1, 5, 22, 3, 55, 30);
				break;
			case HEROTYPE.SharpArrowYaegar:
				herolocation_Info[i] = new HeroLocationInfo(4, -1, 14, 1, 85, 5);
				break;
			case HEROTYPE.KacperTreasureHunter:
				herolocation_Info[i] = new HeroLocationInfo(4, 7, 23, 2, 75, 10);
				break;
			case HEROTYPE.EgilOverlord:
				herolocation_Info[i] = new HeroLocationInfo(0, -1, 24, 3, 65, 60);
				break;
			case HEROTYPE.MaarkuGodOfWar:
				herolocation_Info[i] = new HeroLocationInfo(3, -1, 12, 1, 90, 5);
				break;
			case HEROTYPE.DivineProtectorAsmundr:
				herolocation_Info[i] = new HeroLocationInfo(5, -1, 22, 1, 80, 5);
				break;
			case HEROTYPE.HelmetHjalmar:
				herolocation_Info[i] = new HeroLocationInfo(3, 7, 15, 4, 55, 35);
				break;
			case HEROTYPE.BrunhildOfArmor:
				herolocation_Info[i] = new HeroLocationInfo(0, -1, 25, 3, 70, 25);
				break;
			case HEROTYPE.PiperKokopelli:
				herolocation_Info[i] = new HeroLocationInfo(2, -1, 10, 2, 70, 20);
				break;
			case HEROTYPE.EV_WestWindZephyrus:
				herolocation_Info[i] = new HeroLocationInfo(-1, -1, -1, -1, -1, -1);
				break;
			case HEROTYPE.EV_PrincessVolva:
				herolocation_Info[i] = new HeroLocationInfo(-1, -1, -1, -1, -1, -1);
				break;
			case HEROTYPE.ShakaMulu:
				herolocation_Info[i] = new HeroLocationInfo(3, -1, 1, 3, 60, 35);
				break;
			case HEROTYPE.Gacha_Hercules:
				herolocation_Info[i] = new HeroLocationInfo(-1, -1, -1, -1, -1, 5);
				break;
			case HEROTYPE.EV_Virgo:
				herolocation_Info[i] = new HeroLocationInfo(-1, -1, -1, -1, -1, -1);
				break;
			case HEROTYPE.HorusNebra:
				herolocation_Info[i] = new HeroLocationInfo(2, -1, 4, 1, 85, 5);
				break;
			case HEROTYPE.EV_HaconGrizzlebeard:
				herolocation_Info[i] = new HeroLocationInfo(-1, -1, -1, -1, -1, -1);
				break;
			case HEROTYPE.Mustachio:
				herolocation_Info[i] = new HeroLocationInfo(1, 4, 16, 4, 60, 45);
				break;
			case HEROTYPE.EV_SagittariusChiron:
				herolocation_Info[i] = new HeroLocationInfo(-1, -1, -1, -1, -1, -1);
				break;
			case HEROTYPE.EV_SurtrBringerOfRagnarok:
				herolocation_Info[i] = new HeroLocationInfo(-1, -1, -1, -1, -1, -1);
				break;
			case HEROTYPE.Gacha_JotunnFrostKnight:
				herolocation_Info[i] = new HeroLocationInfo(-1, -1, -1, -1, -1, 5);
				break;
			case HEROTYPE.HeydarTheLion:
				herolocation_Info[i] = new HeroLocationInfo(2, 5, 20, 3, 70, 35);
				break;
			case HEROTYPE.Gacha_BoreasNorthWind:
				herolocation_Info[i] = new HeroLocationInfo(-1, -1, -1, -1, -1, 5);
				break;
			case HEROTYPE.EV_ThemisLibra:
				herolocation_Info[i] = new HeroLocationInfo(-1, -1, -1, -1, -1, -1);
				break;
			case HEROTYPE.EV_Pisces:
				herolocation_Info[i] = new HeroLocationInfo(-1, -1, -1, -1, -1, -1);
				break;
			case HEROTYPE.EV_Scorpio:
				herolocation_Info[i] = new HeroLocationInfo(-1, -1, -1, -1, -1, -1);
				break;
			case HEROTYPE.EV_GeminiPollux:
				herolocation_Info[i] = new HeroLocationInfo(-1, -1, -1, -1, -1, -1);
				break;
			case HEROTYPE.EV_GeminiCastor:
				herolocation_Info[i] = new HeroLocationInfo(-1, -1, -1, -1, -1, -1);
				break;
			case HEROTYPE.EV_Aries:
				herolocation_Info[i] = new HeroLocationInfo(-1, -1, -1, -1, -1, -1);
				break;
			case HEROTYPE.EV_Taurus:
				herolocation_Info[i] = new HeroLocationInfo(-1, -1, -1, -1, -1, -1);
				break;
			case HEROTYPE.EV_Capricorn:
				herolocation_Info[i] = new HeroLocationInfo(-1, -1, -1, -1, -1, -1);
				break;
			case HEROTYPE.EV_Cancer:
				herolocation_Info[i] = new HeroLocationInfo(-1, -1, -1, -1, -1, -1);
				break;
			case HEROTYPE.EV_Aquarius:
				herolocation_Info[i] = new HeroLocationInfo(-1, -1, -1, -1, -1, -1);
				break;
			case HEROTYPE.EV_Medusa:
				herolocation_Info[i] = new HeroLocationInfo(-1, -1, -1, -1, -1, -1);
				break;
			case HEROTYPE.SpikeBallOlek:
				herolocation_Info[i] = new HeroLocationInfo(2, -1, 11, 3, 60, 60);
				break;
			case HEROTYPE.VanceOfTheMoors:
				herolocation_Info[i] = new HeroLocationInfo(2, -1, 23, 4, 50, 45);
				break;
			case HEROTYPE.BorghildThePoisoner:
				herolocation_Info[i] = new HeroLocationInfo(3, -1, 15, 2, 50, 35);
				break;
			case HEROTYPE.PR_DaveRodden:
				herolocation_Info[i] = new HeroLocationInfo(-1, -1, -1, -1, -1, -1);
				break;
			case HEROTYPE.PR_QueenThornbjorg:
				herolocation_Info[i] = new HeroLocationInfo(-1, -1, -1, -1, -1, -1);
				break;
			case HEROTYPE.PR_CurlyHornKari:
				herolocation_Info[i] = new HeroLocationInfo(-1, -1, -1, -1, -1, -1);
				break;
			case HEROTYPE.PR_Vermundr:
				herolocation_Info[i] = new HeroLocationInfo(-1, -1, -1, -1, -1, -1);
				break;
			case HEROTYPE.PR_SinfjotliWolfHide:
				herolocation_Info[i] = new HeroLocationInfo(-1, -1, -1, -1, -1, -1);
				break;
			case HEROTYPE.PR_HakiSeaKing:
				herolocation_Info[i] = new HeroLocationInfo(-1, -1, -1, -1, -1, -1);
				break;
			case HEROTYPE.PR_HagbardSeaKing:
				herolocation_Info[i] = new HeroLocationInfo(-1, -1, -1, -1, -1, -1);
				break;
			case HEROTYPE.PR_HalfdanRagnarsson:
				herolocation_Info[i] = new HeroLocationInfo(-1, -1, -1, -1, -1, -1);
				break;
			case HEROTYPE.BlacksmithRegin:
				herolocation_Info[i] = new HeroLocationInfo(5, -1, 21, 3, 60, 10);
				break;
			case HEROTYPE.ShieldMaidenLagertha:
				herolocation_Info[i] = new HeroLocationInfo(1, -1, 13, 3, 60, 30);
				break;
			case HEROTYPE.PR_BerserkirHaraldr:
				herolocation_Info[i] = new HeroLocationInfo(-1, -1, -1, -1, -1, -1);
				break;
			case HEROTYPE.PR_AlfhildrLightElf:
				herolocation_Info[i] = new HeroLocationInfo(-1, -1, -1, -1, -1, -1);
				break;
			case HEROTYPE.EV_SantosClaws:
				herolocation_Info[i] = new HeroLocationInfo(-1, -1, -1, -1, -1, -1);
				break;
			case HEROTYPE.PR_FasTheDruid:
				herolocation_Info[i] = new HeroLocationInfo(-1, -1, -1, -1, -1, -1);
				break;
			case HEROTYPE.PR_ErikTheRed:
				herolocation_Info[i] = new HeroLocationInfo(-1, -1, -1, -1, -1, -1);
				break;
			case HEROTYPE.PR_Eddie:
				herolocation_Info[i] = new HeroLocationInfo(-1, -1, -1, -1, -1, -1);
				break;
			case HEROTYPE.PR_VidarFighterInWoods:
				herolocation_Info[i] = new HeroLocationInfo(-1, -1, -1, -1, -1, -1);
				break;
			case HEROTYPE.PR_FlygjurGuardianSpirit:
				herolocation_Info[i] = new HeroLocationInfo(-1, -1, -1, -1, -1, -1);
				break;
			case HEROTYPE.PR_KingVikarr:
				herolocation_Info[i] = new HeroLocationInfo(-1, -1, -1, -1, -1, -1);
				break;
			case HEROTYPE.PR_JotunStarkadder:
				herolocation_Info[i] = new HeroLocationInfo(-1, -1, -1, -1, -1, -1);
				break;
			case HEROTYPE.EV_SongTheCultivar:
				herolocation_Info[i] = new HeroLocationInfo(-1, -1, -1, -1, -1, -1);
				break;
			case HEROTYPE.EV_PoyMalusDomestica:
				herolocation_Info[i] = new HeroLocationInfo(-1, -1, -1, -1, -1, -1);
				break;
			case HEROTYPE.EV_SiebjornWulfmangler:
				herolocation_Info[i] = new HeroLocationInfo(-1, -1, -1, -1, -1, -1);
				break;
			case HEROTYPE.PR_Kelso:
				herolocation_Info[i] = new HeroLocationInfo(-1, -1, -1, -1, -1, -1);
				break;
			case HEROTYPE.PR_CharlesBarkley:
				herolocation_Info[i] = new HeroLocationInfo(-1, -1, -1, -1, -1, -1);
				break;
			case HEROTYPE.PR_Lemon:
				herolocation_Info[i] = new HeroLocationInfo(-1, -1, -1, -1, -1, -1);
				break;
			case HEROTYPE.EV_Coco:
				herolocation_Info[i] = new HeroLocationInfo(-1, -1, -1, -1, -1, -1);
				break;
			case HEROTYPE.PR_Klo:
				herolocation_Info[i] = new HeroLocationInfo(-1, -1, -1, -1, -1, -1);
				break;
			case HEROTYPE.PR_Heimdallr:
				herolocation_Info[i] = new HeroLocationInfo(-1, -1, -1, -1, -1, -1);
				break;
			case HEROTYPE.PR_Skaukatts:
				herolocation_Info[i] = new HeroLocationInfo(-1, -1, -1, -1, -1, -1);
				break;
			case HEROTYPE.EV_ChickenLicken:
				herolocation_Info[i] = new HeroLocationInfo(-1, -1, -1, -1, -1, -1);
				break;
			case HEROTYPE.EV_DogHero:
				herolocation_Info[i] = new HeroLocationInfo(-1, -1, -1, -1, -1, -1);
				break;
			}
		}
	}

	public List<HEROTYPE> getallheroesForThisTown(TownName townname, int Wave)
	{
		List<HEROTYPE> list = new List<HEROTYPE>();
		if (HeroesByTown == null)
		{
			GetHerosForGacha(townname, Wave);
		}
		for (int i = 0; i < HeroesByTown[(int)townname].HerosInThisTown.Count; i++)
		{
			if (Wave >= HeroesByTown[(int)townname].HerosInThisTown[i].StartingWave && (Wave < HeroesByTown[(int)townname].HerosInThisTown[i].EndingWave || HeroesByTown[(int)townname].HerosInThisTown[i].EndingWave == -1))
			{
				list.Add((HEROTYPE)HeroesByTown[(int)townname].HerosInThisTown[i].HeroIndexeFoundInThisTown);
			}
		}
		return list;
	}

	public int GetHerosForGacha(TownName townname, int Wave)
	{
		int num = -1;
		if (HeroesByTown == null)
		{
			if (herolocation_Info == null)
			{
				SetUpHeroLocations();
			}
			HeroesByTown = new HeroesPerTown[25];
			for (int i = 0; i < HeroesByTown.Length; i++)
			{
				HeroesByTown[i] = new HeroesPerTown();
			}
			for (int j = 0; j < herolocation_Info.Length; j++)
			{
				if (herolocation_Info[j].MainTownIndex == -1)
				{
					continue;
				}
				for (int k = herolocation_Info[j].MainTownIndex - herolocation_Info[j].TownRange; k < herolocation_Info[j].MainTownIndex + herolocation_Info[j].TownRange + 1; k++)
				{
					if (k > -1 && k < HeroesByTown.Length)
					{
						HeroesByTown[k].HerosInThisTown.Add(new HeroInfoForThisEntry(j, herolocation_Info[j].RartyWeight, herolocation_Info[j].Rarity, herolocation_Info[j].StartingWave, herolocation_Info[j].EndingWave));
					}
				}
			}
		}
		return (int)HeroesByTown[(int)townname].GetHero(Wave);
	}
}
