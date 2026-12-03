using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Adverts_Custom.AdData;

namespace TinyNiceVikings.Adverts_Custom.AdWorld;

internal class AdWorldManager
{
	private Advert_Floor advertfloor;

	private AdvertSky advertSky;

	private RandomBits randombits;

	private Advert_Floor Grass;

	private bool HasGrass;

	public AdWorldManager(AdInfo adinfo)
	{
		advertfloor = new Advert_Floor(adinfo.floor, IsGrass: false);
		HasGrass = false;
		if (adinfo.HasGrass)
		{
			HasGrass = true;
			Grass = new Advert_Floor(AD_WORLD_FLOOR.Water, IsGrass: true);
		}
		advertSky = new AdvertSky(adinfo.Sky);
		randombits = new RandomBits(adinfo.bits);
	}

	public void DrawAdWorldManager(SpriteBatch pointspritebatch)
	{
		advertSky.DrawAdvertSky(pointspritebatch);
		randombits.DrawRandomBits(pointspritebatch);
		if (HasGrass)
		{
			Grass.DrawAdvert_Floor(pointspritebatch);
		}
		advertfloor.DrawAdvert_Floor(pointspritebatch);
	}
}
