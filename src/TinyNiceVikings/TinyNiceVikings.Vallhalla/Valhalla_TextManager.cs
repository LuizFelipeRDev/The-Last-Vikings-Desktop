using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.TownMenu.HeadingsManager;

namespace TinyNiceVikings.Vallhalla;

internal class Valhalla_TextManager
{
	private string HeroName;

	private ScreenHeadingManager screenheadingmanager;

	public Valhalla_TextManager(int HeroIndexTaken)
	{
		HeroName = HeroNames.GetHeroTypeToString((HEROTYPE)HeroIndexTaken);
		screenheadingmanager = new ScreenHeadingManager();
		screenheadingmanager.SetVallHalla();
	}

	public void UpdateValhalla_TextManager(float DeltaTime)
	{
		screenheadingmanager.UpdateScreenHeadingManager(DeltaTime);
	}

	public void DrawValhalalaTextManager(SpriteBatch pointspritebatch, int RelicTaken, int HeroIndexTaken, bool HeroWasTaken)
	{
		screenheadingmanager.DrawScreenHeadingManager(pointspritebatch);
	}
}
