using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings.LandBattles.BattleStart;

internal class BattleStartManager
{
	private BattleButton_Obj battlestartsign;

	private bool BattleStarted = false;

	public BattleStartManager(Player player)
	{
		battlestartsign = new BattleButton_Obj(player);
	}

	public bool UpdateBattleStartManager(float DeltaTime, Player player)
	{
		bool result = false;
		if (battlestartsign.UpdateBattleButton(DeltaTime, player) && !BattleStarted)
		{
			BattleStarted = true;
			result = true;
		}
		return result;
	}

	public void DrawBattleStartManager(SpriteBatch pointspritebatch)
	{
		battlestartsign.DrawBattleButton(pointspritebatch);
	}
}
