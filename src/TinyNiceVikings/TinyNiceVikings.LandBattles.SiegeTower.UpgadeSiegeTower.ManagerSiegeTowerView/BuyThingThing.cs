using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI.ResourcePurchase;
using TinyNiceVikings.LandBattles.LandBattleCombat;
using TinyNiceVikings.LootUsage;

namespace TinyNiceVikings.LandBattles.SiegeTower.UpgadeSiegeTower.ManagerSiegeTowerView;

internal class BuyThingThing
{
	public ResoursePurchaseManager resourcepurchaser;

	public bool CanAfford;

	private Vector2 FrameVScale;

	private GameObject Frame;

	private bool DrawWithBlackBG;

	public BuyThingThing(LootList lootlist, Player player, bool _DrawWithBlackBG, bool ConstructInStarightLine = false)
	{
		DrawWithBlackBG = _DrawWithBlackBG;
		resourcepurchaser = new ResoursePurchaseManager(lootlist, player, ConstructInStarightLine);
		resourcepurchaser.vLocation = new Vector2(512f, 120f + 80f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		if (DrawWithBlackBG)
		{
			Frame = new GameObject();
			Frame.DrawRect = Game1.WHitePixelRect;
			Frame.SetAllColours(0.5f, 0.5f, 0.5f);
			Frame.SetAlpha(0.7f);
			FrameVScale = new Vector2(370f, 250f * Sengine.ScreenRatioUpwardsMultiplier.Y);
			Frame.vLocation = resourcepurchaser.vLocation;
			Frame.SetDrawOriginToCentre();
		}
		CanAfford = resourcepurchaser.CanAfford;
	}

	public bool UpdateBuyThingThing(float DeltaTime, Player player, Vector2 Offset)
	{
		bool flag = resourcepurchaser.UpdateResoursePurchaseManager(Offset, player, DeltaTime);
		if (flag)
		{
			CombatManager.PurchasedAnUpgradeInTheSuegeTower_ResetArmy = true;
		}
		return flag;
	}

	public void DrawBuyThingThing(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		if (DrawWithBlackBG)
		{
			Frame.Draw(pointspritebatch, AssetContainer.SpriteSheet, Offset + new Vector2(15f, 0f), FrameVScale);
		}
		resourcepurchaser.DrawResoursePurchaseManager(pointspritebatch, Offset);
	}
}
