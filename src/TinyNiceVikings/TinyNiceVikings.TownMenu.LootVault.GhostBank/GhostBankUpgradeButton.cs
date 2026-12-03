using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Lerp;
using SEngine.Objects;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.Utility;

namespace TinyNiceVikings.TownMenu.LootVault.GhostBank;

internal class GhostBankUpgradeButton
{
	private GameObject frame;

	private TextObject upgradeTextObj;

	private GameObject whiteFlashOverlay;

	private PopLerper whiteFlashAlphaLerper;

	public Vector2 vLocation
	{
		get
		{
			return frame.vLocation;
		}
		set
		{
			frame.vLocation = value;
		}
	}

	public GhostBankUpgradeButton(float _scale)
	{
		frame = new GameObject();
		frame.DrawRect = new Rectangle(138, 623, 35, 11);
		frame.scale = _scale;
		frame.SetDrawOriginToCentre();
		upgradeTextObj = new TextObject();
		upgradeTextObj.SetText("UPGRADE", AssetContainer.PixelFont, CenterJustify: true, RightJustify: false, ForceUpperCase: false, "UPGRADE");
		upgradeTextObj.scale = _scale;
		upgradeTextObj.SetVerticalAllignment(0.5f);
		upgradeTextObj.SetAllColours(ColourData.GoldTextColour);
		whiteFlashOverlay = new GameObject();
		whiteFlashOverlay.DrawRect = Game1.WHitePixelRect;
		whiteFlashOverlay.SetDrawOriginToCentre();
		whiteFlashOverlay.SetAllColours(1f, 1f, 1f);
		whiteFlashOverlay.fAlpha = 0f;
		whiteFlashAlphaLerper = new PopLerper(0f, 0f, 0f, 1f, 1f);
	}

	public void UpdateGhostBankUpgradeButton(float _deltaTime, Player _player, out bool _tappedUpgradeButton)
	{
		whiteFlashAlphaLerper.OnUpdate(_deltaTime);
		_tappedUpgradeButton = false;
		if (_player.player.touchinput.ReleaseTapArray[0].X > 0f)
		{
			_tappedUpgradeButton = UtilityFunction.PointVsAABB(_player.player.touchinput.ReleaseTapArray[0], UtilityFunction.GetTopLeftCorner(frame), UtilityFunction.GetBottomRightCorner(frame));
			if (_tappedUpgradeButton)
			{
				whiteFlashAlphaLerper.Init(0f, 1f, 0f, 0.4f, 0.2f, 0f);
			}
		}
	}

	public void DrawGhostBankUpgradeButton(SpriteBatch _targetSpriteBatch, Vector2 _offset)
	{
		upgradeTextObj.vLocation = frame.vLocation;
		whiteFlashOverlay.vLocation = frame.vLocation;
		frame.Draw(_targetSpriteBatch, AssetContainer.UISheet, _offset);
		upgradeTextObj.DrawText(AssetContainer.PixelFont, _targetSpriteBatch, _offset, DrawWithDropShadow: false);
		whiteFlashOverlay.fAlpha = whiteFlashAlphaLerper.CurrentValue;
		whiteFlashOverlay.Draw(_targetSpriteBatch, AssetContainer.SpriteSheet, _offset, new Vector2(frame.scale * 35f, frame.scale * 11f));
	}
}
