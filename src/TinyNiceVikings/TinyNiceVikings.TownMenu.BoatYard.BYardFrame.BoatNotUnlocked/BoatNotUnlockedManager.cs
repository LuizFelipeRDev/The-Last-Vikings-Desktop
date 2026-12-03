using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Boats;

namespace TinyNiceVikings.TownMenu.BoatYard.BYardFrame.BoatNotUnlocked;

internal class BoatNotUnlockedManager
{
	private BoatPortrait boatportrait;

	private UnlockedTextManager unlockedtextmanager;

	private Vector2 AnchorPoint;

	public BoatNotUnlockedManager(Player player, BoatType NextBoatType, float FrameTop)
	{
		boatportrait = new BoatPortrait(NextBoatType);
		unlockedtextmanager = new UnlockedTextManager(player);
		AnchorPoint.Y = FrameTop;
	}

	public void UpdateBoatNotUnlockedManager(float DeltaTime)
	{
	}

	public void DrawBoatNotUnlockedManager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		unlockedtextmanager.DrawParagraphTeletext(pointspritebatch, Offset + AnchorPoint);
		boatportrait.DrawBoatPortrait(pointspritebatch, Offset + AnchorPoint);
	}
}
