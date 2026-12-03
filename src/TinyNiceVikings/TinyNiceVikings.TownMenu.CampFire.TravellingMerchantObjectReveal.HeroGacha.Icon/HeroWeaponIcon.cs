using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.TownMenu.Recruitment.Heroes.HeroIcons;

namespace TinyNiceVikings.TownMenu.CampFire.TravellingMerchantObjectReveal.HeroGacha.Icon;

internal class HeroWeaponIcon : GameObject
{
	private HeroVersion heroicon;

	private static bool ExUpdated;

	private static Exc ex;

	public Vector2 Location;

	public bool IsHero;

	public HEROTYPE herotype;

	public int Rank;

	private GameObject Highlight;

	private bool isShowingHighlight;

	private bool Ex;

	private HeroSelectedStatus heroselectedstatus;

	public HeroWeaponIcon(bool _IsHero, HEROTYPE _herotype, int _Rank, bool _Ex)
	{
		Ex = _Ex;
		isShowingHighlight = false;
		Highlight = new GameObject();
		Highlight.DrawRect = Game1.WHitePixelRect;
		Highlight.scale = 110f;
		Highlight.SetAllColours(ColourData.MainGreen);
		Highlight.SetDrawOriginToCentre();
		Rank = _Rank;
		if (ex == null)
		{
			ex = new Exc();
		}
		herotype = _herotype;
		IsHero = _IsHero;
		heroicon = new HeroVersion(herotype, Rank, Ex);
	}

	public void GachaCompleteResetAlpha()
	{
		isShowingHighlight = false;
	}

	public void SetActive(bool IsFinal)
	{
		isShowingHighlight = true;
		if (!IsFinal)
		{
			SetAlpha(AlphaTargetOnly: false, 0.09f, 1f, 0f);
		}
		else
		{
			SetAlpha(1f);
		}
	}

	public void UpdateDuringRoll(float DeltaTime)
	{
		if (isShowingHighlight)
		{
			UpdateColours(DeltaTime);
			if (fAlpha == 0f)
			{
				isShowingHighlight = false;
			}
		}
		Highlight.SetDrawOriginToCentre();
	}

	public bool UpdateHeroWeaponIcon(float DeltaTime, Player player, Vector2 Offset)
	{
		bool result = false;
		if (!ExUpdated)
		{
			ExUpdated = true;
			ex.UpdateExc(DeltaTime);
		}
		if (Offset.X == 0f && player.player.touchinput.MultiTouchTapArray[0].X >= 0f)
		{
			result = MathStuff.CheckPointCollision(CollisionFromCentre: true, vLocation, 1f, 100f, 100f, player.player.touchinput.MultiTouchTapArray[0]);
		}
		return result;
	}

	public void DrawHeroWeaponIcon(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		if (isShowingHighlight)
		{
			Highlight.Draw(pointspritebatch, AssetContainer.SpriteSheet, Offset + vLocation);
		}
		ExUpdated = false;
		heroicon.DrawHeroVersion(vLocation + Offset, pointspritebatch);
		if (Ex)
		{
			ex.DreawExc(pointspritebatch, Offset + vLocation);
		}
		heroicon.PostDrawHeroVersion(vLocation + Offset, pointspritebatch);
		if (isShowingHighlight)
		{
			Highlight.Draw(pointspritebatch, AssetContainer.SpriteSheet, Offset + vLocation, Highlight.scale, 0f, DrawInToRectangle: true, Highlight.DrawRect, Highlight.fAlpha * 0.25f, Highlight.GetColour());
		}
	}
}
