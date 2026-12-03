using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu.Recruitment.Heroes.HeroButtons;
using TinyNiceVikings.TownMenu.TextBoxBuutons;

namespace TinyNiceVikings.TownMenu.Recruitment.Heroes.HeroIcons;

internal class TutorialPointers
{
	private float Jesus_TheIsTheWorstCodeIEverWrote_PlaceHolderDeltaTime;

	private Vector2 IconLocation;

	private TapReminder tapbutton;

	private bool DrawingForHero;

	public TutorialPointers()
	{
		tapbutton = new TapReminder(_IsHold: false, _IsSideWays: true);
		DrawingForHero = true;
	}

	public void UpdateTutorialPointers(HeroIconManager heroiconmanager, float DeltaTime)
	{
		Jesus_TheIsTheWorstCodeIEverWrote_PlaceHolderDeltaTime = DeltaTime;
		if (!heroiconmanager.heroicons[1].iconframe.Selected)
		{
			DrawingForHero = true;
			IconLocation = heroiconmanager.heroicons[1].vLocation;
			IconLocation.X += 90f;
			IconLocation.Y += 10f * Sengine.ScreenRatioUpwardsMultiplier.Y;
		}
		else
		{
			DrawingForHero = false;
		}
	}

	public void DrawTutorialPointerOnSewyn(SpriteBatch pointspritebatch, Vector2 ParentFramePosition, Vector2 SubFrameOffset, bool BostDraw)
	{
		if (DrawingForHero && !BostDraw)
		{
			tapbutton.UpdateSCreenSpaceTapReminder(Jesus_TheIsTheWorstCodeIEverWrote_PlaceHolderDeltaTime, ParentFramePosition + IconLocation);
			tapbutton.DrawTapReminder(pointspritebatch);
		}
		else if (BostDraw && !DrawingForHero)
		{
			IconLocation = HeroSelectButtonManager.LocationForrSelectButton;
			IconLocation.Y += 20f;
			IconLocation.X += 80f;
			tapbutton.UpdateSCreenSpaceTapReminder(Jesus_TheIsTheWorstCodeIEverWrote_PlaceHolderDeltaTime, IconLocation);
			tapbutton.DrawTapReminder(pointspritebatch);
		}
	}
}
