using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings.TownMenu.ReturnFromRaid.HeroXPView.UIStuff.XPDisplay;

internal class XPBarManager
{
	private XPBar_UIBar xpbar;

	private CurrentXPText currentXPText;

	private levelProgress levelprogress;

	public XPBarManager(Player player, int HeroIndex, int NumberLerperStartingValue)
	{
		float num = 800f;
		xpbar = new XPBar_UIBar(player, HeroIndex, num);
		currentXPText = new CurrentXPText(player, NumberLerperStartingValue, num);
		levelprogress = new levelProgress(player, HeroIndex);
	}

	public bool UpdateXPBarManager(float RAwPercentageProgress, int NumberLerperValue, float DeltaTime, Player player)
	{
		bool result = false;
		bool isFull_AndIsAtCap = xpbar.IsFull_AndIsAtCap;
		bool flag = xpbar.UpdateXPBar_UIBar(RAwPercentageProgress, DeltaTime, player);
		if (flag)
		{
			currentXPText.XPWrap_LevelUp();
		}
		currentXPText.UpdateCurrentXPText(NumberLerperValue, DeltaTime);
		if (isFull_AndIsAtCap != xpbar.IsFull_AndIsAtCap)
		{
			result = true;
		}
		levelprogress.UpdatelevelProgress(flag, DeltaTime);
		return result;
	}

	public void DrawXPBarManager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		xpbar.DrawXPBar_UIBar(pointspritebatch, Offset);
		currentXPText.DrawCurrentXPText(pointspritebatch, Offset);
		levelprogress.DrawlevelProgress(pointspritebatch, Offset);
	}
}
