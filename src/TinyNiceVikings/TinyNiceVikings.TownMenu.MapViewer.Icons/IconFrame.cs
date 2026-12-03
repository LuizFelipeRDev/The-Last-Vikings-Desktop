using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.MapViewer.Icons;

internal class IconFrame : GameObject
{
	private bool IsCheckPoint;

	internal static Rectangle IconFrameBaseRect = new Rectangle(385, 173, 29, 29);

	public IconFrame(bool locked, bool ChainIsBroken, bool IsACheckPint)
	{
		IsCheckPoint = IsACheckPint;
		DrawRect = IconFrameBaseRect;
		if (locked)
		{
			DrawRect.X = 415;
		}
		scale = SceneData.PixelScale;
		SetDrawOriginToCentre();
		if (IsACheckPint)
		{
			if (!locked)
			{
				DrawRect.X = 593;
				DrawRect.Y = 142;
			}
			else
			{
				DrawRect.X = 623;
				DrawRect.Y = 142;
			}
		}
		if (ChainIsBroken && !locked)
		{
			SetAllColours(0.5f, 0.5f, 0.5f);
		}
	}

	public void SetLocked()
	{
		DrawRect = IconFrameBaseRect;
		DrawRect.X = 415;
		if (IsCheckPoint)
		{
			DrawRect.X = 623;
			DrawRect.Y = 142;
		}
	}

	public void UpdateIconFrame()
	{
	}

	public void DrawIconFrame(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, AssetContainer.UISheet, Offset);
	}

	public void SpecialDrawIconFrameForGuardianReveal(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		float num = fAlpha;
		float num2 = scale;
		fAlpha = 0.4f;
		scale *= 1.1f;
		Draw(pointspritebatch, AssetContainer.UISheet, Offset);
		scale = num2;
		fAlpha = num;
	}
}
