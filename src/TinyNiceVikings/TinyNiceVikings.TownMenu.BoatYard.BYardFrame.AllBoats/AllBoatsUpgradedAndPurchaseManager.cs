using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Boats;
using TinyNiceVikings.TownMenu.BoatYard.BYardFrame.BoatNotUnlocked;

namespace TinyNiceVikings.TownMenu.BoatYard.BYardFrame.AllBoats;

internal class AllBoatsUpgradedAndPurchaseManager
{
	private BoatPortrait boatportrait;

	private UnlockedTextManager unlockedtextmanager;

	private Vector2 AnchorPoint;

	public AllBoatsUpgradedAndPurchaseManager(Player player, float FrameTop)
	{
		boatportrait = new BoatPortrait(BoatType.FourteenthBoat_Griffin);
		unlockedtextmanager = new UnlockedTextManager(player, IsForAllBoatsUnlocked: true);
		AnchorPoint.Y = FrameTop;
	}

	public void UpdateAllBoatsUpgradedAndPurchaseManager(float DeltaTime)
	{
	}

	public void DrawAllBoatsUpgradedAndPurchaseManager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		unlockedtextmanager.DrawParagraphTeletext(pointspritebatch, Offset + AnchorPoint);
		boatportrait.DrawBoatPortrait(pointspritebatch, Offset + AnchorPoint);
	}
}
