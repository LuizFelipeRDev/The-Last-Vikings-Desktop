using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter;
using TinyNiceVikings.BeachBattle.PVPBattleDisplay.ArmyBoatAndBattle;
using TinyNiceVikings.LandBattles.LandBattleCombat;
using TinyNiceVikings.TownMenu.World;

namespace TinyNiceVikings.LandBattles.XPDrop;

internal class XPDropManager
{
	public XPDropManager(AttackingGroupController playerAttackingGroupController)
	{
		if (XPListHolder.xptexts == null)
		{
			XPListHolder.xptexts = new List<XPText>();
			XPListHolder.xpbottles = new List<XPBottle>();
		}
		for (int i = 0; i < XPListHolder.xpbottles.Count; i++)
		{
			XPListHolder.xpbottles[i].Reset();
		}
		for (int j = 0; j < XPListHolder.xptexts.Count; j++)
		{
			XPListHolder.xptexts[j].Reset();
		}
	}

	public void AdXP(float ManaCost, bool IsEpic, Player player, int HeroLevelForThisAttack)
	{
		float num = 1f + (float)HeroLevelForThisAttack * 0.25f;
		ManaCost *= 0.3f * num;
		int num2 = 0;
		int currentWave = WaveWrapManager.CurrentWave;
		float num3 = 1f;
		currentWave--;
		if (currentWave > 0)
		{
			int num4 = currentWave;
			if (currentWave > 4)
			{
				num4 = 4;
			}
			num3 += (float)num4 * 0.5f;
			currentWave -= 4;
		}
		if (currentWave > 0)
		{
			if (currentWave >= 15)
			{
				currentWave = 15;
			}
			num3 += (float)currentWave * 0.2f;
		}
		num2 = (int)(num3 * ManaCost * 2f);
		if (!IsEpic)
		{
			if (num2 <= 0)
			{
				return;
			}
			int num5 = 0;
			for (int i = 0; i < ArmyPixelCharacterListGenerator.HeroesFromLastArmyConstructed.Count; i++)
			{
				if (ArmyPixelCharacterListGenerator.HeroesFromLastArmyConstructed[i].Character_ref.bActive)
				{
					num5++;
				}
			}
			if (num5 <= 0)
			{
				return;
			}
			int num6 = Game1.Rnd.Next(0, num5);
			int num7 = 0;
			for (int j = 0; j < ArmyPixelCharacterListGenerator.HeroesFromLastArmyConstructed.Count; j++)
			{
				if (ArmyPixelCharacterListGenerator.HeroesFromLastArmyConstructed[j].Character_ref.bActive)
				{
					if (num7 == num6)
					{
						bool atCap = ArmyPixelCharacterListGenerator.HeroesFromLastArmyConstructed[j].AddXP(num2, player);
						AddXPText(num2, ArmyPixelCharacterListGenerator.HeroesFromLastArmyConstructed[j].Character_ref, atCap);
					}
					num7++;
				}
			}
			return;
		}
		for (int k = 0; k < ArmyPixelCharacterListGenerator.HeroesFromLastArmyConstructed.Count; k++)
		{
			if (ArmyPixelCharacterListGenerator.HeroesFromLastArmyConstructed[k].Character_ref.bActive)
			{
				bool atCap2 = ArmyPixelCharacterListGenerator.HeroesFromLastArmyConstructed[k].AddXP(num2, player);
				AddXPText(num2, ArmyPixelCharacterListGenerator.HeroesFromLastArmyConstructed[k].Character_ref, atCap2);
			}
		}
	}

	private void AddXPText(int NewXp, Character VikingHero, bool AtCap)
	{
		bool flag = false;
		float num = 2f;
		for (int i = 0; i < XPListHolder.xptexts.Count; i++)
		{
			if (!XPListHolder.xptexts[i].bActive && !flag)
			{
				flag = true;
				XPListHolder.xptexts[i].ActivatXP(NewXp, VikingHero, AtCap, num);
			}
		}
		if (!flag)
		{
			XPText xPText = new XPText();
			xPText.ActivatXP(NewXp, VikingHero, AtCap, num);
			XPListHolder.xptexts.Add(xPText);
		}
		flag = false;
		for (int j = 0; j < XPListHolder.xpbottles.Count; j++)
		{
			if (!XPListHolder.xpbottles[j].bActive && !flag)
			{
				flag = true;
				XPListHolder.xpbottles[j].ActivateNewXPBottole(VikingHero, NewXp, AtCap, num);
			}
		}
		if (!flag)
		{
			XPBottle xPBottle = new XPBottle();
			xPBottle.ActivateNewXPBottole(VikingHero, NewXp, AtCap, num);
			XPListHolder.xpbottles.Add(xPBottle);
		}
	}

	public void UpdateXPDropManager(float DeltaTime)
	{
		for (int i = 0; i < XPListHolder.xptexts.Count; i++)
		{
			XPListHolder.xptexts[i].UpdateXPText(DeltaTime);
		}
		for (int j = 0; j < XPListHolder.xpbottles.Count; j++)
		{
			XPListHolder.xpbottles[j].UpdateXPBottle(DeltaTime);
		}
	}

	public void DrawXPDropManager(SpriteBatch pointspritebatch)
	{
		for (int i = 0; i < XPListHolder.xptexts.Count; i++)
		{
			XPListHolder.xptexts[i].DrawXPText(pointspritebatch);
		}
		for (int j = 0; j < XPListHolder.xpbottles.Count; j++)
		{
			XPListHolder.xpbottles[j].DrawXPBottle(pointspritebatch);
		}
	}
}
