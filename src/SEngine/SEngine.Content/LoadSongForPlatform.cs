using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Media;

namespace SEngine.Content;

public class LoadSongForPlatform
{
	public static Song LoadThisSong(ContentManager contentManager, string FilePathFromContentFolder)
	{
		Song song = null;
		return contentManager.Load<Song>(FilePathFromContentFolder);
	}
}
