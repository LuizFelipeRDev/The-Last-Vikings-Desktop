using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Gashapon.GachaRevealScreen;
using TinyNiceVikings.Gashapon.TunnelOfTimeCalculator;

namespace TinyNiceVikings.Adverrtising.TunnelOfTimeButtonManager;

internal class TunnelOfTimeGachaManager
{
	private TunnelOfTimeGacha gacha;

	private GachaRevealManager gachadisplay;

	public TunnelOfTimeGachaManager(Player player)
	{
		gacha = new TunnelOfTimeGacha(player);
		gachadisplay = new GachaRevealManager(gacha.gacha, player, _WillUseLerper: true, 0f, GachaLocation.Advertising);
	}

	public bool UpdateTunnelOfTimeGachaManager(float DeltaTime, Player player)
	{
		return gachadisplay.UpdateGachaRevealManager(DeltaTime, player);
	}

	public void DrawTunnelOfTimeGachaManager(SpriteBatch pointspritebatch)
	{
		gachadisplay.DrawGachaRevealManager(pointspritebatch);
	}
}
