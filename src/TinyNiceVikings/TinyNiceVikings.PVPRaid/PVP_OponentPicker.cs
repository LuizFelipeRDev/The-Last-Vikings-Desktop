using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings.PVPRaid;

internal class PVP_OponentPicker
{
	public bool UpdatePVP_OponentPicker(out bool PlayerCancelledPickingOpponent, ref PVPGameState pvpgamestate)
	{
		bool result = false;
		PlayerCancelledPickingOpponent = false;
		pvpgamestate = PVPGameState.ShowingBattleSetUp;
		return result;
	}

	public void DrawPVP_OponentPicker(SpriteBatch pointsritebatch)
	{
	}
}
