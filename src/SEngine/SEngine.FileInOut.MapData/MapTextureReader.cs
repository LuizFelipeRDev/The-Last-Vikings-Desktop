using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace SEngine.FileInOut.MapData;

internal class MapTextureReader
{
	private static Color[] MapData;

	public MapTextureReader(Texture2D MapDataImage)
	{
		if (MapData == null)
		{
			MapData = new Color[MapDataImage.Width * MapDataImage.Height];
			MapDataImage.GetData(MapData);
		}
	}
}
