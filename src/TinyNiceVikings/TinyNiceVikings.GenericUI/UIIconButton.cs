using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.GenericUI;

internal class UIIconButton : UIButton
{
	private GameObject buttonFrame;

	private GameObject icon;

	private Texture2D texture;

	public Vector2 scaleVec;

	public UIIconButton(Rectangle itemDrawRect, Texture2D _texture)
	{
		buttonFrame = new GameObject();
		buttonFrame.DrawRect = new Rectangle(271, 24, 45, 18);
		buttonFrame.SetDrawOriginToCentre();
		buttonFrame.scale = scale;
		DrawRect = buttonFrame.DrawRect;
		icon = new GameObject();
		icon.DrawRect = itemDrawRect;
		icon.SetDrawOriginToCentre();
		icon.scale = scale;
		texture = _texture;
		scaleVec = new Vector2(scale, scale * Sengine.ScreenRatioUpwardsMultiplier.Y);
	}

	public override void DrawButton(SpriteBatch pointspritebatch, Vector2 offset, float ALpha = 1f)
	{
		buttonFrame.vLocation = vLocation;
		buttonFrame.Draw(pointspritebatch, AssetContainer.UISheet, offset, scaleVec * (scale / SceneData.PixelScale));
		icon.scale = scale;
		icon.vLocation = vLocation;
		icon.Draw(pointspritebatch, texture, offset);
	}
}
