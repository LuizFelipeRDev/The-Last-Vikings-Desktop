using TinyNiceVikings.Gashapon.BlackHandGachaGenerator;

namespace TinyNiceVikings.HeroInfo;

internal class HSData
{
	public int GetHSDropforHero(HEROTYPE herotoconvert, int LevelOfThatHero, int EvolutionLevelOfThatHero, DropLocation droploc)
	{
		int result = 10;
		RarityDropType heroRarity = GetHeroRarity(herotoconvert);
		switch (heroRarity)
		{
		case RarityDropType.Normal:
			result = 25;
			break;
		case RarityDropType.Rare:
			result = 50;
			break;
		case RarityDropType.VeryRare:
			result = 75;
			break;
		case RarityDropType.UltraRare:
			result = 150;
			break;
		}
		if (droploc == DropLocation.HyperPremium)
		{
			result = 900;
			switch (heroRarity)
			{
			case RarityDropType.VeryRare:
				result = 1100;
				break;
			case RarityDropType.UltraRare:
				result = 1400;
				break;
			}
		}
		if (droploc == DropLocation.Barry)
		{
			result = 300;
			if (heroRarity == RarityDropType.UltraRare)
			{
				result = 600;
			}
		}
		return result;
	}

	public RarityDropType GetHeroRarity(HEROTYPE herotype)
	{
		RarityDropType result = RarityDropType.Normal;
		switch (herotype)
		{
		case HEROTYPE.EricBloodaxe:
			result = RarityDropType.Normal;
			break;
		case HEROTYPE.SweynForkbeard:
			result = RarityDropType.Normal;
			break;
		case HEROTYPE.TrogdoorTheBold:
			result = RarityDropType.Rare;
			break;
		case HEROTYPE.RagnarTheVulgar:
			result = RarityDropType.Normal;
			break;
		case HEROTYPE.BorisOfBeard:
			result = RarityDropType.Rare;
			break;
		case HEROTYPE.ThorOfLightning:
			result = RarityDropType.UltraRare;
			break;
		case HEROTYPE.Poseidon:
			result = RarityDropType.UltraRare;
			break;
		case HEROTYPE.CharlotteBraids:
			result = RarityDropType.Normal;
			break;
		case HEROTYPE.OldorTwinSwords:
			result = RarityDropType.Rare;
			break;
		case HEROTYPE.ColinTheAcurate:
			result = RarityDropType.Rare;
			break;
		case HEROTYPE.BjornIronside:
			result = RarityDropType.VeryRare;
			break;
		case HEROTYPE.BobelixTheLarge:
			result = RarityDropType.Rare;
			break;
		case HEROTYPE.TheodorTheFriendly:
			result = RarityDropType.UltraRare;
			break;
		case HEROTYPE.LaelTheMighty:
			result = RarityDropType.Rare;
			break;
		case HEROTYPE.HackettTheUgly:
			result = RarityDropType.Normal;
			break;
		case HEROTYPE.EdgarLongSpear:
			result = RarityDropType.Normal;
			break;
		case HEROTYPE.UkritTheSupreme:
			result = RarityDropType.UltraRare;
			break;
		case HEROTYPE.VioletWaiola:
			result = RarityDropType.UltraRare;
			break;
		case HEROTYPE.ZikmundTheVictorious:
			result = RarityDropType.Rare;
			break;
		case HEROTYPE.FafnirOfGreed:
			result = RarityDropType.VeryRare;
			break;
		case HEROTYPE.IcarusOfPeace:
			result = RarityDropType.Normal;
			break;
		case HEROTYPE.GalinaOfSerenity:
			result = RarityDropType.VeryRare;
			break;
		case HEROTYPE.PrincessValda:
			result = RarityDropType.VeryRare;
			break;
		case HEROTYPE.SharpArrowYaegar:
			result = RarityDropType.UltraRare;
			break;
		case HEROTYPE.KacperTreasureHunter:
			result = RarityDropType.UltraRare;
			break;
		case HEROTYPE.EgilOverlord:
			result = RarityDropType.Rare;
			break;
		case HEROTYPE.MaarkuGodOfWar:
			result = RarityDropType.UltraRare;
			break;
		case HEROTYPE.DivineProtectorAsmundr:
			result = RarityDropType.UltraRare;
			break;
		case HEROTYPE.HelmetHjalmar:
			result = RarityDropType.VeryRare;
			break;
		case HEROTYPE.BrunhildOfArmor:
			result = RarityDropType.VeryRare;
			break;
		case HEROTYPE.PiperKokopelli:
			result = RarityDropType.VeryRare;
			break;
		case HEROTYPE.EV_WestWindZephyrus:
			result = RarityDropType.UltraRare;
			break;
		case HEROTYPE.EV_PrincessVolva:
			result = RarityDropType.UltraRare;
			break;
		case HEROTYPE.ShakaMulu:
			result = RarityDropType.VeryRare;
			break;
		case HEROTYPE.Gacha_Hercules:
			result = RarityDropType.VeryRare;
			break;
		case HEROTYPE.EV_Virgo:
			result = RarityDropType.UltraRare;
			break;
		case HEROTYPE.HorusNebra:
			result = RarityDropType.VeryRare;
			break;
		case HEROTYPE.EV_HaconGrizzlebeard:
			result = RarityDropType.UltraRare;
			break;
		case HEROTYPE.Mustachio:
			result = RarityDropType.Rare;
			break;
		case HEROTYPE.EV_SagittariusChiron:
			result = RarityDropType.UltraRare;
			break;
		case HEROTYPE.EV_SurtrBringerOfRagnarok:
			result = RarityDropType.UltraRare;
			break;
		case HEROTYPE.Gacha_JotunnFrostKnight:
			result = RarityDropType.Rare;
			break;
		case HEROTYPE.HeydarTheLion:
			result = RarityDropType.VeryRare;
			break;
		case HEROTYPE.Gacha_BoreasNorthWind:
			result = RarityDropType.Rare;
			break;
		case HEROTYPE.EV_ThemisLibra:
			result = RarityDropType.UltraRare;
			break;
		case HEROTYPE.EV_Pisces:
			result = RarityDropType.UltraRare;
			break;
		case HEROTYPE.EV_Scorpio:
			result = RarityDropType.UltraRare;
			break;
		case HEROTYPE.EV_GeminiPollux:
			result = RarityDropType.UltraRare;
			break;
		case HEROTYPE.EV_GeminiCastor:
			result = RarityDropType.UltraRare;
			break;
		case HEROTYPE.EV_Aries:
			result = RarityDropType.UltraRare;
			break;
		case HEROTYPE.EV_Taurus:
			result = RarityDropType.UltraRare;
			break;
		case HEROTYPE.EV_Capricorn:
			result = RarityDropType.UltraRare;
			break;
		case HEROTYPE.EV_Cancer:
			result = RarityDropType.UltraRare;
			break;
		case HEROTYPE.EV_Aquarius:
			result = RarityDropType.UltraRare;
			break;
		case HEROTYPE.EV_Medusa:
			result = RarityDropType.UltraRare;
			break;
		case HEROTYPE.SpikeBallOlek:
			result = RarityDropType.Rare;
			break;
		case HEROTYPE.VanceOfTheMoors:
			result = RarityDropType.Rare;
			break;
		case HEROTYPE.BorghildThePoisoner:
			result = RarityDropType.VeryRare;
			break;
		case HEROTYPE.BlacksmithRegin:
			result = RarityDropType.UltraRare;
			break;
		case HEROTYPE.ShieldMaidenLagertha:
			result = RarityDropType.VeryRare;
			break;
		case HEROTYPE.PR_DaveRodden:
			result = RarityDropType.UltraRare;
			break;
		case HEROTYPE.PR_QueenThornbjorg:
			result = RarityDropType.UltraRare;
			break;
		case HEROTYPE.PR_CurlyHornKari:
			result = RarityDropType.UltraRare;
			break;
		case HEROTYPE.PR_Vermundr:
			result = RarityDropType.UltraRare;
			break;
		case HEROTYPE.PR_SinfjotliWolfHide:
			result = RarityDropType.UltraRare;
			break;
		case HEROTYPE.PR_HakiSeaKing:
			result = RarityDropType.UltraRare;
			break;
		case HEROTYPE.PR_HagbardSeaKing:
			result = RarityDropType.UltraRare;
			break;
		case HEROTYPE.PR_HalfdanRagnarsson:
			result = RarityDropType.UltraRare;
			break;
		case HEROTYPE.PR_BerserkirHaraldr:
			result = RarityDropType.UltraRare;
			break;
		case HEROTYPE.PR_AlfhildrLightElf:
			result = RarityDropType.UltraRare;
			break;
		case HEROTYPE.EV_SantosClaws:
			result = RarityDropType.VeryRare;
			break;
		case HEROTYPE.PR_FasTheDruid:
			result = RarityDropType.UltraRare;
			break;
		case HEROTYPE.PR_ErikTheRed:
			result = RarityDropType.UltraRare;
			break;
		case HEROTYPE.PR_Eddie:
			result = RarityDropType.UltraRare;
			break;
		case HEROTYPE.PR_VidarFighterInWoods:
			result = RarityDropType.UltraRare;
			break;
		case HEROTYPE.PR_FlygjurGuardianSpirit:
			result = RarityDropType.UltraRare;
			break;
		case HEROTYPE.PR_KingVikarr:
			result = RarityDropType.UltraRare;
			break;
		case HEROTYPE.PR_JotunStarkadder:
			result = RarityDropType.UltraRare;
			break;
		case HEROTYPE.EV_SongTheCultivar:
			result = RarityDropType.UltraRare;
			break;
		case HEROTYPE.EV_PoyMalusDomestica:
			result = RarityDropType.UltraRare;
			break;
		case HEROTYPE.EV_SiebjornWulfmangler:
			result = RarityDropType.UltraRare;
			break;
		case HEROTYPE.PR_Kelso:
			result = RarityDropType.UltraRare;
			break;
		case HEROTYPE.PR_CharlesBarkley:
			result = RarityDropType.UltraRare;
			break;
		case HEROTYPE.PR_Lemon:
			result = RarityDropType.UltraRare;
			break;
		case HEROTYPE.EV_Coco:
			result = RarityDropType.UltraRare;
			break;
		case HEROTYPE.PR_Klo:
			result = RarityDropType.UltraRare;
			break;
		case HEROTYPE.PR_Heimdallr:
			result = RarityDropType.UltraRare;
			break;
		case HEROTYPE.PR_Skaukatts:
			result = RarityDropType.UltraRare;
			break;
		case HEROTYPE.EV_ChickenLicken:
			result = RarityDropType.VeryRare;
			break;
		case HEROTYPE.EV_DogHero:
			result = RarityDropType.VeryRare;
			break;
		}
		return result;
	}

