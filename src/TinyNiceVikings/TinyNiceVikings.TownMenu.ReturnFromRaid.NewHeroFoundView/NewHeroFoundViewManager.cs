using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.HeroInfo;

namespace TinyNiceVikings.TownMenu.ReturnFromRaid.NewHeroFoundView;

internal class NewHeroFoundViewManager
{
	private HeroViewFrameManager heroviewframe;

	public NewHeroFoundViewManager(Player player, HSData hsdata)
	{
		heroviewframe = new HeroViewFrameManager(player, ref hsdata);
	}

	public bool UpdateNewHeroFoundViewManager(float DeltaTime, Player player)
	{
		bool flag = heroviewframe.UpdateHeroViewFrameManager(DeltaTime, player);
		if (flag)
		{
			player.herostatusinfo.TransferHeroesAfterRevealScreen(player);
		}
		return flag;
	}

	public void DrawNewHeroFoundViewManager(SpriteBatch pointspritebatch)
	{
		heroviewframe.PreDrawHeroViewFrameManager(pointspritebatch);
		heroviewframe.DrawHeroViewFrameManager(pointspritebatch);
	}
}
