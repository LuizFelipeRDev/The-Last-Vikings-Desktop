using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Input;
using SEngine.Localization;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.Icons;
using TinyNiceVikings.PremiumCurrency.Strings;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.Utility;

namespace TinyNiceVikings.PremiumCurrency.Layout;

internal class MercenariesLayout : BaseLayout
{
	private string[] framedMessage;

	private float framedMessageOffsetY = 80f;

	private SpecialString subMessage;

	private GameObject hackSilverIcon;

	private UITextButton backButton;

	private UITextButton hireButton;

	private UIIconButton buysilverButton;

	private UIIconAndLabel hacksilverLabel;

	public MercenariesLayout()
	{
		frameBox = new UITiledFramebox(6, 4, SceneData.PixelScale);
		frameBox.vLocation = CommonData.FrameboxInitialPosTopOfScreen;
		frameBox.title = Localization.GetText(1370);
		framedMessage = StringData.MERCENARIES_FRAME_MSG;
		hackSilverIcon = new GameObject();
		hackSilverIcon.DrawRect = IconData.GetRectange(IconData.SPRITE.HACKSILVER);
		hackSilverIcon.SetDrawOriginToCentre();
		hackSilverIcon.scale = SceneData.PixelScale;
		buttons = ButtonManager.CreateButtons(BUTTON_LAYOUT.MERCENARIES_BUTTONS);
		backButton = buttons[0] as UITextButton;
		hireButton = buttons[1] as UITextButton;
		buysilverButton = buttons[2] as UIIconButton;
		hacksilverLabel = new UIIconAndLabel(IconData.SPRITE.HACKSILVER_SMALL);
		string uSE_XX_HACKSILVER = StringData.USE_XX_HACKSILVER;
		subMessage = new SpecialString(uSE_XX_HACKSILVER, "center", CommonData.FrameTextColor, IconData.SPRITE.HACKSILVER_SMALL);
	}

	public override void LerpIn()
	{
		base.LerpIn();
	}

	public override void LerpOut()
	{
		base.LerpOut();
	}

	public override BUTTON_RESULT UpdateButtons(float DeltaTime, Player player)
	{
		hacksilverLabel.label = player.inventory.Gipc().ToString();
		TouchInput touchinput = player.player.touchinput;
		if (lerpComplete)
		{
			if (backButton.IsClicked(touchinput, Vector2.Zero))
			{
				return BUTTON_RESULT.BACK;
			}
			if (hireButton.IsClicked(touchinput, Vector2.Zero))
			{
				return BUTTON_RESULT.CONFIRMATION_FOR_MERCENARIES;
			}
			if (buysilverButton.IsClicked(touchinput, Vector2.Zero))
			{
				return BUTTON_RESULT.BUY_HACKSILVER;
			}
		}
		return BUTTON_RESULT.NONE;
	}

	public override void Draw(SpriteBatch pointspritebatch)
	{
		if (!ShouldNotDraw())
		{
			frameBox.DrawFramebox(pointspritebatch, Vector2.Zero);
			Vector2 topScreenPos = frameBox.GetTopScreenPos();
			topScreenPos.Y += framedMessageOffsetY * Sengine.ScreenRatioUpwardsMultiplier.Y;
			float num = 22f;
			string[] array = framedMessage;
			foreach (string stringToDraw in array)
			{
				TextFunctions.DrawJustifiedText(stringToDraw, SceneData.PixelScale, topScreenPos, CommonData.FrameTextColor, 1f, CommonData.FrameTextFont, pointspritebatch);
				topScreenPos.Y += num * Sengine.ScreenRatioUpwardsMultiplier.Y;
			}
			topScreenPos.Y += num * Sengine.ScreenRatioUpwardsMultiplier.Y;
			subMessage.DrawString(pointspritebatch, topScreenPos);
			ButtonManager.Draw(frameBox, pointspritebatch, BUTTON_LAYOUT.MERCENARIES_BUTTONS, buttons);
		}
	}
}