	public int GetSSForEvolution(HEROTYPE herotype)
	{
		int result = 1000000;
		switch (GetHeroRarity(herotype))
		{
		case RarityDropType.Normal:
			result = 500;
			break;
		case RarityDropType.Rare:
			result = 1000;
			break;
		case RarityDropType.VeryRare:
			result = 1500;
			break;
		case RarityDropType.UltraRare:
			result = 2000;
			break;
		}
		switch (herotype)
		{
		case HEROTYPE.EricBloodaxe:
			result = 500;
			break;
		case HEROTYPE.SweynForkbeard:
			result = 1045;
			break;
		case HEROTYPE.TrogdoorTheBold:
			result = 1130;
			break;
		case HEROTYPE.RagnarTheVulgar:
			result = 1415;
			break;
		case HEROTYPE.BorisOfBeard:
			result = 2050;
			break;
		case HEROTYPE.ThorOfLightning:
			result = 2200;
			break;
		case HEROTYPE.Poseidon:
			result = 2200;
			break;
		case HEROTYPE.CharlotteBraids:
			result = 825;
			break;
		case HEROTYPE.OldorTwinSwords:
			result = 1210;
			break;
		case HEROTYPE.ColinTheAcurate:
			result = 1155;
			break;
		case HEROTYPE.BjornIronside:
			result = 990;
			break;
		case HEROTYPE.BobelixTheLarge:
			result = 1540;
			break;
		case HEROTYPE.TheodorTheFriendly:
			result = 2365;
			break;
		case HEROTYPE.LaelTheMighty:
			result = 825;
			break;
		case HEROTYPE.HackettTheUgly:
			result = 770;
			break;
		case HEROTYPE.EdgarLongSpear:
			result = 1385;
			break;
		case HEROTYPE.UkritTheSupreme:
			result = 3055;
			break;
		case HEROTYPE.VioletWaiola:
			result = 2530;
			break;
		case HEROTYPE.ZikmundTheVictorious:
			result = 1155;
			break;
		case HEROTYPE.FafnirOfGreed:
			result = 1540;
			break;
		case HEROTYPE.IcarusOfPeace:
			result = 715;
			break;
		case HEROTYPE.GalinaOfSerenity:
			result = 2750;
			break;
		case HEROTYPE.PrincessValda:
			result = 1760;
			break;
		case HEROTYPE.SharpArrowYaegar:
			result = 5060;
			break;
		case HEROTYPE.KacperTreasureHunter:
			result = 2695;
			break;
		case HEROTYPE.EgilOverlord:
			result = 815;
			break;
		case HEROTYPE.MaarkuGodOfWar:
			result = 3080;
			break;
		case HEROTYPE.DivineProtectorAsmundr:
			result = 2750;
			break;
		case HEROTYPE.HelmetHjalmar:
			result = 880;
			break;
		case HEROTYPE.BrunhildOfArmor:
			result = 1600;
			break;
		case HEROTYPE.PiperKokopelli:
			result = 2180;
			break;
		case HEROTYPE.EV_WestWindZephyrus:
			result = 2380;
			break;
		case HEROTYPE.EV_PrincessVolva:
			result = 2300;
			break;
		case HEROTYPE.ShakaMulu:
			result = 1700;
			break;
		case HEROTYPE.Gacha_Hercules:
			result = 2750;
			break;
		case HEROTYPE.EV_Virgo:
			result = 3025;
			break;
		case HEROTYPE.HorusNebra:
			result = 4015;
			break;
		case HEROTYPE.EV_HaconGrizzlebeard:
			result = 2695;
			break;
		case HEROTYPE.Mustachio:
			result = 1925;
			break;
		case HEROTYPE.EV_SagittariusChiron:
			result = 2950;
			break;
		case HEROTYPE.EV_SurtrBringerOfRagnarok:
			result = 4400;
			break;
		case HEROTYPE.Gacha_JotunnFrostKnight:
			result = 2200;
			break;
		case HEROTYPE.HeydarTheLion:
			result = 2070;
			break;
		case HEROTYPE.Gacha_BoreasNorthWind:
			result = 2280;
			break;
		case HEROTYPE.EV_ThemisLibra:
			result = 4400;
			break;
		case HEROTYPE.EV_Pisces:
			result = 4400;
			break;
		case HEROTYPE.EV_Scorpio:
			result = 4400;
			break;
		case HEROTYPE.EV_GeminiPollux:
			result = 4400;
			break;
		case HEROTYPE.EV_GeminiCastor:
			result = 4400;
			break;
		case HEROTYPE.EV_Aries:
			result = 4400;
			break;
		case HEROTYPE.EV_Taurus:
			result = 4400;
			break;
		case HEROTYPE.EV_Capricorn:
			result = 4400;
			break;
		case HEROTYPE.EV_Cancer:
			result = 4400;
			break;
		case HEROTYPE.EV_Aquarius:
			result = 4400;
			break;
		case HEROTYPE.EV_Medusa:
			result = 4500;
			break;
		case HEROTYPE.SpikeBallOlek:
			result = 1210;
			break;
		case HEROTYPE.VanceOfTheMoors:
			result = 1870;
			break;
		case HEROTYPE.BorghildThePoisoner:
			result = 2035;
			break;
		case HEROTYPE.BlacksmithRegin:
			result = 2300;
			break;
		case HEROTYPE.ShieldMaidenLagertha:
			result = 1375;
			break;
		case HEROTYPE.PR_DaveRodden:
			result = 2800;
			break;
		case HEROTYPE.PR_QueenThornbjorg:
			result = 3575;
			break;
		case HEROTYPE.PR_CurlyHornKari:
			result = 3300;
			break;
		case HEROTYPE.PR_Vermundr:
			result = 2915;
			break;
		case HEROTYPE.PR_SinfjotliWolfHide:
			result = 2915;
			break;
		case HEROTYPE.PR_HakiSeaKing:
			result = 3200;
			break;
		case HEROTYPE.PR_HagbardSeaKing:
			result = 3280;
			break;
		case HEROTYPE.PR_HalfdanRagnarsson:
			result = 2915;
			break;
		case HEROTYPE.PR_BerserkirHaraldr:
			result = 1815;
			break;
		case HEROTYPE.PR_AlfhildrLightElf:
			result = 2915;
			break;
		case HEROTYPE.EV_SantosClaws:
			result = 1500;
			break;
		case HEROTYPE.PR_FasTheDruid:
			result = 3250;
			break;
		case HEROTYPE.PR_ErikTheRed:
			result = 3000;
			break;
		case HEROTYPE.PR_Eddie:
			result = 3000;
			break;
		case HEROTYPE.PR_VidarFighterInWoods:
			result = 2800;
			break;
		case HEROTYPE.PR_FlygjurGuardianSpirit:
			result = 3800;
			break;
		case HEROTYPE.PR_KingVikarr:
			result = 3800;
			break;
		case HEROTYPE.PR_JotunStarkadder:
			result = 2650;
			break;
		case HEROTYPE.EV_SongTheCultivar:
			result = 2700;
			break;
		case HEROTYPE.EV_PoyMalusDomestica:
			result = 2700;
			break;
		case HEROTYPE.EV_SiebjornWulfmangler:
			result = 2700;
			break;
		case HEROTYPE.PR_Kelso:
			result = 2800;
			break;
		case HEROTYPE.PR_CharlesBarkley:
			result = 2800;
			break;
		case HEROTYPE.PR_Lemon:
			result = 2800;
			break;
		case HEROTYPE.EV_Coco:
			result = 2800;
			break;
		case HEROTYPE.PR_Klo:
			result = 2800;
			break;
		case HEROTYPE.PR_Heimdallr:
			result = 2800;
			break;
		case HEROTYPE.PR_Skaukatts:
			result = 2800;
			break;
		case HEROTYPE.EV_ChickenLicken:
			result = 1500;
			break;
		case HEROTYPE.EV_DogHero:
			result = 1500;
			break;
		}
		return result;
	}
}
