using SEngine.Localization;

namespace TinyNiceVikings.HeroInfo;

internal class HeroDescriptions
{
	internal static string GetHeroDescriotion(HEROTYPE herotype)
	{
		string result = "";
		switch (herotype)
		{
		case HEROTYPE.EricBloodaxe:
			result = Localization.GetText(631);
			break;
		case HEROTYPE.SweynForkbeard:
			result = Localization.GetText(632);
			break;
		case HEROTYPE.BorisOfBeard:
			result = Localization.GetText(633);
			break;
		case HEROTYPE.RagnarTheVulgar:
			result = Localization.GetText(634);
			break;
		case HEROTYPE.TrogdoorTheBold:
			result = Localization.GetText(635);
			break;
		case HEROTYPE.ThorOfLightning:
			result = Localization.GetText(636);
			break;
		case HEROTYPE.Poseidon:
			result = Localization.GetText(637);
			break;
		case HEROTYPE.CharlotteBraids:
			result = Localization.GetText(638);
			break;
		case HEROTYPE.OldorTwinSwords:
			result = Localization.GetText(639);
			break;
		case HEROTYPE.ColinTheAcurate:
			result = Localization.GetText(640);
			break;
		case HEROTYPE.BjornIronside:
			result = Localization.GetText(641);
			break;
		case HEROTYPE.BobelixTheLarge:
			result = Localization.GetText(642);
			break;
		case HEROTYPE.TheodorTheFriendly:
			result = Localization.GetText(643);
			break;
		case HEROTYPE.LaelTheMighty:
			result = Localization.GetText(644);
			break;
		case HEROTYPE.HackettTheUgly:
			result = Localization.GetText(645);
			break;
		case HEROTYPE.EdgarLongSpear:
			result = Localization.GetText(646);
			break;
		case HEROTYPE.UkritTheSupreme:
			result = Localization.GetText(647);
			break;
		case HEROTYPE.VioletWaiola:
			result = Localization.GetText(648);
			break;
		case HEROTYPE.ZikmundTheVictorious:
			result = Localization.GetText(649);
			break;
		case HEROTYPE.FafnirOfGreed:
			result = Localization.GetText(650);
			break;
		case HEROTYPE.IcarusOfPeace:
			result = Localization.GetText(651);
			break;
		case HEROTYPE.GalinaOfSerenity:
			result = Localization.GetText(652);
			break;
		case HEROTYPE.PrincessValda:
			result = Localization.GetText(653);
			break;
		case HEROTYPE.SharpArrowYaegar:
			result = Localization.GetText(654);
			break;
		case HEROTYPE.KacperTreasureHunter:
			result = Localization.GetText(655);
			break;
		case HEROTYPE.EgilOverlord:
			result = Localization.GetText(656);
			break;
		case HEROTYPE.MaarkuGodOfWar:
			result = Localization.GetText(657);
			break;
		case HEROTYPE.DivineProtectorAsmundr:
			result = Localization.GetText(658);
			break;
		case HEROTYPE.HelmetHjalmar:
			result = Localization.GetText(659);
			break;
		case HEROTYPE.BrunhildOfArmor:
			result = Localization.GetText(660);
			break;
		case HEROTYPE.PiperKokopelli:
			result = Localization.GetText(661);
			break;
		case HEROTYPE.EV_WestWindZephyrus:
			result = Localization.GetText(662);
			break;
		case HEROTYPE.EV_PrincessVolva:
			result = Localization.GetText(663);
			break;
		case HEROTYPE.ShakaMulu:
			result = Localization.GetText(664);
			break;
		case HEROTYPE.Gacha_Hercules:
			result = Localization.GetText(665);
			break;
		case HEROTYPE.EV_Virgo:
			result = Localization.GetText(666);
			break;
		case HEROTYPE.HorusNebra:
			result = Localization.GetText(667);
			break;
		case HEROTYPE.EV_HaconGrizzlebeard:
			result = Localization.GetText(668);
			break;
		case HEROTYPE.Mustachio:
			result = Localization.GetText(669);
			break;
		case HEROTYPE.EV_SagittariusChiron:
			result = Localization.GetText(670);
			break;
		case HEROTYPE.EV_SurtrBringerOfRagnarok:
			result = Localization.GetText(671);
			break;
		case HEROTYPE.Gacha_JotunnFrostKnight:
			result = Localization.GetText(672);
			break;
		case HEROTYPE.HeydarTheLion:
			result = Localization.GetText(673);
			break;
		case HEROTYPE.Gacha_BoreasNorthWind:
			result = Localization.GetText(674);
			break;
		case HEROTYPE.EV_ThemisLibra:
			result = Localization.GetText(675);
			break;
		case HEROTYPE.EV_Pisces:
			result = Localization.GetText(676);
			break;
		case HEROTYPE.EV_Scorpio:
			result = Localization.GetText(677);
			break;
		case HEROTYPE.EV_GeminiPollux:
			result = Localization.GetText(678);
			break;
		case HEROTYPE.EV_GeminiCastor:
			result = Localization.GetText(679);
			break;
		case HEROTYPE.EV_Aries:
			result = Localization.GetText(680);
			break;
		case HEROTYPE.EV_Taurus:
			result = Localization.GetText(681);
			break;
		case HEROTYPE.EV_Capricorn:
			result = Localization.GetText(682);
			break;
		case HEROTYPE.EV_Cancer:
			result = Localization.GetText(683);
			break;
		case HEROTYPE.EV_Aquarius:
			result = Localization.GetText(684);
			break;
		case HEROTYPE.EV_Medusa:
			result = Localization.GetText(685);
			break;
		case HEROTYPE.SpikeBallOlek:
			result = Localization.GetText(686);
			break;
		case HEROTYPE.VanceOfTheMoors:
			result = Localization.GetText(687);
			break;
		case HEROTYPE.BorghildThePoisoner:
			result = Localization.GetText(688);
			break;
		case HEROTYPE.PR_DaveRodden:
			result = Localization.GetText(689);
			break;
		case HEROTYPE.PR_QueenThornbjorg:
			result = Localization.GetText(690);
			break;
		case HEROTYPE.PR_CurlyHornKari:
			result = Localization.GetText(691);
			break;
		case HEROTYPE.PR_Vermundr:
			result = Localization.GetText(692);
			break;
		case HEROTYPE.PR_SinfjotliWolfHide:
			result = Localization.GetText(693);
			break;
		case HEROTYPE.PR_HakiSeaKing:
			result = Localization.GetText(694);
			break;
		case HEROTYPE.PR_HagbardSeaKing:
			result = Localization.GetText(695);
			break;
		case HEROTYPE.PR_HalfdanRagnarsson:
			result = Localization.GetText(696);
			break;
		case HEROTYPE.BlacksmithRegin:
			result = Localization.GetText(697);
			break;
		case HEROTYPE.ShieldMaidenLagertha:
			result = Localization.GetText(698);
			break;
		case HEROTYPE.PR_BerserkirHaraldr:
			result = Localization.GetText(699);
			break;
		case HEROTYPE.PR_AlfhildrLightElf:
			result = Localization.GetText(700);
			break;
		case HEROTYPE.EV_SantosClaws:
			result = Localization.GetText(701);
			break;
		case HEROTYPE.PR_FasTheDruid:
			result = Localization.GetText(702);
			break;
		case HEROTYPE.PR_ErikTheRed:
			result = Localization.GetText(703);
			break;
		case HEROTYPE.PR_Eddie:
			result = Localization.GetText(704);
			break;
		case HEROTYPE.PR_VidarFighterInWoods:
			result = Localization.GetText(705);
			break;
		case HEROTYPE.PR_FlygjurGuardianSpirit:
			result = Localization.GetText(706);
			break;
		case HEROTYPE.PR_KingVikarr:
			result = Localization.GetText(707);
			break;
		case HEROTYPE.PR_JotunStarkadder:
			result = Localization.GetText(708);
			break;
		case HEROTYPE.EV_SongTheCultivar:
			result = Localization.GetText(709);
			break;
		case HEROTYPE.EV_PoyMalusDomestica:
			result = Localization.GetText(710);
			break;
		case HEROTYPE.EV_SiebjornWulfmangler:
			result = Localization.GetText(711);
			break;
		case HEROTYPE.PR_Kelso:
			result = Localization.GetText(712);
			break;
		case HEROTYPE.PR_CharlesBarkley:
			result = Localization.GetText(713);
			break;
		case HEROTYPE.PR_Lemon:
			result = Localization.GetText(714);
			break;
		case HEROTYPE.EV_Coco:
			result = Localization.GetText(715);
			break;
		case HEROTYPE.PR_Klo:
			result = Localization.GetText(716);
			break;
		case HEROTYPE.PR_Heimdallr:
			result = Localization.GetText(717);
			break;
		case HEROTYPE.PR_Skaukatts:
			result = Localization.GetText(718);
			break;
		case HEROTYPE.EV_ChickenLicken:
			result = Localization.GetText(2734);
			break;
		case HEROTYPE.EV_DogHero:
			result = Localization.GetText(2735);
			break;
		}
		return result;
	}
}
