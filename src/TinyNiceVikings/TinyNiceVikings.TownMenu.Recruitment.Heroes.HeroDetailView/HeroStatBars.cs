using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.Recruitment.Heroes.HeroDetailView;

internal class HeroStatBars
{
	private UI_Bar[] uibars;

	private bool HasBeenDiscovered;

	private bool Blocked;

	public HeroStatBars()
	{
		Blocked = false;
		uibars = new UI_Bar[3];
		for (int i = 0; i < 3; i++)
		{
			uibars[i] = new UI_Bar(SceneData.PixelScale, new Vector2(StatUIBars_Wpn.BarLength, 5f), Game1.WHitePixelRect, new Vector2(48f, StatUIBars_Wpn.HeightOffsetFromMainIcon + (float)(i * 18)));
		}
	}

	public void UpdateHeroStatBars()
	{
	}

	public void DrawHeroStatBars(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		StatUIBars_Wpn.StaticDrawUIBars(pointspritebatch, Offset, Blocked, uibars, DrawStats: false, null);
	}
}
