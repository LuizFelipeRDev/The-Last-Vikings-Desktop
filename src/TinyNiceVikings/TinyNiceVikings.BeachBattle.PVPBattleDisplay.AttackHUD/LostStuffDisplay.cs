using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.PVPRaid.BattleScreen.NemesisBattle;

namespace TinyNiceVikings.BeachBattle.PVPBattleDisplay.AttackHUD;

internal class LostStuffDisplay
{
	private bool Active;

	private ScreenFade screenfade;

	private NemesisStealTextManager nemesisstealtextmanager;

	private LootItemDisplayer lootitemdisplay;

	public LostStuffDisplay(NemesisInventoryManager nemesisinventory)
	{
		Active = false;
		nemesisstealtextmanager = new NemesisStealTextManager();
		lootitemdisplay = new LootItemDisplayer(nemesisinventory, nemesisinventory.OriginalCount, nemesisinventory.NewCount);
		screenfade = new ScreenFade(Game1.WHitePixelRect);
	}

	public void Activate()
	{
		if (!Active)
		{
			Active = true;
			screenfade.BeginCustomFade(FadeToBlack: true, 0.7f);
			nemesisstealtextmanager.Activate();
		}
	}

	public bool UpdateLostStuffDisplay(float DeltaTime, Player player)
	{
		bool result = false;
		if (Active)
		{
			screenfade.UpdateScreenFade(DeltaTime);
			lootitemdisplay.UpdateLootItemDisplayer(DeltaTime);
			result = nemesisstealtextmanager.UpdateNemesisStealTextManager(DeltaTime, player);
		}
		return result;
	}

	public void DrawLostStuffDisplay(SpriteBatch pointspritebatch)
	{
		if (Active)
		{
			screenfade.DrawFade(pointspritebatch, AssetContainer.SpriteSheet);
			lootitemdisplay.DrawLootItemDisplayer(pointspritebatch);
			nemesisstealtextmanager.DrawNemesisStealTextManager(pointspritebatch);
		}
	}
}
