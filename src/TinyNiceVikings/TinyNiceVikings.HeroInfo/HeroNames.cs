using SEngine.Localization;

namespace TinyNiceVikings.HeroInfo;

internal class HeroNames
{
	internal static string GetHeroTypeToString(HEROTYPE herotype)
	{
		string text = "Beowulf";
		switch (herotype)
		{
		case HEROTYPE.EricBloodaxe:
			text = Localization.GetText(543);
			break;
		case HEROTYPE.SweynForkbeard:
			text = Localization.GetText(544);
			break;
		case HEROTYPE.TrogdoorTheBold:
			text = Localization.GetText(545);
			break;
		case HEROTYPE.RagnarTheVulgar:
			text = Localization.GetText(546);
			break;
		case HEROTYPE.BorisOfBeard:
			text = Localization.GetText(547);
			break;
		case HEROTYPE.ThorOfLightning:
			text = Localization.GetText(548);
			break;
		case HEROTYPE.Poseidon:
			text = Localization.GetText(549);
			break;
		case HEROTYPE.CharlotteBraids:
			text = Localization.GetText(550);
			break;
		case HEROTYPE.OldorTwinSwords:
			text = Localization.GetText(551);
			break;
		case HEROTYPE.ColinTheAcurate:
			text = Localization.GetText(552);
			break;
		case HEROTYPE.BjornIronside:
			text = Localization.GetText(553);
			break;
		case HEROTYPE.BobelixTheLarge:
			text = Localization.GetText(554);
			break;
		case HEROTYPE.TheodorTheFriendly:
			text = Localization.GetText(555);
			break;
		case HEROTYPE.LaelTheMighty:
			text = Localization.GetText(556);
			break;
		case HEROTYPE.HackettTheUgly:
			text = Localization.GetText(557);
			break;
		case HEROTYPE.EdgarLongSpear:
			text = Localization.GetText(558);
			break;
		case HEROTYPE.UkritTheSupreme:
			text = Localization.GetText(559);
			break;
		case HEROTYPE.VioletWaiola:
			text = Localization.GetText(560);
			break;
		case HEROTYPE.ZikmundTheVictorious:
			text = Localization.GetText(561);
			break;
		case HEROTYPE.FafnirOfGreed:
			text = Localization.GetText(562);
			break;
		case HEROTYPE.IcarusOfPeace:
			text = Localization.GetText(563);
			break;
		case HEROTYPE.GalinaOfSerenity:
			text = Localization.GetText(564);
			break;
		case HEROTYPE.PrincessValda:
			text = Localization.GetText(565);
			break;
		case HEROTYPE.SharpArrowYaegar:
			text = Localization.GetText(566);
			break;
		case HEROTYPE.KacperTreasureHunter:
			text = Localization.GetText(567);
			break;
		case HEROTYPE.EgilOverlord:
			text = Localization.GetText(568);
			break;
		case HEROTYPE.MaarkuGodOfWar:
			text = Localization.GetText(569);
			break;
		case HEROTYPE.DivineProtectorAsmundr:
			text = Localization.GetText(570);
			break;
		case HEROTYPE.HelmetHjalmar:
			text = Localization.GetText(571);
			break;
		case HEROTYPE.BrunhildOfArmor:
			text = Localization.GetText(572);
			break;
		case HEROTYPE.PiperKokopelli:
			text = Localization.GetText(573);
			break;
		case HEROTYPE.EV_WestWindZephyrus:
			text = Localization.GetText(574);
			break;
		case HEROTYPE.EV_PrincessVolva:
			text = Localization.GetText(575);
			break;
		case HEROTYPE.ShakaMulu:
			text = Localization.GetText(576);
			break;
		case HEROTYPE.Gacha_Hercules:
			text = Localization.GetText(577);
			break;
		case HEROTYPE.EV_Virgo:
			text = Localization.GetText(578);
			break;
		case HEROTYPE.HorusNebra:
			text = Localization.GetText(579);
			break;
		case HEROTYPE.EV_HaconGrizzlebeard:
			text = Localization.GetText(580);
			break;
		case HEROTYPE.Mustachio:
			text = Localization.GetText(581);
			break;
		case HEROTYPE.EV_SagittariusChiron:
			text = Localization.GetText(582);
			break;
		case HEROTYPE.EV_SurtrBringerOfRagnarok:
			text = Localization.GetText(583);
			break;
		case HEROTYPE.Gacha_JotunnFrostKnight:
			text = Localization.GetText(584);
			break;
		case HEROTYPE.HeydarTheLion:
			text = Localization.GetText(585);
			break;
		case HEROTYPE.Gacha_BoreasNorthWind:
			text = Localization.GetText(586);
			break;
		case HEROTYPE.EV_ThemisLibra:
			text = Localization.GetText(587);
			break;
		case HEROTYPE.EV_Pisces:
			text = Localization.GetText(588);
			break;
		case HEROTYPE.EV_Scorpio:
			text = Localization.GetText(589);
			break;
		case HEROTYPE.EV_GeminiPollux:
			text = Localization.GetText(590);
			break;
		case HEROTYPE.EV_GeminiCastor:
			text = Localization.GetText(591);
			break;
		case HEROTYPE.EV_Aries:
			text = Localization.GetText(592);
			break;
		case HEROTYPE.EV_Taurus:
			text = Localization.GetText(593);
			break;
		case HEROTYPE.EV_Capricorn:
			text = Localization.GetText(594);
			break;
		case HEROTYPE.EV_Cancer:
			text = Localization.GetText(595);
			break;
		case HEROTYPE.EV_Aquarius:
			text = Localization.GetText(596);
			break;
		case HEROTYPE.EV_Medusa:
			text = Localization.GetText(597);
			break;
		case HEROTYPE.SpikeBallOlek:
			text = Localization.GetText(598);
			break;
		case HEROTYPE.VanceOfTheMoors:
			text = Localization.GetText(599);
			break;
		case HEROTYPE.BorghildThePoisoner:
			text = Localization.GetText(600);
			break;
		case HEROTYPE.PR_DaveRodden:
			text = Localization.GetText(601);
			break;
		case HEROTYPE.PR_QueenThornbjorg:
			text = Localization.GetText(602);
			break;
		case HEROTYPE.PR_CurlyHornKari:
			text = Localization.GetText(603);
			break;
		case HEROTYPE.PR_Vermundr:
			text = Localization.GetText(604);
			break;
		case HEROTYPE.PR_SinfjotliWolfHide:
			text = Localization.GetText(605);
			break;
		case HEROTYPE.PR_HakiSeaKing:
			text = Localization.GetText(606);
			break;
		case HEROTYPE.PR_HagbardSeaKing:
			text = Localization.GetText(607);
			break;
		case HEROTYPE.PR_HalfdanRagnarsson:
			text = Localization.GetText(608);
			break;
		case HEROTYPE.BlacksmithRegin:
			text = Localization.GetText(609);
			break;
		case HEROTYPE.ShieldMaidenLagertha:
			text = Localization.GetText(610);
			break;
		case HEROTYPE.PR_BerserkirHaraldr:
			text = Localization.GetText(611);
			break;
		case HEROTYPE.PR_AlfhildrLightElf:
			text = Localization.GetText(612);
			break;
		case HEROTYPE.EV_SantosClaws:
			text = Localization.GetText(613);
			break;
		case HEROTYPE.PR_FasTheDruid:
			text = Localization.GetText(614);
			break;
		case HEROTYPE.PR_ErikTheRed:
			text = Localization.GetText(615);
			break;
		case HEROTYPE.PR_Eddie:
			text = Localization.GetText(616);
			break;
		case HEROTYPE.PR_VidarFighterInWoods:
			text = Localization.GetText(617);
			break;
		case HEROTYPE.PR_FlygjurGuardianSpirit:
			text = Localization.GetText(618);
			break;
		case HEROTYPE.PR_KingVikarr:
			text = Localization.GetText(619);
			break;
		case HEROTYPE.PR_JotunStarkadder:
			text = Localization.GetText(620);
			break;
		case HEROTYPE.EV_SongTheCultivar:
			text = Localization.GetText(621);
			break;
		case HEROTYPE.EV_PoyMalusDomestica:
			text = Localization.GetText(622);
			break;
		case HEROTYPE.EV_SiebjornWulfmangler:
			text = Localization.GetText(623);
			break;
		case HEROTYPE.PR_Kelso:
			text = Localization.GetText(624);
			break;
		case HEROTYPE.PR_CharlesBarkley:
			text = Localization.GetText(625);
			break;
		case HEROTYPE.PR_Lemon:
			text = Localization.GetText(626);
			break;
		case HEROTYPE.EV_Coco:
			text = Localization.GetText(627);
			break;
		case HEROTYPE.PR_Klo:
			text = Localization.GetText(628);
			break;
		case HEROTYPE.PR_Heimdallr:
			text = Localization.GetText(629);
			break;
		case HEROTYPE.PR_Skaukatts:
			text = Localization.GetText(630);
			break;
		case HEROTYPE.EV_ChickenLicken:
			text = Localization.GetText(2732);
			break;
		case HEROTYPE.EV_DogHero:
			text = Localization.GetText(2733);
			break;
		}
		if (text == "")
		{
			text = "Viking With No Name Yet";
		}
		return text;
	}
}
