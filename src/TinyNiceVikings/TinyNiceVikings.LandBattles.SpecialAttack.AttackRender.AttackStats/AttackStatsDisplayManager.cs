using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.LandBattles.SpecialAttack.AttackStats;

namespace TinyNiceVikings.LandBattles.SpecialAttack.AttackRender.AttackStats;

internal class AttackStatsDisplayManager
{
	public List<AttackStatEntry> attackentries;

	public AttackStatsDisplayManager()
	{
		attackentries = new List<AttackStatEntry>();
	}

	public void AddNewAttack(HEROSKILL skilltoattackwith, int HeroLevel)
	{
		AttackStatEntry item = new AttackStatEntry(skilltoattackwith, HeroLevel, attackentries.Count);
		attackentries.Add(item);
	}

	public void UpdateAttackStatsDisplayManager(float DeltaTime)
	{
		for (int i = 0; i < attackentries.Count; i++)
		{
			attackentries[i].UpdateAttackStatEntry(DeltaTime, i);
		}
		for (int num = attackentries.Count - 1; num > -1; num--)
		{
			if (!attackentries[num].bActive)
			{
				attackentries.RemoveAt(num);
			}
		}
	}

	public void DrawStatsDisplayManager(SpriteBatch pointspritebatch)
	{
		for (int i = 0; i < attackentries.Count; i++)
		{
			attackentries[i].DrawAttackStatEntry(pointspritebatch);
		}
	}
}
