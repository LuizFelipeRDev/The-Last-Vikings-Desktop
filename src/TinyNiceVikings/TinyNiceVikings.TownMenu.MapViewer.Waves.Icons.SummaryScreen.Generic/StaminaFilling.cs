using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.MapViewer.Waves.Icons.SummaryScreen.Generic;

internal class StaminaFilling : GameObject
{
	private bool IsFullyEmpty;

	private Vector2 vscale;

	private bool IsBonus;

	public bool IsActive;

	private bool IsOverCap;

	internal static Rectangle StaminaDrawRect = new Rectangle(189, 58, 5, 10);

	public StaminaFilling(float StainaNibblitWidth, int Index, bool _IsActive, int Capacity)
	{
		IsActive = _IsActive;
		IsFullyEmpty = false;
		DrawRect = Game1.WHitePixelRect;
		vscale = new Vector2(StainaNibblitWidth - 1.5f, 18f);
		SetDrawOriginToCentre();
		if (IsActive)
		{
			SetAllColours(ColourData.GoldTextColour);
		}
		else
		{
			SetAllColours(0.2509804f, 11f / 85f, 1f / 15f);
		}
		vLocation = new Vector2((float)Capacity * StainaNibblitWidth * -0.5f, 0f);
		vLocation.X += (float)Index * StainaNibblitWidth;
		vLocation.X += StainaNibblitWidth * 0.5f;
		DrawRect = new Rectangle(195, 58, 4, 7);
		scale = 2.857143f;
		SetAllColours(1f, 1f, 1f);
		SetDrawOriginToCentre();
		DrawRect = new Rectangle(189, 58, 5, 10);
		SetDrawOriginToCentre();
		scale = 2f;
		if (!IsActive)
		{
			DrawRect.Y += 11;
			SetAllColours(0.4f, 0.4f, 0.4f);
			SetAlpha(0.1f);
		}
		IsBonus = false;
		IsOverCap = false;
	}

	public void SetForBonus()
	{
		IsBonus = true;
	}

	public void SetForOverCap()
	{
		IsOverCap = true;
		SetAllColours(0.5f, 0.5f, 1f);
	}

	public void SetToZeroStamina()
	{
		IsFullyEmpty = true;
		SetAllColours(ColourData.DarkRed);
	}

	public void UpdateStaminaFilling(float DeltaTime)
	{
		if (IsBonus)
		{
			AlphaCycle(0.1f, 1f, 0.6f);
			UpdateColours(DeltaTime);
		}
		if (IsOverCap)
		{
			AlphaCycle(0.5f, 1f, 0.7f);
			UpdateColours(DeltaTime);
		}
		if (!IsFullyEmpty)
		{
		}
	}

	public void DrawStaminaFilling(SpriteBatch pointspritebatch, Vector2 Offset, float AlphaMultiplier)
	{
		if (!IsBonus && !IsOverCap)
		{
			fAlpha = AlphaMultiplier;
		}
		Draw(pointspritebatch, AssetContainer.UISheet, Offset);
	}
}
