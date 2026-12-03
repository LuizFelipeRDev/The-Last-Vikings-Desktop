using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings.BeachBattle.PVPBattleDisplay.AttackHUD.ResultsBanner.Lose;

internal class LoseDisplayManager
{
	private DrawDisplayHandler drawdisplaytexthandler;

	private AllyBanner allybanner;

	public LoseDisplayManager()
	{
		drawdisplaytexthandler = new DrawDisplayHandler(LoseTextGetter.GetLoseText());
		allybanner = new AllyBanner();
	}

	public bool UpdateLoseDisplayManager(float DeltaTime, Player player, out bool FullyExitNow)
	{
		bool flag = drawdisplaytexthandler.UpdateDrawDisplayHandler(DeltaTime, player, out FullyExitNow);
		allybanner.UpdateAllyBanner(DeltaTime, flag);
		return flag;
	}

	public void DrawLoseDisplayManager(SpriteBatch pointspritebatch, Vector2 ExtraOffset)
	{
		drawdisplaytexthandler.DrawDrawDisplayHandler(pointspritebatch, ExtraOffset.Y);
		allybanner.DrawAllyBanner(pointspritebatch, ExtraOffset);
	}
}
