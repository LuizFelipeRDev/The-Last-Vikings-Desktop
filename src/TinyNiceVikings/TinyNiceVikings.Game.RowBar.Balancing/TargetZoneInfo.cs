using Microsoft.Xna.Framework;
using TinyNiceVikings.HeroInfo;

namespace TinyNiceVikings.Game.RowBar.Balancing;

internal class TargetZoneInfo
{
	internal static Vector3 GetColourForTargetZone(TargetZone thistargetzone)
	{
		Vector3 result = Vector3.Zero;
		switch (thistargetzone)
		{
		case TargetZone.Miss:
			result = new Vector3(1f, 0f, 0f);
			break;
		case TargetZone.EasyRow:
			result = new Vector3(0f, 1f, 0f);
			break;
		case TargetZone.NormalRow:
			result = new Vector3(0.5019608f, 1f, 0f);
			break;
		case TargetZone.PerfectRow:
			result = new Vector3(1f, 1f, 0f);
			break;
		case TargetZone.Arrows:
			result = new Vector3(0.4862745f, 0.1254902f, 0.35686275f);
			break;
		}
		return result;
	}

	internal static Rectangle GetRectForTargetZone(TargetZone thistargetzone)
	{
		Rectangle result = new Rectangle(11, 353, 1, 18);
		switch (thistargetzone)
		{
		case TargetZone.Miss:
			result = new Rectangle(11, 353, 1, 18);
			break;
		case TargetZone.EasyRow:
			result = new Rectangle(19, 353, 1, 18);
			break;
		case TargetZone.NormalRow:
			result = new Rectangle(23, 353, 1, 18);
			break;
		case TargetZone.UpgradedEasyRow_NowMedium:
			result = new Rectangle(23, 353, 1, 18);
			break;
		case TargetZone.PerfectRow:
			result = ((!HeroActiveSpecialsData.DrawBiggerBoostZone) ? new Rectangle(7, 353, 1, 18) : new Rectangle(22, 372, 1, 18));
			break;
		case TargetZone.UpgradedNormalRow_NowPerfect:
			result = new Rectangle(7, 353, 1, 18);
			break;
		case TargetZone.Arrows:
			result = ((!HeroActiveSpecialsData.DrawAmmoBarWithSkill) ? new Rectangle(31, 353, 1, 18) : new Rectangle(18, 372, 1, 18));
			break;
		case TargetZone.Health:
			result = new Rectangle(3, 353, 1, 18);
			break;
		case TargetZone.Money:
			result = new Rectangle(15, 353, 1, 18);
			break;
		case TargetZone.Shield:
			result = new Rectangle(27, 353, 1, 18);
			break;
		case TargetZone.HeroSpecial_TeleportToNextCity:
			result = new Rectangle(3, 353, 1, 18);
			break;
		case TargetZone.heroSpecial_MerchantSUpport_Barry__SWEEP:
			result = new Rectangle(3, 353, 1, 18);
			break;
		case TargetZone.Special_ThorLightning:
			result = new Rectangle(3, 353, 1, 18);
			break;
		case TargetZone.LandBattle_ExtraAttack:
			result = new Rectangle(238, 307, 1, 18);
			break;
		case TargetZone.LandBattle_ExtraCritical:
			result = new Rectangle(244, 307, 1, 18);
			break;
		case TargetZone.LandBattle_ExtraEvade:
			result = new Rectangle(241, 307, 1, 18);
			break;
		case TargetZone.LandBattle_ExtraBarSpeed:
			result = new Rectangle(247, 307, 1, 18);
			break;
		case TargetZone.LandBattle_ReplenishATroop:
			result = new Rectangle(250, 307, 1, 18);
			break;
		case TargetZone.LandBattle_Special:
			result = new Rectangle(253, 307, 1, 18);
			break;
		}
		return result;
	}
}
