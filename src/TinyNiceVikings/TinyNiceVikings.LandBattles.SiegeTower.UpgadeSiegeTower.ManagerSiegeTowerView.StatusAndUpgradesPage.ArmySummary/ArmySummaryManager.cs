using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.LandBattles.SiegeTower.UpgadeSiegeTower.ManagerSiegeTowerView.StatusAndUpgradesPage.ArmySummary;

internal class ArmySummaryManager
{
	private BlackBar blackbar;

	private ArmyUnitSummary VIkingUnits;

	private ArmyUnitSummary HeroUnits;

	public ArmySummaryManager(Player player)
	{
		blackbar = new BlackBar();
		VIkingUnits = new ArmyUnitSummary(player, Hero: false, blackbar.vLocation.Y);
		HeroUnits = new ArmyUnitSummary(player, Hero: true, blackbar.vLocation.Y);
	}

	public bool UpdateArmySummaryManager(float DeltaTime, Vector2 Offset, Player player)
	{
		bool result = false;
		if (Offset.X == 0f && player.player.touchinput.MultiTouchTapArray[0].X >= 0f)
		{
			result = MathStuff.CheckPointCollision(CollisionFromCentre: true, Offset + new Vector2(0f, blackbar.vLocation.Y), 1f, 1024f, blackbar.vScale.Y - 25f, player.player.touchinput.MultiTouchTapArray[0]);
		}
		return result;
	}

	public void DrawArmySummaryManager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		blackbar.DrawBlackBar(pointspritebatch, Offset);
		HeroUnits.DrawArmyUnitSummary(pointspritebatch, Offset, Drawheading: true);
		VIkingUnits.DrawArmyUnitSummary(pointspritebatch, Offset);
	}
}
