using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.HeroInfo.HeroSpecials;
using TinyNiceVikings.LandBattles.XPDrop;

namespace TinyNiceVikings.LandBattles.SpecialAttack.CriticalPowerDisplay;

internal class ClashRenderer
{
	private List<Clashrenderobject> clashrenderList;

	public ClashRenderer()
	{
		clashrenderList = new List<Clashrenderobject>();
	}

	public void SetUpNewAttack(HEROSKILL heroskillforthisattack, int HeroLevel, HeroSkillPrimaryType enemypower, XPDropManager xpdropmanager, Player player)
	{
		LandBattlePowerPack landBattleAttackPower = HeroSpecialsLandBattle.GetLandBattleAttackPower(heroskillforthisattack, HeroLevel);
		bool flag = false;
		for (int i = 0; i < clashrenderList.Count; i++)
		{
			if (!flag && !clashrenderList[i].bActive)
			{
				flag = true;
				clashrenderList[i].ActivateClashrenderobject(landBattleAttackPower.heroSkillPrimaryType, enemypower);
			}
		}
		if (!flag)
		{
			Clashrenderobject clashrenderobject = new Clashrenderobject();
			clashrenderobject.ActivateClashrenderobject(landBattleAttackPower.heroSkillPrimaryType, enemypower);
			clashrenderList.Add(clashrenderobject);
		}
		xpdropmanager.AdXP(landBattleAttackPower.GetmanaCostSpent(), landBattleAttackPower.heroSkillPrimaryType == enemypower, player, landBattleAttackPower.HeroLevel);
	}

	public void UpdateClashRenderer(float DeltaTime)
	{
		for (int i = 0; i < clashrenderList.Count; i++)
		{
			clashrenderList[i].UpdateClashrenderobject(DeltaTime);
		}
	}

	public void DrawClashRenderer(SpriteBatch pointspritebatch)
	{
		for (int i = 0; i < clashrenderList.Count; i++)
		{
			clashrenderList[i].DrawClashrenderobject(pointspritebatch);
		}
	}
}
