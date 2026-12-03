using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Game.World.Data;
using TinyNiceVikings.Gashapon.HeroGacha;
using TinyNiceVikings.HeroInfo;

namespace TinyNiceVikings.BeachBattle.HeroFinding;

internal class HeroFindingManager
{
	public bool WillShowNewHero;

	public HEROTYPE herotype;

	public bool RevealIsActive;

	private RevealMessageManager revealmessagehandler;

	private HeroPortrait heroportrait;

	private bool DrawHero;

	public NewHero_PixelCharactermanager newheropixelcharacter;

	private bool IsHeroStone;

	private int HEroStones;

	internal static bool PlayerFoundNewHero;

	public HeroFindingManager(TownName townname, Player player, int Wave)
	{
		PlayerFoundNewHero = false;
		WillShowNewHero = false;
		DrawHero = false;
		herotype = heroGachaCalculator.GetTypeOfHeroForThisBeach(townname, player, Wave, out IsHeroStone, out HEroStones);
		if (herotype != HEROTYPE.None)
		{
			PlayerFoundNewHero = true;
			WillShowNewHero = true;
			revealmessagehandler = new RevealMessageManager(herotype, player);
			heroportrait = new HeroPortrait(player, herotype);
			newheropixelcharacter = new NewHero_PixelCharactermanager(herotype);
		}
	}

	public bool UpdateHeroFindingManager(float DeltaTIme, Player player)
	{
		bool result = false;
		if (!RevealIsActive)
		{
			player.herostatusinfo.NewHeroFound(herotype, player);
			DrawHero = true;
			BeachBattleCameraManager.ZoomInToShowNewHero();
			newheropixelcharacter.ActivateNewHeroPixelCharacter();
		}
		RevealIsActive = true;
		bool ExitWasInitiated;
		bool flag = revealmessagehandler.UpdateRevealMessageManager(DeltaTIme, player, out ExitWasInitiated);
		if (ExitWasInitiated)
		{
			newheropixelcharacter.RunAndJumpOnBoat();
		}
		heroportrait.UpdateHeroPortrait(DeltaTIme, ExitWasInitiated);
		if (flag)
		{
			BeachBattleCameraManager.ZoomOutFromShowingNewHero();
			result = true;
			RevealIsActive = false;
		}
		return result;
	}

	public void DrawHeroFindingManager(SpriteBatch pointspritebatch, Vector2 boatPosition)
	{
		if (DrawHero)
		{
			newheropixelcharacter.DrawNewHero_PixelCharactermanager(pointspritebatch, boatPosition);
		}
		if (RevealIsActive)
		{
			revealmessagehandler.DrawRevealMessageManager(pointspritebatch, -170f);
		}
	}
}
