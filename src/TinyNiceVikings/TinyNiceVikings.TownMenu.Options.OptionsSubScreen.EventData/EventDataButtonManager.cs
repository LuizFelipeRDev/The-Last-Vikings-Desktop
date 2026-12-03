using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.EventData;

internal class EventDataButtonManager
{
	private UITextButton backbutton;

	private LerpHandler_Float lerper;

	private float Pause;

	private UITextButton MainButton;

	private GameObject TextBase;

	public EventDataButtonManager()
	{
		backbutton = ButtonGetter.GetBackButton();
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, -512f, 0f, 3f);
		MainButton = new UITextButton(Localization.GetText(1715));
		MainButton.vLocation = new Vector2(512f, 400f);
		TextBase = new GameObject();
		TextBase.SetAllColours(ColourData.GoldTextColour);
		TextBase.vLocation = new Vector2(512f, 150f);
	}

	public void Exit()
	{
		lerper.SetLerp(SetStartingSize: false, 0f, 1024f, 3f);
	}

	public bool UpdateEventDataButtonManager(Vector2 Offset, float DeltaTime, Player player, out bool PressedDelete)
	{
		bool flag = false;
		PressedDelete = false;
		if (Pause > 0f)
		{
			Pause -= DeltaTime;
		}
		else
		{
			lerper.UpdateLerpHandler(DeltaTime);
			if (lerper.Value == 0f && Offset.Y == 0f)
			{
				flag = backbutton.IsClicked(player.player.touchinput, Offset);
				if (player.inputmap.BackTapped)
				{
					flag = true;
					player.inputmap.ConsumBackButton();
				}
				if (flag)
				{
					lerper.SetLerp(SetStartingSize: false, 0f, -1000f, 3f);
				}
				PressedDelete = MainButton.IsClicked(player.player.touchinput, Offset);
			}
		}
		return flag;
	}

	public void DrawEventDataButtonManager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Offset.X += lerper.Value;
		Offset.Y = 0f;
		backbutton.DrawButton(pointspritebatch, Offset);
		MainButton.DrawButton(pointspritebatch, Offset);
		TextFunctions.DrawJustifiedText(Localization.GetText(1716), 6f * Sengine.UltraWideSreenDownardsMultiplier, TextBase.vLocation + Offset, TextBase.GetColour(), 1f, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: false, Uppercase: true);
		TextFunctions.DrawJustifiedText(Localization.GetText(1717), 4f * Sengine.UltraWideSreenDownardsMultiplier, TextBase.vLocation + Offset + new Vector2(0f, 45f), TextBase.GetColour(), 1f, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: false, Uppercase: true);
		TextFunctions.DrawJustifiedText(Localization.GetText(1718), 4f * Sengine.UltraWideSreenDownardsMultiplier, TextBase.vLocation + Offset + new Vector2(0f, 85f), TextBase.GetColour(), 1f, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: false, Uppercase: true);
	}
}
