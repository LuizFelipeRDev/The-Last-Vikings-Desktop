using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.TownMenu.Recruitment.Heroes.HeroButtons;
using TinyNiceVikings.TownMenu.Recruitment.Heroes.HeroDetailView.HeroTextBits;
using TinyNiceVikings.TutorialSystem.TownMenuTutorial;

namespace TinyNiceVikings.TownMenu.Recruitment.Heroes.HeroDetailView;

internal class HeroTextManager
{
	private HeroName heroname;

	private HeroTextDescription herodescription;

	internal static float TopOfTextPosition;

	private HeroSpecials herospecials;

	private float BaseY;

	public HeroWeaponDragController herotextdragcontroller;

	private float FullHeightOfBox;

	public HeroTextManager(HEROTYPE herotype, Player player, float _FullHeightOfBox, Vector2 _TopLeft, Vector2 _SizeOfZone)
	{
		FullHeightOfBox = _FullHeightOfBox;
		BaseY = Sengine.ReferenceScreenRes.Y - SceneData.FloorHeight * SceneData.PixelScale;
		SelectNewHero(herotype, player, 0f);
		if (TopOfTextPosition == 0f)
		{
			SetTopPosition();
		}
	}

	internal static void SetTopPosition()
	{
		TopOfTextPosition = Sengine.ReferenceScreenRes.Y - SceneData.FloorHeight * SceneData.PixelScale - 400f * Sengine.ScreenRatioUpwardsMultiplier.Y;
	}

	public void SelectNewHero(HEROTYPE herotype, Player player, float ExtraFromButtonsForDetailView)
	{
		heroname = new HeroName(herotype, player, BaseY + ExtraFromButtonsForDetailView);
		herospecials = new HeroSpecials(herotype, player, BaseY + heroname.Height + ExtraFromButtonsForDetailView);
		herodescription = new HeroTextDescription(herotype, player, BaseY + herospecials.Height + heroname.Height + ExtraFromButtonsForDetailView);
		float y = heroname.GetHeight().Y;
		y += herospecials.GetHeight().Y;
		y += herodescription.GetHeight().Y;
		y += 300f * Sengine.ScreenRatioUpwardsMultiplier.Y;
		herotextdragcontroller = new HeroWeaponDragController(FullHeightOfBox, y + HeroSelectButtonManager.ExtraYForText, new Vector2(0f, 200f), new Vector2(200f, 700f), 0f, IncludeWeirdCalc: false);
	}

	public void UpdateHeroTextManager(float DeltaTIme, Player player, Vector2 Offset)
	{
		heroname.UpdateHeroNames(DeltaTIme);
		herodescription.UpdateHeroTextDescription(DeltaTIme);
		herospecials.UpdateHeroSpecials(DeltaTIme);
		if (TownTutorialManager.activetowntutorial != ActiveTownTutorial.EquipHero_Seqyn_SeaBattle)
		{
			herotextdragcontroller.UpdateHeroWeaponDragController(player.player.touchinput, Vector2.Zero);
		}
	}

	public void DrawHeroTextManager(SpriteBatch pointspritebatch, Vector2 Offset, Vector2 ExtraHeightOffset)
	{
		heroname.DrawHeroName(Offset, pointspritebatch, herotextdragcontroller.CurrentOffset, ExtraHeightOffset);
		Offset += heroname.GetHeight();
		herospecials.DrawHeroSpecials(Offset + ExtraHeightOffset + herotextdragcontroller.CurrentOffset, pointspritebatch);
		Offset += herospecials.GetHeight();
		herodescription.DrawHeroTextDescription(Offset + ExtraHeightOffset + herotextdragcontroller.CurrentOffset, pointspritebatch);
	}
}
