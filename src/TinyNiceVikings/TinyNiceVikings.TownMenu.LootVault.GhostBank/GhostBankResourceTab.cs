using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Lerp;
using SEngine.Localization;
using SEngine.Objects;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.Icons;
using TinyNiceVikings.LootUsage;
using TinyNiceVikings.Utility;

namespace TinyNiceVikings.TownMenu.LootVault.GhostBank;

internal class GhostBankResourceTab
{
	public GhostBankResourceInfo info;

	public PopLerper xLerper;

	public float xTargetOffsetFromDrag;

	private float xOffsetFromDrag;

	private PopLerper xInsetLerper;

	private GameObject frame;

	private GameObject bigIcon;

	private TextObject yourCurrentResourceTextObj;

	private TextObject amountSafeOrRiskyTextObj;

	private NumberLerp numberLerperForCurrentResourceAmount;

	public bool isSelected { get; private set; }

	public Vector2 vLocationIncludingLerp => new Vector2(xLerper.CurrentValue + xInsetLerper.CurrentValue, frame.vLocation.Y);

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

	public float vLocationX
	{
		get
		{
			return frame.vLocation.X;
		}
		set
		{
			frame.vLocation.X = value;
		}
	}

	public float vLocationY
	{
		get
		{
			return frame.vLocation.Y;
		}
		set
		{
			frame.vLocation.Y = value;
		}
	}

	public float Height => (float)frame.DrawRect.Height * frame.scale * Sengine.ScreenRatioUpwardsMultiplier.Y;

	public float Width => (float)frame.DrawRect.Width * frame.scale;

	public void SetSelected(bool _want)
	{
		isSelected = _want;
		if (isSelected)
		{
			xInsetLerper.Init(xInsetLerper.CurrentValue, 20f, 20f, 0.3f, 0.3f, 0f);
			frame.SetColours(TargetColoursOnly: true, 0.1f, frame.fRed, frame.fGreen, frame.fBlue, ColourData.GreyBrownTextColour.X, ColourData.GreyBrownTextColour.Y, ColourData.GreyBrownTextColour.Z);
		}
		else
		{
			xInsetLerper.Init(xInsetLerper.CurrentValue, 0f, 0f, 0.3f, 0.3f, 0f);
			frame.SetColours(TargetColoursOnly: true, 0.1f, frame.fRed, frame.fGreen, frame.fBlue, 1f, 1f, 1f);
		}
	}

	public GhostBankResourceTab(float _scale, GhostBankResourceInfo _info)
	{
		xLerper = new PopLerper(-200f, -200f, -200f, 0.2f, 0.1f);
		xInsetLerper = new PopLerper(0f, 0f, 0f, 0.2f, 0.1f);
		frame = new GameObject();
		frame.DrawRect = new Rectangle(120, 902, 48, 22);
		frame.SetDrawOriginToCentre();
		frame.scale = _scale;
		frame.vLocation.X = Sengine.ReferenceScreenRes.X * 0.5f;
		frame.vLocation.Y = Sengine.ReferenceScreenRes.Y * 0.5f;
		bigIcon = new GameObject();
		bigIcon.DrawRect = IconData.GetRectange(IconData.SPRITE.GOLD_SACK);
		bigIcon.scale = 2f;
		bigIcon.DrawOrigin.X = 0f;
		bigIcon.DrawOrigin.Y = (float)bigIcon.DrawRect.Height * 0.5f;
		yourCurrentResourceTextObj = new TextObject();
		yourCurrentResourceTextObj.scale = AssetContainer.TextBoxTextSize;
		yourCurrentResourceTextObj.SetAllColours(ColourData.Peach);
		yourCurrentResourceTextObj.SetVerticalAllignment(0.5f);
		amountSafeOrRiskyTextObj = new TextObject();
		amountSafeOrRiskyTextObj.scale = AssetContainer.TextScaleTwo;
		amountSafeOrRiskyTextObj.SetVerticalAllignment(0.5f);
		numberLerperForCurrentResourceAmount = new NumberLerp();
		UpdateResourceInfo(_info, _useNumberLerper: false);
	}

