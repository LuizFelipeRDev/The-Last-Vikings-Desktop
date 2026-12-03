using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.LandBattles.LevlledButtons;
using TinyNiceVikings.LandBattles.SiegeTower.UpgadeSiegeTower.ManagerSiegeTowerView.StatusAndUpgradesPage.ArmySummary;

namespace TinyNiceVikings.LandBattles.SiegeTower.UpgadeSiegeTower.ManagerSiegeTowerView.StatusAndUpgradesPage;

internal class SiegeTowerMainPage
{
	private SiegeTowerUpgrades upgrades;

	private UITextButton backbutton;

	private ArmySummaryManager summary;

	public SiegeTowerMainPage(Player player)
	{
		upgrades = new SiegeTowerUpgrades(player);
		backbutton = ButtonGetter.GetBackButton();
		summary = new ArmySummaryManager(player);
	}

	public SiegeTowerPage UpdateSiegeTowerMainPage(float DeltaTime, Player player, Vector2 Offset)
	{
		SiegeTowerPage result = SiegeTowerPage.None;
		switch (upgrades.UpdateSiegeTowerUpgrades(player, Offset, DeltaTime))
		{
		case LevellButtonType.SiegeTower_MoreHeroes:
			result = SiegeTowerPage.HeroesSetUp;
			break;
		case LevellButtonType.SiegeTower_MoreRecruits:
			result = SiegeTowerPage.TroopsSetUp;
			break;
		case LevellButtonType.SiegeTower_MoreBarSpeed:
			result = SiegeTowerPage.StrategistsSetUp;
			break;
		case LevellButtonType.SiegeTower_TrainTroops:
			result = SiegeTowerPage.TrainingSetUp;
			break;
		case LevellButtonType.None:
			if (Offset.X == 0f && (backbutton.IsClicked(player.player.touchinput, Offset) || player.inputmap.BackTapped))
			{
				bool flag = true;
				player.inputmap.ConsumBackButton();
				result = SiegeTowerPage.FullExit;
			}
			break;
		}
		if (summary.UpdateArmySummaryManager(DeltaTime, Offset, player))
		{
			result = SiegeTowerPage.HeroAssignSetUp;
		}
		return result;
	}

	public void DrawSiegeTowerMainPage(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		upgrades.DrawSiegeTowerUpgrades(pointspritebatch, Offset);
		summary.DrawArmySummaryManager(pointspritebatch, Offset);
		backbutton.DrawButton(pointspritebatch, Offset);
	}
}
