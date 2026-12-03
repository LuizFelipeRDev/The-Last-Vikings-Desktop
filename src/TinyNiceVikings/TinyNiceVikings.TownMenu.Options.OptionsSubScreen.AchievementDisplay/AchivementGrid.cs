using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.AchievementDisplay;

internal class AchivementGrid
{
	private List<AchievementIcon> achievementicons;

	private Vector2 Origin;

	public AchivementGrid(Player player)
	{
		Origin = new Vector2(100f, 100f);
		achievementicons = new List<AchievementIcon>();
		int num = player.achievements.achievemnts_Statuses.Length;
		int num2 = 0;
		int num3 = (int)Math.Ceiling((float)num / 4f);
		for (int i = 0; i < num3; i++)
		{
			for (int j = 0; j < 8; j++)
			{
				if (num2 < player.achievements.achievemnts_Statuses.Length)
				{
					AchievementIcon item = new AchievementIcon(j, i, player.achievements.achievemnts_Statuses[num2], num2);
					achievementicons.Add(item);
					num2++;
				}
			}
		}
	}

	public void ResetStatuses(Player player)
	{
		for (int i = 0; i < player.achievements.achievemnts_Statuses.Length; i++)
		{
			if (player.achievements.achievemnts_Statuses[i].rewardclaimed)
			{
				achievementicons[i].DectivateFlshingExclaim();
			}
		}
	}

	public int UpdateAchivementGrid(Player player, float DeltaTime, Vector2 Offset)
	{
		int result = -1;
		for (int i = 0; i < achievementicons.Count; i++)
		{
			if (achievementicons[i].UpdateAchievementIcon(Origin + Offset, player))
			{
				result = i;
			}
		}
		return result;
	}

	public void DrawAchivementGrid(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		for (int i = 0; i < achievementicons.Count; i++)
		{
			achievementicons[i].DrawAchievementIcon(pointspritebatch, Origin + Offset);
		}
	}
}
