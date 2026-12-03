using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.EventData;

internal class ConfirmationManager
{
	public Vector2 CompletionOffset;

	private LerpHandler_Float lerper;

	private UITextButton backbutton;

	private float Pause;

	private UITextButton MainButton;

	private bool IsShowingConfirmedDelete;

	private LerpHandler_Float lerperForSecondMessage;

	private GameObject TextBase;

	public ConfirmationManager()
	{
		lerper = new LerpHandler_Float();
		CompletionOffset = Vector2.Zero;
		backbutton = ButtonGetter.GetBackButton();
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, 0f, 1024f, 3f);
		CompletionOffset.X = lerper.Value;
		MainButton = new UITextButton(Localization.GetText(1719));
		MainButton.vLocation = new Vector2(512f, 400f);
		IsShowingConfirmedDelete = false;
		lerperForSecondMessage = new LerpHandler_Float();
		TextBase = new GameObject();
		TextBase.SetAllColours(ColourData.GoldTextColour);
		TextBase.vLocation = new Vector2(512f, 150f);
	}

	public void Exit()
	{
		lerper.SetLerp(SetStartingSize: false, 0f, 1024f, 3f);
	}

	public bool UpdateConfirmationManager(float DeltaTime, Player player, Vector2 Offset)
	{
		bool result = false;
		lerper.UpdateLerpHandler(DeltaTime);
		CompletionOffset.X = lerper.Value;
		bool flag = false;
		if (CompletionOffset.X > 1020f)
		{
			result = backbutton.IsClicked(player.player.touchinput, Offset);
			if (!IsShowingConfirmedDelete)
			{
				flag = MainButton.IsClicked(player.player.touchinput, Offset);
			}
		}
		if (flag)
		{
			player.worldbossstatus.DeleteAllEventData();
			lerperForSecondMessage.SetLerp(SetStartingSize: true, 0f, -1024f, 3f);
		}
		lerperForSecondMessage.UpdateLerpHandler(DeltaTime);
		return result;
	}

	public void DrawConfirmationManager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Vector2 vector = Offset - CompletionOffset + new Vector2(1024f, 0f);
		MainButton.DrawButton(pointspritebatch, vector + new Vector2(0f, lerperForSecondMessage.Value));
		backbutton.DrawButton(pointspritebatch, vector);
		TextFunctions.DrawJustifiedText(Localization.GetText(1720), 4f * Sengine.UltraWideSreenDownardsMultiplier, TextBase.vLocation + vector + new Vector2(0f, lerperForSecondMessage.Value), TextBase.GetColour(), 1f, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: false, Uppercase: true);
		TextFunctions.DrawJustifiedText(Localization.GetText(1721), 4f * Sengine.UltraWideSreenDownardsMultiplier, TextBase.vLocation + vector + new Vector2(0f, -1024f - lerperForSecondMessage.Value), TextBase.GetColour(), 1f, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: false, Uppercase: true);
	}
}
