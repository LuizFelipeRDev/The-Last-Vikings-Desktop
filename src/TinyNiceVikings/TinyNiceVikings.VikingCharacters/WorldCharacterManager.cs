using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.VikingCharacters.CharacterManager.Hero;

namespace TinyNiceVikings.VikingCharacters;

internal class WorldCharacterManager
{
	public HeroManager heromanager;

	internal static MenuState previousLocation;

	public WorldCharacterManager(Player player)
	{
		heromanager = new HeroManager(player);
		previousLocation = MenuState.CampFire;
		SetNewLocation(MenuState.CampFire, player);
		if (menuStateManager.lastmenustate == MenuState.PierSetUp || menuStateManager.lastmenustate == MenuState.Mercenaries)
		{
			previousLocation = MenuState.Pier;
			SetNewLocation(MenuState.Pier, player);
			heromanager.herocharacter.vLocation = heromanager.herocharacter.TargetLocation;
		}
	}

	public void SetNewLocation(MenuState newlocation, Player player)
	{
		heromanager.SetNewLocation(previousLocation, newlocation, player);
		previousLocation = newlocation;
		if (previousLocation == MenuState.PierAfterReturnFromBattle_UsedForSettingHeroLocationOnly)
		{
			previousLocation = MenuState.Pier;
		}
	}

	public void UpdateWorldCharacterManager(float DeltaTime, Player player)
	{
		heromanager.UpdateHeroManager(DeltaTime, player);
	}

	public void DrawWorldCharacterManager(SpriteBatch pointspritebatch)
	{
		heromanager.DrawHeroManager(pointspritebatch);
	}
}
