using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.LandBattles.SiegeTower.UpgadeSiegeTower.ManagerSiegeTowerView;

namespace TinyNiceVikings.TownMenu.BoatYard.BYardFrame.RevisedBYFrame;

internal class ViewContainer
{
	public BuyThingThing buylayout;

	private BuyBoatOrSeatTextManager buyboattextmanager;

	private Vector2 ExtraOffset;

	private BYFrame_SubHeading header;

	public ViewContainer(Player player, SetOrBoatChecker seatorboatcost, Vector2 FrameTop, float XShift)
	{
		buylayout = new BuyThingThing(seatorboatcost.costforThing, player, _DrawWithBlackBG: false, ConstructInStarightLine: true);
		buylayout.resourcepurchaser.vLocation.Y = FrameTop.Y + 190f * Sengine.ScreenRatioUpwardsMultiplier.Y;
		buyboattextmanager = new BuyBoatOrSeatTextManager(player, seatorboatcost, FrameTop);
		header = new BYFrame_SubHeading(seatorboatcost, FrameTop.Y);
		ExtraOffset = new Vector2(XShift, 0f);
	}

	public bool UpdateViewContainer(float DeltaTime, Player player, Vector2 Offset)
	{
		return buylayout.UpdateBuyThingThing(DeltaTime, player, Offset + ExtraOffset);
	}

	public void DrawViewContainer(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		buylayout.DrawBuyThingThing(pointspritebatch, Offset + ExtraOffset);
		header.DrawHeading(pointspritebatch, Offset);
		buyboattextmanager.DrawBuyBoatOrSeatTextManager(pointspritebatch, Offset);
	}
}
