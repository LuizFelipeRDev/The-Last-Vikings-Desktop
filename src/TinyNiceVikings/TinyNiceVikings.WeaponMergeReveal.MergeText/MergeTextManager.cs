using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.PremiumCurrency;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings.WeaponMergeReveal.MergeText;

internal class MergeTextManager
{
	private string S1;

	private string S2;

	private Color S1CLR;

	private StatChangeDisplay statchangedisplay;

	public MergeTextManager(Player player)
	{
		int weaponRef = (int)LayoutSharedData.weaponRef;
		statchangedisplay = new StatChangeDisplay((Weapon)weaponRef, player, WeaponMergeRevealManager.WeaponMergeWasSuccess, player.inventory.weaponsInventory.WeaponInventoryStatus[weaponRef].CurrentUpgradeLevel);
		if (WeaponMergeRevealManager.WeaponMergeWasSuccess)
		{
			S1 = Localization.GetText(1291);
			S1CLR = new Color(ColourData.GoldTextColour.X, ColourData.GoldTextColour.Y, ColourData.GoldTextColour.Z);
			string weaponName = WeaponData.GetWeaponName((Weapon)weaponRef);
			S2 = string.Format(Localization.GetText(2615), weaponName, player.inventory.weaponsInventory.WeaponInventoryStatus[weaponRef].CurrentUpgradeLevel);
		}
		else
		{
			S1 = Localization.GetText(2617);
			S1CLR = Color.Red;
			S2 = Localization.GetText(2618);
		}
	}

	public void UpdateMergeTextManager(Player player, float DeltaTime)
	{
		statchangedisplay.UpdateStatChangeDisplay(DeltaTime);
	}

	public void DrawMergeTextManager(SpriteBatch pointspritebatch)
	{
		TextFunctions.DrawJustifiedText(S1, 8f, new Vector2(512f, 100f), S1CLR, 1f, AssetContainer.PixelFont, pointspritebatch);
		TextFunctions.DrawJustifiedText(S2, 4f, new Vector2(512f, 250f), S1CLR, 1f, AssetContainer.PixelFont, pointspritebatch);
		statchangedisplay.DrawStatChangeDisplay(pointspritebatch);
	}
}
