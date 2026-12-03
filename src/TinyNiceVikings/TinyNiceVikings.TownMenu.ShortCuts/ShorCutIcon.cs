using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu.TextBoxBuutons;
using TinyNiceVikings.TutorialSystem.TownMenuTutorial;

namespace TinyNiceVikings.TownMenu.ShortCuts;

internal class ShorCutIcon : GameObject
{
	public SHORTCUT shortcuttype;

	private static TapReminder tapper;

	private Texture2D texturetouse;

	public ShorCutIcon(SHORTCUT shotycuttype, int XIndex)
	{
		shortcuttype = shotycuttype;
		DrawRect = ShortCutData.GetShortCutRect(shotycuttype, out texturetouse);
		SetDrawOriginToCentre();
		scale = 1f;
		vLocation = new Vector2((float)(DrawRect.Width + 6) * scale * (float)(XIndex + 1), 150f);
		if (shotycuttype != SHORTCUT.Nomad_Gift && shotycuttype != SHORTCUT.Nomad_IAP && shotycuttype != SHORTCUT.Nomad_MonsterBox && (TownTutorialManager.activetowntutorial == ActiveTownTutorial.EquipWeapon || TownTutorialManager.activetowntutorial == ActiveTownTutorial.EquipHero_Seqyn_SeaBattle) && tapper == null)
		{
			tapper = new TapReminder(_IsHold: false, _IsSideWays: true);
		}
	}

	public bool UpdateShorCutIcon(float DeltaTIme, Vector2 Offset, Player player)
	{
		bool result = false;
		if (player.player.touchinput.MultiTouchTapArray[0].X >= 0f)
		{
			result = MathStuff.CheckPointCollision(CollisionFromCentre: true, vLocation + Offset, scale, DrawRect.Width + 2, DrawRect.Height + 3, player.player.touchinput.MultiTouchTapArray[0]);
		}
		if ((TownTutorialManager.activetowntutorial == ActiveTownTutorial.EquipWeapon || TownTutorialManager.activetowntutorial == ActiveTownTutorial.EquipHero_Seqyn_SeaBattle) && tapper != null)
		{
			tapper.UpdateSCreenSpaceTapReminder(DeltaTIme, Offset + vLocation + new Vector2(60f, 20f));
		}
		return result;
	}

	public void DrawShorCutIcon(SpriteBatch pointsoritebatch, Vector2 Offset)
	{
		Draw(pointsoritebatch, texturetouse, Offset);
		if ((TownTutorialManager.activetowntutorial == ActiveTownTutorial.EquipWeapon || TownTutorialManager.activetowntutorial == ActiveTownTutorial.EquipHero_Seqyn_SeaBattle) && tapper != null && Offset.X == 0f)
		{
			tapper.DrawTapReminder(pointsoritebatch);
		}
	}
}
