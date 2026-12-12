using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.TownMenu.HeadingsManager;
using TinyNiceVikings.TownMenu.PotionTavern.PotionTavernOverlay;
using TinyNiceVikings.TownMenu.ShortCuts;
using TinyNiceVikings.TownMenu.World;
using TinyNiceVikings.TutorialSystem;
using TinyNiceVikings.VikingCharacters.CharacterManager.Hero;
using TinyNiceVikings.VikingCharacters.VikingCharacters.CharacterManager.ShopKeepers;
using TinyNiceVikings.VikingCharacters.VillagePeople.BarLady;

namespace TinyNiceVikings.TownMenu.PotionTavern;

internal class PotionTavernManager
{
	internal static bool PlayerIsInPotionShop = false;

	private PotionOverlayManager potionoverlaymanager;

	public void UpdatePotionTavernManager(WorldManager_Menu worldmanager, Player player, float DeltaTime, HeroManager heromanager, BarLady barlady, RecruitGuy recruitguy)
	{
		bool flag = TownShopFocusManager.ConsumeRequest(TownShopKind.TownHubTavern);
		if (!PlayerIsInPotionShop && (worldmanager.treelayermanager.tavernhouse.CheckTavernForClicks(player) || (flag && worldmanager.treelayermanager.tavernhouse.CanOpen(player))))
		{
			ShortCutmanager.TappedPetSHop = true;
			ShortCutmanager.IsInShop = true;
			MenuPositionHandler.BlockMenuDrag = true;
			ScreenHeadingManager.ForceOffScreen = true;
			PlayerIsInPotionShop = true;
			potionoverlaymanager = new PotionOverlayManager(player, heromanager, barlady);
			ShortCutmanager.TappedPetSHop = false;
		}
		if (PlayerIsInPotionShop && potionoverlaymanager.UpdatePotionOverlayManager(DeltaTime, player))
		{
			ScreenHeadingManager.ForceOnScreen = true;
			ShortCutmanager.IsInShop = false;
			MenuPositionHandler.BlockMenuDrag = false;
			PlayerIsInPotionShop = false;
			barlady.ExitShop(player);
			recruitguy.ExitShop();
			heromanager.ExitShop();
			HintManager.ShowHintAbovePetShop = false;
		}
	}

	public void DrawPotionTavernManager(SpriteBatch pointspritebatch)
	{
		if (PlayerIsInPotionShop)
		{
			potionoverlaymanager.DrawPotionOverlayManager(pointspritebatch);
		}
	}
}
