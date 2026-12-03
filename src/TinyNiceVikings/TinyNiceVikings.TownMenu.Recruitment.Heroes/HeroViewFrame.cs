using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Input;
using TinyNiceVikings.TownMenu.Recruitment.WeaponsAssignment.WeaponsRack;

namespace TinyNiceVikings.TownMenu.Recruitment.Heroes;

internal class HeroViewFrame : GameObject
{
	private bool IsForWeaponsRack;

	private BrownHoleFiller brownhole;

	private GameObject DisplayIcon;

	private GameObject BaseBar;

	private int FullHEight;

	public HeroViewFrame(float ParentScale, bool _IsForWeaponsRack = false)
	{
		DrawRect = new Rectangle(0, 0, 213, 30);
		scale = ParentScale;
		BaseBar = new GameObject();
		BaseBar.DrawRect = new Rectangle(0, 18, 213, 102);
		FullHEight = 120;
		brownhole = new BrownHoleFiller(ParentScale);
		DisplayIcon = new GameObject();
		DisplayIcon.DrawRect = new Rectangle(323, 32, 59, 59);
		float num = 30f;
		DisplayIcon.vLocation.Y += 148f - num;
		DisplayIcon.vLocation.Y *= Sengine.ScreenRatioUpwardsMultiplier.Y;
		DisplayIcon.vLocation.Y += num;
		DisplayIcon.scale = 1f;
		IsForWeaponsRack = _IsForWeaponsRack;
		if (IsForWeaponsRack)
		{
			DrawRect = new Rectangle(811, 389, 213, 25);
			DisplayIcon.vLocation.Y = 0f;
			FullHEight = 121;
			DisplayIcon.DrawRect = new Rectangle(400, 60, 68, 59);
			BaseBar = new GameObject();
			BaseBar.DrawRect = new Rectangle(811, 407, 213, 103);
		}
	}

	public bool UpdateHeroViewFrame(TouchInput touchinput, Vector2 Offset, bool CheckDrag = false)
	{
		bool result = false;
		if (CheckDrag && touchinput.DragActive && touchinput.DragVector.Length() > 10f && MathStuff.CheckPointCollision(CollisionFromCentre: false, vLocation + Offset, scale, DrawRect.Width, (float)FullHEight * Sengine.ScreenRatioUpwardsMultiplier.Y * Sengine.UltraWideSreenDownardsMultiplier, touchinput.TouchStartLocation))
		{
			result = true;
		}
		if (touchinput.ReleaseTapArray[0].X >= 0f && MathStuff.CheckPointCollision(CollisionFromCentre: false, vLocation + Offset, scale, DrawRect.Width, (float)FullHEight * Sengine.ScreenRatioUpwardsMultiplier.Y * Sengine.UltraWideSreenDownardsMultiplier, touchinput.ReleaseTapArray[0]))
		{
			result = true;
		}
		return result;
	}

	public void PreDrawHeroViewFrame(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		brownhole.DrawBrownHoleFiller(pointspritebatch, Offset + vLocation);
	}

	public void DrawHeroViewFrame(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		if (IsForWeaponsRack)
		{
			fAlpha = 1f;
			Draw(pointspritebatch, AssetContainer.UISheet, Offset, new Vector2(scale, scale * Sengine.ScreenRatioUpwardsMultiplier.Y));
			BaseBar.vLocation = vLocation + new Vector2(0f, 18f * scale * Sengine.ScreenRatioUpwardsMultiplier.Y);
			BaseBar.Draw(pointspritebatch, AssetContainer.UISheet, Offset, new Vector2(scale, scale * Sengine.ScreenRatioUpwardsMultiplier.Y * Sengine.UltraWideSreenDownardsMultiplier));
			DisplayIcon.Draw(pointspritebatch, AssetContainer.UISheetTwo, Offset);
		}
		else
		{
			Draw(pointspritebatch, AssetContainer.UISheetTwo, Offset);
			BaseBar.vLocation = vLocation + new Vector2(0f, 18f * scale * Sengine.ScreenRatioUpwardsMultiplier.Y);
			BaseBar.Draw(pointspritebatch, AssetContainer.UISheetTwo, Offset, new Vector2(scale, scale * Sengine.ScreenRatioUpwardsMultiplier.Y * Sengine.UltraWideSreenDownardsMultiplier));
			DisplayIcon.Draw(pointspritebatch, AssetContainer.UISheetTwo, new Vector2(Offset.X, vLocation.Y + Offset.Y));
		}
	}
}
