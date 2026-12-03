using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.Adverts_Custom.AdWorld;

internal class AdvertSky : GameObject
{
	private Vector2 SkySCale;

	public AdvertSky(ADVERT_SKYTYPE skytype)
	{
		DrawRect = GetSky(skytype);
		SkySCale = new Vector2(Sengine.ReferenceScreenRes.X, Sengine.ReferenceScreenRes.Y / (float)DrawRect.Height);
	}

	public void DrawAdvertSky(SpriteBatch pointspritebatch)
	{
		Draw(pointspritebatch, AssetContainer.AdvertSheet, Vector2.Zero, SkySCale);
	}

	private Rectangle GetSky(ADVERT_SKYTYPE _skytype)
	{
		Rectangle result = new Rectangle(1022, 1, 1, 512);
		switch (_skytype)
		{
		case ADVERT_SKYTYPE.OutRn:
			result.X -= 3;
			break;
		case ADVERT_SKYTYPE.ABurner:
			result.X -= 6;
			break;
		case ADVERT_SKYTYPE.NMSky:
			result.X -= 9;
			break;
		}
		return result;
	}
}
