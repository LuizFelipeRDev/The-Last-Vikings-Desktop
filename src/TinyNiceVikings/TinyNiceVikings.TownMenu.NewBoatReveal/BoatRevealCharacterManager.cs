using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings.TownMenu.NewBoatReveal;

internal class BoatRevealCharacterManager
{
	public BoatGuy_ForReveal boatguy;

	public BoatRevealCharacterManager(bool IsNewBoat, bool IsLastSeat, Player player)
	{
		boatguy = new BoatGuy_ForReveal(IsNewBoat, IsLastSeat, player);
	}

	public bool UpdateBoatRevealCharacterManager(float DeltaTime, Player player, bool StartTalkingNow)
	{
		return boatguy.UpdateBoatGuy_ForReveal(DeltaTime, player, StartTalkingNow);
	}

	public void DrawBoatRevealCharacterManager(SpriteBatch pointspritebatch)
	{
		boatguy.DrawBoatGuy_ForReveal(pointspritebatch);
	}
}
