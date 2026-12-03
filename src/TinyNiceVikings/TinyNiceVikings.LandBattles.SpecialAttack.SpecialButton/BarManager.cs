using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.LandBattles.LandBattleTutorials;
using TinyNiceVikings.TownMenu.TextBoxBuutons;

namespace TinyNiceVikings.LandBattles.SpecialAttack.SpecialButton;

internal class BarManager
{
	private UI_Bar uibar;

	private UI_Bar uibarFlasher;

	private float BarCapacity;

	public float BarFullness;

	private FlashingFullNessController flasher;

	private float BarX_The_Rocking_M;

	internal static bool HasAddedChain_UsedForTutorial = false;

	private TapReminder tapreminder;

	private bool IsTutorial;

	public BarManager()
	{
		BarCapacity = 100f;
		BarFullness = 0f;
		float y = 9f;
		float x = 40f;
		uibar = new UI_Bar(3f, new Vector2(x, y), Game1.WHitePixelRect, new Vector2(0f, 0f), IsVertical: true);
		ColourData.SetGreenBar(uibar);
		uibarFlasher = new UI_Bar(3f, new Vector2(x, y), Game1.WHitePixelRect, new Vector2(0f, 0f), IsVertical: true);
		ColourData.SetBlueBar(uibarFlasher);
		flasher = new FlashingFullNessController();
		BarX_The_Rocking_M = 25f;
	}

	public void AddChain()
	{
		HasAddedChain_UsedForTutorial = true;
		BarFullness += 30f;
		if (BarFullness > BarCapacity)
		{
			BarFullness = BarCapacity;
		}
		uibar.SetFullness(BarFullness / BarCapacity);
	}

	public void DoAttack(int Cost)
	{
		BarFullness -= Cost;
		if (BarFullness < 0f)
		{
			BarFullness = 0f;
		}
		uibar.SetFullness(BarFullness / BarCapacity);
	}

	public void DoFlash(int Cost)
	{
		uibarFlasher.SetFullness((float)Cost / BarCapacity);
		flasher.StartNewFlash();
	}

	public void UseAttack(float AttckCost)
	{
		BarFullness -= AttckCost;
		uibar.SetFullness(BarCapacity / BarFullness);
	}

	public void UpdateBarManager(float DeltaTime)
	{
		if (DeltaTime == 0f)
		{
		}
		flasher.UpdateFlashingFullNessController(DeltaTime);
		if (landBattkleTutorialManager.ShowFlashingManaBar)
		{
			if (tapreminder == null)
			{
				tapreminder = new TapReminder(_IsHold: false, _IsSideWays: false, DrawNoText: true);
			}
			IsTutorial = true;
			tapreminder.UpdateSCreenSpaceTapReminder(DeltaTime, Vector2.Zero);
		}
		else if (IsTutorial)
		{
			IsTutorial = false;
			flasher.DrawFlashingBar = false;
		}
	}

	public void DrawBarManager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Offset.X += BarX_The_Rocking_M;
		if (flasher.DrawFlashingBar)
		{
			if (landBattkleTutorialManager.ShowFlashingManaBar || IsTutorial)
			{
				uibar.DrawUI_Bar(pointspritebatch, Offset, AssetContainer.SpriteSheet);
				uibarFlasher.SetFullness(BarFullness / BarCapacity);
				uibarFlasher.DrawUI_Bar(pointspritebatch, Offset, AssetContainer.SpriteSheet);
			}
			else if (!IsTutorial)
			{
				uibarFlasher.DrawUI_Bar(pointspritebatch, Offset, AssetContainer.SpriteSheet);
				uibar.DrawUI_Bar(pointspritebatch, Offset, AssetContainer.SpriteSheet, SkipDrawFrame: true);
				uibarFlasher.DrawUI_Bar(pointspritebatch, Offset, AssetContainer.SpriteSheet, SkipDrawFrame: true, 0.4f);
			}
		}
		else
		{
			uibar.DrawUI_Bar(pointspritebatch, Offset, AssetContainer.SpriteSheet);
		}
		if (landBattkleTutorialManager.ShowFlashingManaBar && tapreminder != null)
		{
			tapreminder.Position = new Vector2(Offset.X, Offset.Y - 80f);
			tapreminder.DrawTapReminder(pointspritebatch);
		}
	}
}
