using Microsoft.Xna.Framework;
using TinyNiceVikings.HeroInfo;

namespace TinyNiceVikings.Game.RowBar.Balancing;

internal class RowBarData
{
	internal static float EntireBarHeight = 54f;

	internal static float FullBarLength = 600f;

	internal static float BaseValueForEasy = 0.18f;

	internal static float BaseValueForPerfect = 0.05f;

	internal static float BaseValueForArrows = 0.05f;

	internal static float BaseValueForBigArrows = 0.1f;

	internal static float BaseValueForNormal = 0.1f;

	internal static float Land_BaseValue_DamageMultiplier = 0.13f;

	internal static float Land_BaseValue_CritMultiplier = 0.1f;

	internal static float Land_BaseValue_EvadeMultiplier = 0.1f;

	internal static float Land_BaseValue_SpeedUpMult = 0.08f;

	internal static float Land_BaseValue_Special = 0.03f;

	internal static float Land_BaseValue_Replenish = 0.03f;

	internal static Rectangle GetTargetZoneIconRect(TargetZone targetzone)
	{
		Rectangle result = new Rectangle(0, 0, 0, 0);
		switch (targetzone)
		{
		case TargetZone.Arrows:
			result = ((!HeroActiveSpecialsData.DrawAmmoPointerWithSkill) ? new Rectangle(144, 288, 17, 18) : new Rectangle(0, 444, 21, 22));
			break;
		case TargetZone.EasyRow:
			result = new Rectangle(198, 288, 17, 18);
			break;
		case TargetZone.UpgradedEasyRow_NowMedium:
			result = new Rectangle(0, 490, 21, 22);
			break;
		case TargetZone.NormalRow:
			result = new Rectangle(180, 288, 17, 18);
			break;
		case TargetZone.PerfectRow:
			result = new Rectangle(162, 288, 17, 18);
			break;
		case TargetZone.UpgradedNormalRow_NowPerfect:
			result = new Rectangle(0, 421, 21, 22);
			break;
		case TargetZone.Shield:
			result = new Rectangle(126, 288, 17, 18);
			break;
		case TargetZone.Money:
			result = new Rectangle(108, 288, 17, 18);
			break;
		case TargetZone.Health:
			result = new Rectangle(252, 288, 17, 18);
			break;
		case TargetZone.HeroSpecial_TeleportToNextCity:
			result = new Rectangle(0, 467, 21, 22);
			break;
		case TargetZone.heroSpecial_MerchantSUpport_Barry__SWEEP:
			result = new Rectangle(0, 513, 21, 22);
			break;
		case TargetZone.Special_ThorLightning:
			result = new Rectangle(60, 991, 21, 22);
			break;
		case TargetZone.LandBattle_ExtraAttack:
			result = new Rectangle(251, 260, 17, 18);
			break;
		case TargetZone.LandBattle_ExtraCritical:
			result = new Rectangle(287, 260, 17, 18);
			break;
		case TargetZone.LandBattle_ExtraEvade:
			result = new Rectangle(269, 260, 17, 18);
			break;
		case TargetZone.LandBattle_ExtraBarSpeed:
			result = new Rectangle(323, 260, 17, 18);
			break;
		case TargetZone.LandBattle_ReplenishATroop:
			result = new Rectangle(305, 260, 17, 18);
			break;
		case TargetZone.LandBattle_Special:
			result = new Rectangle(237, 282, 21, 22);
			break;
		}
		return result;
	}
}
