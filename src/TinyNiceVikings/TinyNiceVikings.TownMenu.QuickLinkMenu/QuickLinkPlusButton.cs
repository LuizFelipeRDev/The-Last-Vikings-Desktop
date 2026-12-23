using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.PremiumCurrency;
using TinyNiceVikings.TownMenu.CampFire;
using TinyNiceVikings.TownMenu.LootVault.GhostBank;
using TinyNiceVikings.TownMenu.ShortCuts;

namespace TinyNiceVikings.TownMenu.QuickLinkMenu;

internal class QuickLinkPlusButton : GameObject
{
	private LerpHandler_Float lerper;

	private Vector2 Position;

	private static float OffScreenLoc = -100f;

	internal static bool BlockQuickLinks = false;

	public QuickLinkPlusButton()
	{
		DrawRect = new Rectangle(23, 430, 9, 9);
		SetDrawOriginToCentre();
		scale = 3f;
		SetAlpha(0.5f);
		vLocation = new Vector2(1000f, 24f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, -100f, 0f, 3f);
		Position = new Vector2(0f, lerper.Value);
	}

	public bool UpdateQuickLinkPlusButton(float DeltaTime, Player player, bool QuickLinkSubMenuIsActive)
	{
		bool result = false;
		if (menuStateManager.menustate != MenuState.Title)
		{
			lerper.UpdateLerpHandler(DeltaTime);
			Position = new Vector2(0f, lerper.Value);
			if (IsBlocked())
			{
				if (lerper.TargetValue != OffScreenLoc)
				{
					lerper.SetLerp(SetStartingSize: false, 0f, OffScreenLoc, 3f);
				}
			}
			else if (!QuickLinkSubMenuIsActive)
			{
				if (lerper.TargetValue != 0f)
				{
					lerper.SetLerp(SetStartingSize: false, 0f, 0f, 3f);
				}
				if (lerper.Value == 0f && player.player.touchinput.MultiTouchTapArray[0].X > 0f && MathStuff.CheckPointCollision(CollisionFromCentre: true, vLocation, scale * 3f, DrawRect.Width, DrawRect.Height, player.player.touchinput.MultiTouchTapArray[0]))
				{
					player.player.touchinput.MultiTouchTapArray[0] = new Vector2(-1000f, -1000f);
					result = true;
				}
			}
		}
		return result;
	}

	/// <summary>
	/// The Start button opens the same menu the + icon opens, so it is only
	/// allowed in the exact states where the + icon is on screen and tappable.
	/// </summary>
	internal bool CanOpenFromController => menuStateManager.menustate != MenuState.Title && !IsBlocked() && lerper.Value == 0f;

	private bool IsBlocked()
	{
		return (ShortCutmanager.IsInShop && !ShortCutmanager.IsInRaidScreen) || ShortCutmanager.IsInTutorial || menuStateManager.menustate == MenuState.ReturnFromRaidSetUp || menuStateManager.menustate == MenuState.ReturnFromRaid || PremiumCurrencyManager.PremiumOverlayactive || TravellingMerchantRevealManager.IsActive || GhostBankUIController.GhostVaultIsActive || Sengine.WorldOriginandScale.Z < 1f || ShortCutmanager.IsInShop || BlockQuickLinks;
	}

	public void DrawQuickLinkPlusButton(SpriteBatch pointspritebatch)
	{
		Draw(pointspritebatch, AssetContainer.UISheet, Position);
	}
}