	public void UpdateResourceInfo(GhostBankResourceInfo _info, bool _useNumberLerper)
	{
		info = _info;
		string text = _info.currentResourceCount.ToString();
		if (text.Length > 6)
		{
			text = ">999999";
		}
		float currentTransitioningValue = numberLerperForCurrentResourceAmount.CurrentTransitioningValue;
		numberLerperForCurrentResourceAmount.SetBasicNumberAndTarget(info.currentResourceCount, 0.5f);
		if (_useNumberLerper)
		{
			numberLerperForCurrentResourceAmount.CurrentTransitioningValue = currentTransitioningValue;
		}
		else
		{
			numberLerperForCurrentResourceAmount.CurrentTransitioningValue = info.currentResourceCount;
		}
		numberLerperForCurrentResourceAmount.SetNewValue(info.currentResourceCount);
		string text2 = _info.amountSafeOrRisky.ToString();
		if (text2.Length > 6)
		{
			text2 = ">999999";
		}
		string empty = string.Empty;
		if (_info.isSafe)
		{
			string text3 = string.Empty;
			if (text2.Length < 8)
			{
				text3 = Localization.GetText(2131);
			}
			empty = _info.currentResourceCount + text3;
			amountSafeOrRiskyTextObj.SetAllColours(ColourData.MainGreen);
			amountSafeOrRiskyTextObj.SetText(empty, AssetContainer.PixelFont, CenterJustify: false, RightJustify: false, ForceUpperCase: false, empty);
		}
		else
		{
			string text4 = string.Empty;
			if (text2.Length < 4)
			{
				text4 = Localization.GetText(2132);
			}
			else if (text2.Length <= 6)
			{
				text4 = Localization.GetText(2133);
			}
			empty = text2 + text4;
			amountSafeOrRiskyTextObj.SetAllColours(ColourData.MainRed);
			amountSafeOrRiskyTextObj.SetText(empty, AssetContainer.PixelFont, CenterJustify: false, RightJustify: false, ForceUpperCase: false, empty);
		}
		amountSafeOrRiskyTextObj.SetVerticalAllignment(0.5f);
		if (LootType.Gold == _info.resourceKind)
		{
			bigIcon.DrawRect = IconData.GetRectange(IconData.SPRITE.GOLD_SACK);
		}
		else if (_info.resourceKind == LootType.Wood)
		{
			bigIcon.DrawRect = IconData.GetRectange(IconData.SPRITE.WOOD);
		}
		else if (LootType.Cloth == _info.resourceKind)
		{
			bigIcon.DrawRect = IconData.GetRectange(IconData.SPRITE.CLOTH);
		}
		else if (LootType.Nails == _info.resourceKind)
		{
			bigIcon.DrawRect = IconData.GetRectange(IconData.SPRITE.NAIL);
		}
		else if (LootType.Rope == _info.resourceKind)
		{
			bigIcon.DrawRect = IconData.GetRectange(IconData.SPRITE.ROPE);
		}
		bigIcon.DrawOrigin.X = 0f;
		bigIcon.DrawOrigin.Y = (float)bigIcon.DrawRect.Height * 0.5f;
	}

	public void UpdateGhostBankResourceTab(float _deltaTime, Player _player, out bool _tappedTab)
	{
		numberLerperForCurrentResourceAmount.UpdateNumberLerp(_deltaTime);
		xLerper.OnUpdate(_deltaTime);
		xInsetLerper.OnUpdate(_deltaTime);
		_tappedTab = false;
		if (_player.player.touchinput.MultiTouchTapArray[0].X > 0f && UtilityFunction.PointVsAABB(_player.player.touchinput.MultiTouchTapArray[0], UtilityFunction.GetTopLeftCorner(frame), UtilityFunction.GetBottomRightCorner(frame)))
		{
			_tappedTab = true;
		}
		frame.UpdateColours(_deltaTime);
	}

	private void Follow()
	{
		string text = ((int)numberLerperForCurrentResourceAmount.CurrentTransitioningValue).ToString();
		yourCurrentResourceTextObj.SetText(text, AssetContainer.PixelFont, CenterJustify: false, RightJustify: false, ForceUpperCase: false, text);
		yourCurrentResourceTextObj.SetVerticalAllignment(0.5f);
		xOffsetFromDrag += (xTargetOffsetFromDrag - xOffsetFromDrag) * 0.2f;
		frame.vLocation.X = xLerper.CurrentValue + xInsetLerper.CurrentValue;
		bigIcon.vLocation.X = frame.vLocation.X - Width * 0.4f;
		bigIcon.vLocation.Y = frame.vLocation.Y;
		yourCurrentResourceTextObj.vLocation.X = bigIcon.vLocation.X + 40f;
		yourCurrentResourceTextObj.vLocation.Y = frame.vLocation.Y - yourCurrentResourceTextObj.MeasuredStringSize.Y * yourCurrentResourceTextObj.scale * 0.5f;
		amountSafeOrRiskyTextObj.vLocation.X = yourCurrentResourceTextObj.vLocation.X;
		amountSafeOrRiskyTextObj.vLocation.Y = yourCurrentResourceTextObj.vLocation.Y + yourCurrentResourceTextObj.MeasuredStringSize.Y * yourCurrentResourceTextObj.scale;
	}

	public void DrawGhostResourceTab(SpriteBatch _targetSpriteBatch, Vector2 _offset)
	{
		Follow();
		frame.Draw(_targetSpriteBatch, AssetContainer.UISheet, _offset);
		bigIcon.Draw(_targetSpriteBatch, AssetContainer.UISheet);
		yourCurrentResourceTextObj.DrawText(AssetContainer.PixelFont, _targetSpriteBatch, _offset, DrawWithDropShadow: false);
		amountSafeOrRiskyTextObj.DrawText(AssetContainer.PixelFont, _targetSpriteBatch, _offset, DrawWithDropShadow: false);
	}
}
