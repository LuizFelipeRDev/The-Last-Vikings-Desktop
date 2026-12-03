using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.HeroInfo.HeroSpecials;

namespace TinyNiceVikings.LandBattles.SpecialAttack.SpecialQueue;

internal class SpecialQueueManager
{
	private List<SpecialQueedIcon> queueicons;

	private QueuPositionContainer positioncontroller;

	private int CurrentQueuLength;

	public SpecialQueueManager()
	{
		queueicons = new List<SpecialQueedIcon>();
		positioncontroller = new QueuPositionContainer();
		CurrentQueuLength = 0;
	}

	public bool AddNewheroskill(HEROSKILL heroskill, Vector2 Origin, int herolevel)
	{
		bool result = false;
		Vector2 target = Vector2.Zero;
		if (CurrentQueuLength < SpecialAttackManager.MaximumQueuLength)
		{
			target = positioncontroller.GetPositin(CurrentQueuLength);
		}
		bool flag = false;
		if (queueicons.Count < 4)
		{
			for (int i = 0; i < queueicons.Count; i++)
			{
				if (!queueicons[i].bActive)
				{
					flag = true;
					queueicons[i].ActivateSpecialQueedIcon(heroskill, Origin, target, herolevel);
				}
			}
			if (!flag)
			{
				SpecialQueedIcon specialQueedIcon = new SpecialQueedIcon();
				specialQueedIcon.ActivateSpecialQueedIcon(heroskill, Origin, target, herolevel);
				queueicons.Add(specialQueedIcon);
			}
			CurrentQueuLength++;
			result = true;
		}
		return result;
	}

	public void UpdateSpecialQueueManager(float DeltaTime)
	{
		for (int i = 0; i < queueicons.Count; i++)
		{
			queueicons[i].UpdateSpecialQueedIcon(DeltaTime);
		}
	}

	public void DrawSpecialQueueManager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		positioncontroller.DrawQueuPositionContainer(pointspritebatch, Offset);
		for (int i = 0; i < queueicons.Count; i++)
		{
			queueicons[i].DrawSpecialQueedIcon(pointspritebatch, Offset);
		}
	}

	public List<HeroSkillAndLevelPair> GetQueuedAttacks(bool Consume)
	{
		List<HeroSkillAndLevelPair> list = new List<HeroSkillAndLevelPair>();
		for (int i = 0; i < queueicons.Count; i++)
		{
			if (queueicons[i].bActive && !queueicons[i].IsBeingConsumed)
			{
				HeroSkillAndLevelPair item = new HeroSkillAndLevelPair(queueicons[i].heroskill, queueicons[i].herolevel);
				if (Consume)
				{
					queueicons[i].Consume();
				}
				list.Add(item);
			}
		}
		if (Consume && list.Count > 0)
		{
			queueicons = new List<SpecialQueedIcon>();
		}
		CurrentQueuLength = 0;
		return list;
	}
}
