using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings.TownMenu.MapViewer.Icons;

internal class GoldReplenishmentManager
{
	internal static GoldReplenishmentIcon[] replenhsimenticons;

	private int NumberToDraw;

	public GoldReplenishmentManager()
	{
		if (replenhsimenticons == null)
		{
			replenhsimenticons = new GoldReplenishmentIcon[3];
			for (int i = 0; i < 3; i++)
			{
				replenhsimenticons[i] = new GoldReplenishmentIcon(i);
			}
		}
		NumberToDraw = 1;
	}

	public void DrawGoldReplenishmentManager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		for (int i = 0; i < 3; i++)
		{
			replenhsimenticons[i].DrawGoldReplenishmentIcon(pointspritebatch, Offset, NumberToDraw > i);
		}
	}
}
