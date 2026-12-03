using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.TownMenu.World.MainLayer;
using TinyNiceVikings.TownMenu.World.Sky;

namespace TinyNiceVikings.TownMenu.World;

internal class Skymanager
{
	private StarContainer starcontainer;

	private SkyBackground skybackground;

	private Moon moon;

	public Skymanager()
	{
		starcontainer = new StarContainer();
		skybackground = new SkyBackground();
		moon = new Moon();
	}

	public void UpdateSkymanager(float DeltaTime)
	{
		skybackground.UpdateSkyBackGround(DeltaTime);
	}

	public void DrawSkymanager(SpriteBatch pointspritebatch)
	{
		skybackground.DrawSkyBackground(pointspritebatch);
		moon.DrawMoon(pointspritebatch);
		starcontainer.DrawStarContainer(pointspritebatch);
	}
}
