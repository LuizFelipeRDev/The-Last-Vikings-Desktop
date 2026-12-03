using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.GenericUI;

internal class UIImageButton : UIButton
{
	private Texture2D textureRef;

	public UIImageButton(Rectangle drawrect, Texture2D texture)
	{
		scale = SceneData.PixelScale;
		DrawRect = drawrect;
		textureRef = texture;
		SetDrawOriginToCentre();
	}

	public override void DrawButton(SpriteBatch pointspritebatch, Vector2 offset, float Alpha = 1f)
	{
		fAlpha = 1f;
		if (!bActive)
		{
			fAlpha = 0.25f;
		}
		Draw(pointspritebatch, textureRef, offset);
	}
}
