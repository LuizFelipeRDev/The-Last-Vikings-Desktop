using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace TinyNiceVikings.GenericUI.UIData;

internal class UITiledFrameboxData
{
	private static Dictionary<UITiledFramebox.STYLE, UITiledFrameBoxStyle> dDrawData = null;

	private static void Init()
	{
		dDrawData = new Dictionary<UITiledFramebox.STYLE, UITiledFrameBoxStyle> { 
		{
			UITiledFramebox.STYLE.STANDARD,
			new UITiledFrameBoxStyle(new Rectangle(228, 307, 32, 32), new Rectangle(260, 307, 32, 32), new Rectangle(388, 307, 32, 32), new Rectangle(228, 339, 32, 32), new Rectangle(260, 339, 32, 32), new Rectangle(388, 339, 32, 32), new Rectangle(228, 467, 32, 32), new Rectangle(260, 467, 32, 32), new Rectangle(388, 467, 32, 32), AssetContainer.UISheet, AssetContainer.PixelFont)
		} };
	}

	public static UITiledFrameBoxStyle GetFrameStyle(UITiledFramebox.STYLE style)
	{
		if (dDrawData == null)
		{
			Init();
		}
		return dDrawData[style];
	}
}
