using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Adverrtising;
using TinyNiceVikings.Annalytics.gpgs;
using TinyNiceVikings.Network;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen;
using TinyNiceVikings.TownMenu.Options.owls;
using TinyNiceVikings.TownMenu.World;
using TinyNiceVikings.VikingCharacters.CharacterManager.Hero;
using TinyNiceVikings.VikingCharacters.CharacterManager.ShopKeepers;

namespace TinyNiceVikings.TownMenu.Options;

internal class OptionsManager
{
	internal static bool IsInSubMenu;

	private OwlManager owlmanager;

	private OptionsLady optionslady;

	private OwlButtonType MenuMode;

	private SubScreenManager subscreenmanager;

	private bool TransitioningToAdverts;

	internal static bool ForceActivateTunnelOfTume = false;

	internal static OptionsManager Current { get; private set; }

	internal OwlManager Owls => owlmanager;

	public OptionsManager(Player player)
	{
		Current = this;
		MenuMode = OwlButtonType.None;
		owlmanager = new OwlManager(player);
		optionslady = new OptionsLady(player);
		TransitioningToAdverts = false;
		IsInSubMenu = false;
		TownShopFocusManager.NotifyOptionsReady(player);
	}

	public void KillSpeech()
	{
		optionslady.KillSpeech();
	}

	public void UpdateOptionsManager(float DeltaTime, ref Player player, HeroManager heromanager, WorldManager_Menu worldmanager, PersistentNetworkManager persistentnetworkmanager)
	{
		bool allowButtonUpdates = true;
		bool flag = true;
		if (subscreenmanager != null && subscreenmanager.IsActive)
		{
			flag = false;
			allowButtonUpdates = false;
			bool StartedExit = false;
			if (subscreenmanager.UpdateSubScreenManager(DeltaTime, player.player.touchinput, out StartedExit, ref player, persistentnetworkmanager))
			{
				MenuMode = OwlButtonType.None;
				IsInSubMenu = false;
			}
			if (StartedExit)
			{
				owlmanager.FlyBackIn(player);
				optionslady.FlyBackDown();
			}
			player.inputmap.ConsumBackButton();
		}
		if (flag)
		{
			bool caveActivated = worldmanager.treelayermanager.caveoftime.CheckForTaps(player.player.touchinput) || TownShopFocusManager.ConsumeCaveRequest();
			if (caveActivated && !TransitioningToAdverts && !Game1.screenfade.FadeActive)
			{
				TransitioningToAdverts = true;
				Game1.screenfade.BeginFade(FadeToBlack: true);
				Game1.nextgamestate = GameState.AdvertisingSetUp;
				TunnelOfTimeManager.location = ADVERTLOCATION.LootCave;
			}
		}
		OwlButtonType owlButtonType = owlmanager.UpdateOwlManager(DeltaTime, player.player.touchinput, allowButtonUpdates, player);
		bool hasFocusedOwlRequest = TownShopFocusManager.ConsumeOwlRequest(out OwlButtonType focusedOwl);
		if (owlButtonType == OwlButtonType.None && hasFocusedOwlRequest && OwlButton.IsSelectableType(focusedOwl, player))
		{
			owlButtonType = focusedOwl;
		}
		if (ForceActivateTunnelOfTume)
		{
			owlButtonType = OwlButtonType.None;
		}
		if (TownShortcut_OverrideManager.ForceToFaceBook)
		{
			owlButtonType = OwlButtonType.Pixona;
			TownShortcut_OverrideManager.ForceToFaceBook = false;
		}
		if (owlButtonType != OwlButtonType.None)
		{
			subscreenmanager = new SubScreenManager(owlButtonType, player);
			IsInSubMenu = true;
			owlmanager.FlyOff();
			if (owlButtonType == OwlButtonType.Support)
			{
				optionslady.FlyIntoSky(owlButtonType);
			}
		}
		optionslady.UpdateOptionsLady(DeltaTime, player);
	}

	public void DrawOptionsManager(SpriteBatch pointspritebatch)
	{
		owlmanager.DrawOwlManager(pointspritebatch);
		optionslady.DrawOptionsLady(pointspritebatch);
		if (subscreenmanager != null && subscreenmanager.IsActive)
		{
			subscreenmanager.DrawSubScreenManager(pointspritebatch);
		}
	}
}
