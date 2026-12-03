using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.HeroInfo;

namespace TinyNiceVikings.Game.PlayerProjectileSystem.Criticals;

internal class CritcalDisplayEntry : GameObject
{
	private string Text;

	private string SecondLineText;

	private float Offset;

	private float Timer;

	private float StopTimer;

	private Vector2 WorldPosition;

	private Vector2 DrawPosition;

	private float Speed;

	private bool UsingSecondString;

	private Vector2 FirstLineOffset;

	private Vector3 CLRCycle;

	public CritcalDisplayEntry()
	{
		bActive = false;
		scale = 2.5f;
	}

	public void Spawn(Vector2 Location, int Damage, CriticalType criticaltype)
	{
		bActive = true;
		Speed = Game1.Rnd.Next(1000, 1300);
		Speed *= 0.5f;
		UsingSecondString = true;
		Timer = 0.35f;
		StopTimer = 0.14f;
		switch (criticaltype)
		{
		case CriticalType.NoCritical:
			Text = Damage.ToString() ?? "";
			CLRCycle = new Vector3(0.9f, 0.1f, 0.1f);
			SetAllColours(0.9f, 0.1f, 0.1f);
			UsingSecondString = false;
			break;
		case CriticalType.MediumCritical:
			Text = Damage.ToString() ?? "";
			SecondLineText = "CRITICAL";
			SetAllColours(0.9f, 0.5f, 0.2f);
			CLRCycle = new Vector3(0.9f, 0.5f, 0.2f);
			break;
		case CriticalType.GreatCritical:
			Text = Damage.ToString() ?? "";
			SecondLineText = "CRITICAL+";
			scale = 2.7f;
			SetAllColours(0.6f, 0.7f, 0.2f);
			CLRCycle = new Vector3(0.6f, 0.7f, 0.2f);
			break;
		case CriticalType.PerfectCritical:
			Text = Damage.ToString() ?? "";
			SecondLineText = "CRITICAL++";
			scale = 3f;
			SetAllColours(0.6f, 1f, 0.3f);
			CLRCycle = new Vector3(0.6f, 1f, 0.3f);
			break;
		case CriticalType.HeroSpecial_MassiveDamage:
			Text = Damage.ToString() ?? "";
			SecondLineText = "MASSIVE DMG!";
			scale = 3f;
			SetAllColours(ColourData.HeroSpecialPurpleTextColour.X, ColourData.HeroSpecialPurpleTextColour.Y, ColourData.HeroSpecialPurpleTextColour.Z);
			CLRCycle = new Vector3(0.8f, 0.5f, 1f);
			Timer = 0.9f;
			HeroActiveSpecialsData.DrawMassiveDmg = true;
			break;
		case CriticalType.VehicleMultipler:
			Text = Damage.ToString() ?? "";
			SecondLineText = "EXTRA DMG!";
			scale = 3f;
			SetAllColours(ColourData.HeroSpecialPurpleTextColour.X, ColourData.HeroSpecialPurpleTextColour.Y, ColourData.HeroSpecialPurpleTextColour.Z);
			CLRCycle = new Vector3(0.8f, 0.5f, 1f);
			Timer = 0.9f;
			HeroActiveSpecialsData.DrawMassiveDmg = true;
			break;
		case CriticalType.Miss:
			Text = Damage.ToString() ?? "";
			SecondLineText = "MISS";
			scale = 3f;
			SetAllColours(0.5f, 0.5f, 0.5f);
			break;
		}
		SetAlpha(AlphaTargetOnly: false, 0f, 1f, 1f);
		vLocation = Vector2.Zero;
		FirstLineOffset = Vector2.Zero;
		WorldPosition = Location;
		Vector2 vector = SpringFontUtil.MeasureString(Text, AssetContainer.PixelFont);
		vLocation.X -= vector.X * scale * 0.5f;
		DrawPosition = RenderMath.TranslateWorldSpaceToScreenSpace(WorldPosition);
		if (UsingSecondString)
		{
			FirstLineOffset.X += vLocation.X;
			FirstLineOffset.X -= SpringFontUtil.MeasureString(SecondLineText, AssetContainer.PixelFont).X * 2.5f * 0.5f;
			FirstLineOffset.Y += -30f * Sengine.ScreenRatioUpwardsMultiplier.Y;
		}
	}

	public void UpdateCritcalDisplayEntry(float DeltaTime)
	{
		if (!bActive)
		{
			return;
		}
		if (StopTimer > 0f)
		{
			StopTimer -= DeltaTime;
			vLocation.Y -= DeltaTime * Speed * 0.5f;
			FirstLineOffset.Y -= DeltaTime * Speed * 0.5f;
		}
		if (Timer > 0f)
		{
			Timer -= DeltaTime;
			if (Timer <= 0f)
			{
				SetAlpha(AlphaTargetOnly: true, 0.2f, 1f, 0f);
			}
		}
		else if (fAlpha == 0f)
		{
			bActive = false;
			HeroActiveSpecialsData.DrawMassiveDmg = false;
		}
		if (HeroActiveSpecialsData.DrawMassiveDmg)
		{
			ColourCycle(0.3f, CLRCycle.X, CLRCycle.Y, CLRCycle.Z, ColourData.HeroSpecialPurpleTextColour.X, ColourData.HeroSpecialPurpleTextColour.Y, ColourData.HeroSpecialPurpleTextColour.Z);
		}
		UpdateColours(DeltaTime);
	}

	public void DrawCritcalDisplayEntry(SpriteBatch pointspritebatch)
	{
		if (bActive)
		{
			TextFunctions.DrawTextWithDropShadow(Text, scale, DrawPosition + vLocation, GetColour(), fAlpha, AssetContainer.OutlinedFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
			if (UsingSecondString)
			{
				TextFunctions.DrawTextWithDropShadow(SecondLineText, 2.5f, DrawPosition + FirstLineOffset, GetColour(), fAlpha, AssetContainer.OutlinedFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
			}
		}
	}
}
