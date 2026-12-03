using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.MapViewer.Icons;

internal class IconBridge : GameObject
{
	private static Rectangle LeftToRightGold = new Rectangle(464, 186, 31, 3);

	private static Rectangle LeftToRightLocked = new Rectangle(464, 189, 31, 3);

	private static Rectangle AngleRightToLeftGold = new Rectangle(496, 174, 28, 28);

	private static Rectangle AngleRightTpLeftLocked = new Rectangle(554, 174, 28, 28);

	private static Rectangle AngleLeftToRightGold = new Rectangle(525, 174, 28, 28);

	private static Rectangle AngleLeftToRightLocked = new Rectangle(583, 174, 28, 28);

	public IconBridge(IconBridgeType iconbridgetype, Icon icon, float WidthBetweenIcons, bool ChainIsBroken)
	{
		switch (iconbridgetype)
		{
		case IconBridgeType.LeftToRightGold:
			DrawRect = LeftToRightGold;
			break;
		case IconBridgeType.LeftToRightLocked:
			DrawRect = LeftToRightLocked;
			break;
		case IconBridgeType.RightToLeftGold:
			DrawRect = LeftToRightGold;
			break;
		case IconBridgeType.RightToLeftLocked:
			DrawRect = LeftToRightLocked;
			break;
		case IconBridgeType.AngleRightToLeftGold:
			DrawRect = AngleRightToLeftGold;
			break;
		case IconBridgeType.AngleRightTpLeftLocked:
			DrawRect = AngleRightTpLeftLocked;
			break;
		case IconBridgeType.AngleLeftToRightGold:
			DrawRect = AngleLeftToRightGold;
			break;
		case IconBridgeType.AngleLeftToRightLocked:
			DrawRect = AngleLeftToRightLocked;
			break;
		}
		scale = SceneData.PixelScale;
		SetDrawOriginToCentre();
		if (iconbridgetype == IconBridgeType.AngleRightToLeftGold || iconbridgetype == IconBridgeType.AngleRightTpLeftLocked)
		{
			vLocation = new Vector2(WidthBetweenIcons * -0.5f, WidthBetweenIcons * 0.5f);
		}
		else if (iconbridgetype == IconBridgeType.AngleLeftToRightGold || iconbridgetype == IconBridgeType.AngleLeftToRightLocked)
		{
			vLocation = new Vector2(WidthBetweenIcons * 0.5f, WidthBetweenIcons * 0.5f);
		}
		else if (iconbridgetype == IconBridgeType.RightToLeftGold || iconbridgetype == IconBridgeType.RightToLeftLocked)
		{
			vLocation = new Vector2(WidthBetweenIcons * -1f, 0f);
		}
		else
		{
			vLocation = new Vector2(WidthBetweenIcons * 1f, 0f);
		}
		if (ChainIsBroken && (iconbridgetype == IconBridgeType.AngleLeftToRightGold || iconbridgetype == IconBridgeType.AngleRightToLeftGold || iconbridgetype == IconBridgeType.LeftToRightGold || iconbridgetype == IconBridgeType.RightToLeftGold))
		{
			SetAllColours(0.5f, 0.5f, 0.5f);
		}
	}

	public void DrawIconBridge(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, AssetContainer.UISheet, Offset);
	}
}
