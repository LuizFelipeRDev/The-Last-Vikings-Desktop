using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.Recruitment.Recruitment;

internal class BarManager
{
	private UI_Bar UIbar;

	private float LastArmySize;

	public BarManager(Player player, Vector2 FramePositionY, float CenterOfMainPanel)
	{
		UIbar = new UI_Bar(SceneData.PixelScale, new Vector2(100f, 8f), Game1.WHitePixelRect, new Vector2(CenterOfMainPanel, FramePositionY.Y + 142f * Sengine.ScreenRatioUpwardsMultiplier.Y));
		UIBarColourSetUp.SetColoursForBar(ref UIbar);
		float num = -50f;
		UIbar.vLocation.Y += Sengine.UltraWideSreenUpwardsMultiplier * num - num;
		LastArmySize = player.playerarmy.getCurrentTotalUnitsInBaseCamp();
		SetNewFullness(player);
	}

	public void SetNewFullness(Player player)
	{
		float num = player.boatdatamanager.GetMostRecentlySelectedBoatData().SeatsBuilt;
		if (player.stats.LandBattlesWon > 0)
		{
			int numberOfTroopsThatCanBeDeployed = player.siegetowerstatus.GetNumberOfTroopsThatCanBeDeployed();
			if ((float)numberOfTroopsThatCanBeDeployed > num)
			{
				num = numberOfTroopsThatCanBeDeployed;
			}
		}
		if (LastArmySize < num)
		{
			UIbar.SetFullness(LastArmySize / num);
			UIBarColourSetUp.SetColoursForBar(ref UIbar);
		}
		else
		{
			UIbar.SetFullness(1f);
			ColourData.SetGreenBar(UIbar);
		}
	}

	public void UpdateBarManager(float DeltaTime, float AarmySize, Player player)
	{
		if (AarmySize != LastArmySize)
		{
			LastArmySize = AarmySize;
			SetNewFullness(player);
		}
	}

	public void DrawBarManager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		UIbar.DrawUI_Bar(pointspritebatch, Offset, AssetContainer.SpriteSheet);
	}
}
