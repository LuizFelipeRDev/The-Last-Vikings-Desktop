using System.Collections.Generic;
using TinyNiceVikings.Gashapon.BlackHandGachaGenerator;

namespace TinyNiceVikings.HeroInfo;

internal class HeroGachaList
{
	internal static List<HEROTYPE> UltraRareheroesThatCanBeFoundInTheBlackHandGacha;

	internal static List<HEROTYPE> VeryRareheroesThatCanBeFoundInTheBlackHandGacha;

	internal static List<HEROTYPE> RareheroesThatCanBeFoundInTheBlackHandGacha;

	internal static List<HEROTYPE> NormalheroesThatCanBeFoundInTheBlackHandGacha;

	internal static int Normal = 100;

	internal static int Rare = 50;

	internal static int VeryRare = 30;

	internal static int UltraRare = 10;

	internal static void CreateHeros()
	{
		if (UltraRareheroesThatCanBeFoundInTheBlackHandGacha == null)
		{
			if (HeroLocations.herolocation_Info == null)
			{
				HeroLocations.SetUpHeroLocations();
			}
			UltraRareheroesThatCanBeFoundInTheBlackHandGacha = new List<HEROTYPE>();
			UltraRareheroesThatCanBeFoundInTheBlackHandGacha.Add(HEROTYPE.TheodorTheFriendly);
			UltraRareheroesThatCanBeFoundInTheBlackHandGacha.Add(HEROTYPE.VioletWaiola);
			UltraRareheroesThatCanBeFoundInTheBlackHandGacha.Add(HEROTYPE.Gacha_Hercules);
			UltraRareheroesThatCanBeFoundInTheBlackHandGacha.Add(HEROTYPE.Gacha_JotunnFrostKnight);
			UltraRareheroesThatCanBeFoundInTheBlackHandGacha.Add(HEROTYPE.Gacha_BoreasNorthWind);
			UltraRareheroesThatCanBeFoundInTheBlackHandGacha.Add(HEROTYPE.SharpArrowYaegar);
			UltraRareheroesThatCanBeFoundInTheBlackHandGacha.Add(HEROTYPE.MaarkuGodOfWar);
			UltraRareheroesThatCanBeFoundInTheBlackHandGacha.Add(HEROTYPE.EV_SongTheCultivar);
			UltraRareheroesThatCanBeFoundInTheBlackHandGacha.Add(HEROTYPE.EV_PoyMalusDomestica);
			VeryRareheroesThatCanBeFoundInTheBlackHandGacha = new List<HEROTYPE>();
			VeryRareheroesThatCanBeFoundInTheBlackHandGacha.Add(HEROTYPE.FafnirOfGreed);
			VeryRareheroesThatCanBeFoundInTheBlackHandGacha.Add(HEROTYPE.GalinaOfSerenity);
			VeryRareheroesThatCanBeFoundInTheBlackHandGacha.Add(HEROTYPE.PrincessValda);
			VeryRareheroesThatCanBeFoundInTheBlackHandGacha.Add(HEROTYPE.BrunhildOfArmor);
			VeryRareheroesThatCanBeFoundInTheBlackHandGacha.Add(HEROTYPE.PiperKokopelli);
			VeryRareheroesThatCanBeFoundInTheBlackHandGacha.Add(HEROTYPE.BorghildThePoisoner);
			VeryRareheroesThatCanBeFoundInTheBlackHandGacha.Add(HEROTYPE.ShieldMaidenLagertha);
			RareheroesThatCanBeFoundInTheBlackHandGacha = new List<HEROTYPE>();
			RareheroesThatCanBeFoundInTheBlackHandGacha.Add(HEROTYPE.Mustachio);
			RareheroesThatCanBeFoundInTheBlackHandGacha.Add(HEROTYPE.LaelTheMighty);
			RareheroesThatCanBeFoundInTheBlackHandGacha.Add(HEROTYPE.HeydarTheLion);
			NormalheroesThatCanBeFoundInTheBlackHandGacha = new List<HEROTYPE>();
			NormalheroesThatCanBeFoundInTheBlackHandGacha.Add(HEROTYPE.RagnarTheVulgar);
		}
	}

	internal static HEROTYPE getHeroFromRareGachaList(RarityDropType ForceThisRarityDropTypeOrBetter, ref RarityDropType raritytype)
	{
		CreateHeros();
		HEROTYPE result = HEROTYPE.None;
		switch (ForceThisRarityDropTypeOrBetter)
		{
		case RarityDropType.Normal:
		{
			int num3 = Game1.Rnd.Next(0, 100);
			if (num3 <= UltraRare)
			{
				result = GetUltraRareHero();
				raritytype = RarityDropType.UltraRare;
			}
			else if (num3 <= VeryRare)
			{
				result = getVeryRareHero();
				raritytype = RarityDropType.VeryRare;
			}
			else if (num3 <= Rare)
			{
				result = getrareHero();
				raritytype = RarityDropType.Rare;
			}
			else
			{
				result = getNormalHero();
				raritytype = RarityDropType.Normal;
			}
			break;
		}
		case RarityDropType.Rare:
		{
			int num2 = Game1.Rnd.Next(0, Rare);
			if (num2 <= UltraRare)
			{
				result = GetUltraRareHero();
				raritytype = RarityDropType.UltraRare;
			}
			else if (num2 <= VeryRare)
			{
				result = getVeryRareHero();
				raritytype = RarityDropType.VeryRare;
			}
			else
			{
				result = getrareHero();
				raritytype = RarityDropType.Rare;
			}
			break;
		}
		case RarityDropType.VeryRare:
		{
			int num = Game1.Rnd.Next(0, VeryRare);
			if (num <= UltraRare)
			{
				result = GetUltraRareHero();
				raritytype = RarityDropType.UltraRare;
			}
			else
			{
				result = getVeryRareHero();
				raritytype = RarityDropType.VeryRare;
			}
			break;
		}
		case RarityDropType.UltraRare:
			result = GetUltraRareHero();
			raritytype = RarityDropType.UltraRare;
			break;
		}
		return result;
	}

	internal static HEROTYPE getNormalHero()
	{
		int index = Game1.Rnd.Next(0, NormalheroesThatCanBeFoundInTheBlackHandGacha.Count);
		return NormalheroesThatCanBeFoundInTheBlackHandGacha[index];
	}

	internal static HEROTYPE getrareHero()
	{
		int index = Game1.Rnd.Next(0, RareheroesThatCanBeFoundInTheBlackHandGacha.Count);
		return RareheroesThatCanBeFoundInTheBlackHandGacha[index];
	}

	internal static HEROTYPE getVeryRareHero()
	{
		int index = Game1.Rnd.Next(0, VeryRareheroesThatCanBeFoundInTheBlackHandGacha.Count);
		return VeryRareheroesThatCanBeFoundInTheBlackHandGacha[index];
	}

	internal static HEROTYPE GetUltraRareHero()
	{
		int index = Game1.Rnd.Next(0, UltraRareheroesThatCanBeFoundInTheBlackHandGacha.Count);
		return UltraRareheroesThatCanBeFoundInTheBlackHandGacha[index];
	}
}
