using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.LandBattles.LevlledButtons;

namespace TinyNiceVikings.LandBattles.SiegeTower.UpgadeSiegeTower.ManagerSiegeTowerView.StatusAndUpgradesPage;

internal class SiegeTowerUpgrades
{
	private List<LandBattleLevelButton> UpgradeButtons;

	public SiegeTowerUpgrades(Player player)
	{
		UpgradeButtons = new List<LandBattleLevelButton>();
		for (int i = 0; i < 2; i++)
		{
			for (int j = 0; j < 2; j++)
			{
				LandBattleLevelButton item = new LandBattleLevelButton((LevellButtonType)(i + j * 2), player)
				{
					vLocation = new Vector2(100 + 150 * i, 200f * Sengine.ScreenRationReductionMultiplier.Y + (float)(j * 150) * Sengine.ScreenRatioUpwardsMultiplier.Y)
				};
				UpgradeButtons.Add(item);
			}
		}
	}

	public LevellButtonType UpdateSiegeTowerUpgrades(Player player, Vector2 Offset, float DeltaTime)
	{
		LevellButtonType result = LevellButtonType.None;
		for (int i = 0; i < UpgradeButtons.Count; i++)
		{
			if (UpgradeButtons[i].UpdateLandBattleLevelButton(player, Offset, DeltaTime))
			{
				result = UpgradeButtons[i].levelbuttontype;
			}
		}
		return result;
	}

	public void DrawSiegeTowerUpgrades(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		for (int i = 0; i < UpgradeButtons.Count; i++)
		{
			UpgradeButtons[i].DrawLandBattleLevelButton(pointspritebatch, Offset);
		}
	}
}
