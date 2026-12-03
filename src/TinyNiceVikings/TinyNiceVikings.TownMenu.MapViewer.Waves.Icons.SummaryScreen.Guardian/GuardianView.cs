using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.Game.Colossus;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.TownMenu.MapViewer.Waves.Icons.SummaryScreen.Generic;
using TinyNiceVikings.TownMenu.RoutePicker;

namespace TinyNiceVikings.TownMenu.MapViewer.Waves.Icons.SummaryScreen.Guardian;

internal class GuardianView
{
	private DescriptionLB description;

	private GameObject Guardian;

	private UITextButton EngageGuardianButton;

	private bool started;

	public GuardianView(Player player, int Level, int Wave)
	{
		started = false;
		bool flag = false;
		if (player.trophy_andworldprogress.trophiesandprogress_FullWave.Count > Wave)
		{
			for (int i = 0; i < Level; i++)
			{
				if (i < player.trophy_andworldprogress.trophiesandprogress_FullWave[Wave].relicstatuses.Length && player.trophy_andworldprogress.trophiesandprogress_FullWave[Wave].relicstatuses[i].ThisTownStatus == TOWNSTATUS.NeverTaken)
				{
					flag = true;
				}
			}
		}
		string text = Localization.GetText(2093);
		if (!flag)
		{
			text = Localization.GetText(2094);
			EngageGuardianButton = new UITextButton(Localization.GetText(2095));
			EngageGuardianButton.vLocation = new Vector2(250f, 500f);
		}
		description = new DescriptionLB(text);
		Guardian = new GameObject();
		Guardian.DrawRect = ColosusMonster.GuardianRect;
		Guardian.scale = 1.5f;
		Guardian.vLocation = new Vector2(0f, 600f);
		Guardian.SetDrawOriginToCentre();
		Guardian.DrawOrigin.Y = Guardian.DrawRect.Height;
	}

	public bool UpdateGuardianView(float DeltaTime, Vector2 Offset, Player player)
	{
		bool result = false;
		bool flag = false;
		description.UpdateDescription(DeltaTime);
		if (EngageGuardianButton != null)
		{
			flag = EngageGuardianButton.IsClickedTapArray(player.player.touchinput, Offset, 5f, 10f);
		}
		if (flag && !started)
		{
			started = true;
			int indexForTown = RouteSelectionManager.GetIndexForTown();
			RouteSelectionManager.SetIndexForTown(indexForTown - 1);
			RouteSelectionManager.IsGuardianSpecialStarrt = true;
			result = true;
		}
		return result;
	}

	public void DrawGuardianView(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		description.DrawDescription(pointspritebatch, Offset + new Vector2(0f, -100f));
		if (EngageGuardianButton != null)
		{
			EngageGuardianButton.DrawButton(pointspritebatch, Offset);
		}
		Guardian.Draw(pointspritebatch, AssetContainer.CreepSheet, Offset, Guardian.scale * Sengine.UltraWideSreenDownardsMultiplier, Guardian.fAlpha);
	}
}
