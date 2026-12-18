using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.Pets.InGame;
using TinyNiceVikings.TownMenu.PotionTavern.PetUI.InfoTab;
using TinyNiceVikings.TownMenu.PotionTavern.PetUI.PIcon;

namespace TinyNiceVikings.TownMenu.PotionTavern.PetUI;

internal class PetFrameManager
{
	private petIconGrid peticongrid;

	private PDInfoTabManager petinfotab;

	private readonly List<KeyboardFocusTarget> focusTargets = new List<KeyboardFocusTarget>();

	public PetFrameManager(Player player)
	{
		peticongrid = new petIconGrid(player);
		petinfotab = new PDInfoTabManager(player);
	}

	public void UpdatePetFrameManager(Player player, float DeltaTime, Vector2 Offset, out bool PetWasTapped)
	{
		PetWasTapped = false;
		focusTargets.Clear();
		if (Offset == Vector2.Zero)
		{
			peticongrid.AddKeyboardFocusTargets(focusTargets);
			petinfotab.AddKeyboardFocusTargets(Offset, focusTargets);
		}
		KeyboardFocusManager.UpdatePanel("PotionTavern", player, focusTargets);
		bool somethinghasbeentapped;
		PETTYPE pettype = peticongrid.UpdatepetIconGrid(DeltaTime, player, Offset, out somethinghasbeentapped);
		if (somethinghasbeentapped)
		{
			PetWasTapped = true;
			petinfotab.NewPetSelected(player, pettype);
		}
		bool flag = petinfotab.UpdatePDInfoTabManager(player, DeltaTime, Offset);
		peticongrid.ResetTicks(player);
	}

	public void DrawPetFrameManager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		peticongrid.DrawpetIconGrid(pointspritebatch, Offset);
		petinfotab.DrawPDInfoTabManager(pointspritebatch, Offset);
	}
}
