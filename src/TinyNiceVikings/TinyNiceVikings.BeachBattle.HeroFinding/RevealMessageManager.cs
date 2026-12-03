using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.BeachBattle.PVPBattleDisplay.AttackHUD.ResultsBanner;
using TinyNiceVikings.HeroInfo;

namespace TinyNiceVikings.BeachBattle.HeroFinding;

internal class RevealMessageManager
{
	private DrawDisplayHandler drawdisplaytext;

	public RevealMessageManager(HEROTYPE herotype, Player player)
	{
		drawdisplaytext = new DrawDisplayHandler(HeroFindingTextData.GetStringForHeroReveal(herotype, player));
	}

	public bool UpdateRevealMessageManager(float DeltaTime, Player player, out bool ExitWasInitiated)
	{
		ExitWasInitiated = drawdisplaytext.UpdateDrawDisplayHandler(DeltaTime, player, out var FullyExitNow);
		return FullyExitNow;
	}

	public void DrawRevealMessageManager(SpriteBatch pointspritebatch, float ExtraVerticalOffset = 0f)
	{
		drawdisplaytext.DrawDrawDisplayHandler(pointspritebatch, ExtraVerticalOffset);
	}
}
