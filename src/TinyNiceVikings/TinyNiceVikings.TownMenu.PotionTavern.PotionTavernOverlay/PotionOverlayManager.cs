using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu.PotionTavern.PetUI;
using TinyNiceVikings.VikingCharacters.CharacterManager.Hero;
using TinyNiceVikings.VikingCharacters.VillagePeople.BarLady;

namespace TinyNiceVikings.TownMenu.PotionTavern.PotionTavernOverlay;

internal class PotionOverlayManager
{
	private LerpHandler_Float lerper;

	private Vector2 Offset;

	private PotionTavernFrame tavernframe;

	private PotionTavernDecoBits potiontaverndecobits;

	private bool Exiting;

	private List<PotionTavernPotionUI> potionUIframe;

	private PetFrameManager petframmanager;

	public PotionOverlayManager(Player player, HeroManager heromanager, BarLady barlady)
	{
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, 1024f, 0f, 3f);
		Offset = new Vector2(lerper.Value, 0f);
		Exiting = false;
		tavernframe = new PotionTavernFrame();
		potiontaverndecobits = new PotionTavernDecoBits();
		barlady.EnterShop();
		heromanager.EnterShop();
		petframmanager = new PetFrameManager(player);
	}

	public bool UpdatePotionOverlayManager(float DeltaTime, Player player)
	{
		bool result = false;
		if (player.player.touchinput.MultiTouchTapArray[0].X > 0f)
		{
		}
		lerper.UpdateLerpHandler(DeltaTime);
		Offset = new Vector2(lerper.Value, 0f);
		tavernframe.UpdateTavernFrame(DeltaTime, player, Offset);
		potiontaverndecobits.UpdatePotionTavernDecoBits(DeltaTime);
		petframmanager.UpdatePetFrameManager(player, DeltaTime, Offset, out var _);
		if (Offset.X == 0f && (player.player.touchinput.ReleaseTapArray[0].X >= 0f || player.inputmap.BackTapped) && !Exiting)
		{
			Exiting = true;
			lerper.SetLerp(SetStartingSize: false, 0f, 2000f, 3f, ForceResetSpeed: true);
			player.player.touchinput.CancelNextTapRelease = true;
			player.inputmap.ConsumBackButton();
			player.SaveThisPlayer();
		}
		if (Exiting && lerper.Value > 1024f)
		{
			result = true;
		}
		return result;
	}

	public void DrawPotionOverlayManager(SpriteBatch pointspritebatch)
	{
		tavernframe.DrawTavernFrame(pointspritebatch, Offset);
		potiontaverndecobits.DrawPotionTavernDecoBits(pointspritebatch, Offset);
		petframmanager.DrawPetFrameManager(pointspritebatch, Offset);
	}
}
