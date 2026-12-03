using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Objects;

namespace TinyNiceVikings.TownMenu.Recruitment.WeaponsAssignment.WeaponsRack;

internal class NewWeaponFoundIcon
{
	private static GameObject NewIcon;

	private static bool HasUpdated;

	private static DualSinOscillator sinoscilator;

	private ICONTYPE icontype;

	private Rectangle DrawToThisrectangle;

	private Vector2 Position;

	public NewWeaponFoundIcon(ICONTYPE icontype)
	{
		if (NewIcon == null)
		{
			NewIcon = new GameObject();
			NewIcon.DrawRect = Game1.WHitePixelRect;
			NewIcon.SetDrawOriginToCentre();
			NewIcon.scale = 2f;
			sinoscilator = new DualSinOscillator(1f, 1f, 0f, 5f);
		}
		switch (icontype)
		{
		case ICONTYPE.BrokenWeapon:
			DrawToThisrectangle = new Rectangle(969, 609, 23, 15);
			NewIcon.vLocation.X = -46f;
			NewIcon.vLocation.Y = -55f;
			Position = Vector2.Zero;
			break;
		case ICONTYPE.NewWeapon:
			DrawToThisrectangle = new Rectangle(987, 762, 30, 15);
			NewIcon.vLocation.X = -46f;
			NewIcon.vLocation.Y = -55f;
			Position = Vector2.Zero;
			break;
		case ICONTYPE.PlusOne:
			DrawToThisrectangle = new Rectangle(1011, 778, 13, 15);
			NewIcon.vLocation.X = -46f;
			NewIcon.vLocation.Y = -55f;
			Position = Vector2.Zero;
			break;
		case ICONTYPE.WeaponAboutTobreak:
			DrawToThisrectangle = new Rectangle(969, 609, 23, 15);
			Position = Vector2.Zero;
			NewIcon.vLocation.X = -46f;
			NewIcon.vLocation.Y = -55f;
			break;
		case ICONTYPE.WeaponCanBeUpgraded:
			DrawToThisrectangle = new Rectangle(939, 609, 29, 15);
			Position = Vector2.Zero;
			NewIcon.vLocation.X = -46f;
			NewIcon.vLocation.Y = -55f;
			break;
		case ICONTYPE.NewHero:
			DrawToThisrectangle = new Rectangle(987, 762, 30, 15);
			NewIcon.vLocation.X = -13f;
			NewIcon.vLocation.Y = -55f;
			Position = Vector2.Zero;
			break;
		case ICONTYPE.HeroIsReadyToLevelUp:
			DrawToThisrectangle = new Rectangle(912, 609, 26, 15);
			NewIcon.vLocation.X = -13f;
			NewIcon.vLocation.Y = -55f;
			Position = Vector2.Zero;
			break;
		case ICONTYPE.BuyBoat:
			DrawToThisrectangle = new Rectangle(993, 609, 30, 15);
			NewIcon.vLocation.X = -13f;
			NewIcon.vLocation.Y = -60f;
			Position = Vector2.Zero;
			break;
		case ICONTYPE.BuySeat:
			DrawToThisrectangle = new Rectangle(993, 609, 30, 15);
			NewIcon.vLocation.X = -13f;
			NewIcon.vLocation.Y = -60f;
			Position = Vector2.Zero;
			break;
		}
		NewIcon.DrawOrigin.X = 7.5f;
		HasUpdated = false;
	}

	public void UpdateNewWeaponFoundIcon(float DeltaTime)
	{
		if (!HasUpdated)
		{
			HasUpdated = true;
			sinoscilator.UpdateDualSinOscillator(DeltaTime);
			NewIcon.AlphaCycle(0.25f, 1f, 0.7f);
			NewIcon.UpdateColours(DeltaTime);
		}
	}

	public void DrawNewWeaponFoundIcon(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		HasUpdated = false;
		NewIcon.Draw(pointspritebatch, AssetContainer.UISheet, Offset + sinoscilator.CurrentOffset + NewIcon.vLocation * Sengine.ScreenRatioUpwardsMultiplier.Y, NewIcon.scale, 0f, DrawInToRectangle: true, DrawToThisrectangle, NewIcon.fAlpha, NewIcon.GetColour());
	}

	public void SpecialDrawNewWeaponFoundIcon(SpriteBatch pointspritebatch, Vector2 Offset, float Scale)
	{
		HasUpdated = false;
		NewIcon.Draw(pointspritebatch, AssetContainer.UISheet, Offset + sinoscilator.CurrentOffset + NewIcon.vLocation, Scale, 0f, DrawInToRectangle: true, DrawToThisrectangle, NewIcon.fAlpha, NewIcon.GetColour());
	}
}
