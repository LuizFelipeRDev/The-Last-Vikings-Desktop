using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Lerp;
using SEngine.Localization;
using SEngine.Objects;
using TinyNiceVikings.Font;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.Icons;
using TinyNiceVikings.LootUsage;
using TinyNiceVikings.TownMenu.Recruitment.Heroes.HeroDetailView;

namespace TinyNiceVikings.TownMenu.LootVault.GhostBank;

internal class GhostBankPurchaseWindow
{
	private GhostBankResourceInfo info;

	private UITiledFramebox frame;

	private TextObject titleTextObj;

	private QuestionMarkButton hintButton;

	private UITextButton purchaseUpgradeButton;

	private TextObject resourceVaultLevelTextObj;

	private TextObject resourceVaultDescriptorTextObj;

	private TextObject capacityDescriptorTextObj;

	private TextObject capacityTextObj;

	private TextObject atRiskDescriptorTextObj;

	private TextObject atRiskAmountTextObj;

	private TextObject nextUpgradeDescriptorTextObj;

	private TextObject upgradeCostAmountTextObj;

	private TextObject upgradeCostTextObj;

	private TextObject safeResourceDescriptorTextObj;

	private TextObject safeResourceAmountTextObj;

	private GameObject tintPanel;

	private GameObject upgradeCostTextField;

	private GameObject upgradeCostIcon;

	private NumberLerp numberLerperForCapacityAmount;

	private NumberLerp numberLerperForAtRiskAmount;

	private NumberLerp numberLerperForUpgradeCostAmount;

	private NumberLerp numberLerperForSafeAmount;

	private NumberLerp numberLerperForCurrentResourceAmount;

	private readonly float smallSpacing = 5f * Sengine.ScreenRatioUpwardsMultiplier.Y;

	private readonly float bigSpacing = 20f * Sengine.ScreenRatioUpwardsMultiplier.Y;

	public Vector2 PurchaseButtonPosition => purchaseUpgradeButton.vLocation;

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

	public float Height => frame.GetTotalHeight();

	public float Width => frame.GetTotalWidth();

	public GhostBankPurchaseWindow(float _scale)
	{
		frame = new UITiledFramebox(6, 7, _scale);
		frame.vLocation.X = Sengine.ReferenceScreenRes.X * 0.5f;
		frame.vLocation.Y = (0f - Sengine.ReferenceScreenRes.Y) * 0.5f;
		string empty = string.Empty;
		titleTextObj = new TextObject();
		titleTextObj.scale = frame.scale * 2f * FontHolder.PixelFontScaleMod;
		empty = Localization.GetText(1588);
		titleTextObj.SetText(empty, AssetContainer.PixelFont, CenterJustify: true, RightJustify: false, ForceUpperCase: false, empty);
		titleTextObj.vLocation.X = frame.vLocation.X;
		titleTextObj.vLocation.Y = frame.vLocation.Y - frame.GetTotalHeight() * 0.5f;
		titleTextObj.SetAllColours(ColourData.BrownTextColour);
		hintButton = new QuestionMarkButton();
		hintButton.scale = 3f;
		hintButton.vLocation.X = frame.vLocation.X + frame.GetTotalWidth() * 0.3f;
		hintButton.vLocation.Y = titleTextObj.vLocation.Y + 0.5f * titleTextObj.scale * titleTextObj.MeasuredStringSize.Y + 0.27f * hintButton.scale * (float)hintButton.DrawRect.Height;
		purchaseUpgradeButton = ButtonGetter.GetPurchaseUpgradeButton();
		purchaseUpgradeButton.SetScale(_scale);
		purchaseUpgradeButton.vLocation.X = frame.vLocation.X - frame.GetTotalWidth() * 0.5f + (float)purchaseUpgradeButton.DrawRect.Width * purchaseUpgradeButton.scale * 0.8f;
		purchaseUpgradeButton.vLocation.Y = frame.vLocation.Y + frame.GetTotalHeight() * 0.5f - (float)purchaseUpgradeButton.DrawRect.Height * purchaseUpgradeButton.scale * 0.7f;
		resourceVaultLevelTextObj = new TextObject();
		resourceVaultDescriptorTextObj = new TextObject();
		capacityDescriptorTextObj = new TextObject();
		capacityTextObj = new TextObject();
		atRiskDescriptorTextObj = new TextObject();
		atRiskAmountTextObj = new TextObject();
		nextUpgradeDescriptorTextObj = new TextObject();
		upgradeCostAmountTextObj = new TextObject();
		upgradeCostTextObj = new TextObject();
		safeResourceDescriptorTextObj = new TextObject();
		safeResourceAmountTextObj = new TextObject();
		upgradeCostTextField = new GameObject();
		upgradeCostTextField.DrawRect = new Rectangle(100, 176, 43, 13);
		upgradeCostTextField.scale = _scale;
		upgradeCostTextField.DrawOrigin = new Vector2(0f, (float)upgradeCostTextField.DrawRect.Height * 0.5f);
		upgradeCostIcon = new GameObject();
		upgradeCostIcon.scale = _scale;
		upgradeCostTextObj.SetAllColours(ColourData.GoldTextColour);
		upgradeCostTextObj.scale = AssetContainer.TextScaleFour;
		empty = Localization.GetText(1569);
		upgradeCostTextObj.SetText(empty, AssetContainer.PixelFont, CenterJustify: false, RightJustify: true, ForceUpperCase: false, empty);
		upgradeCostTextObj.SetVerticalAllignment(0.5f);
		tintPanel = new GameObject();
		tintPanel.SetAllColours(1f, 1f, 1f);
		tintPanel.DrawRect = new Rectangle(224, 172, 160, 32);
		tintPanel.scale = _scale - 0.01f;
		tintPanel.DrawOrigin = new Vector2((float)tintPanel.DrawRect.Width * 0.5f, tintPanel.DrawRect.Height);
		numberLerperForCapacityAmount = new NumberLerp();
		numberLerperForAtRiskAmount = new NumberLerp();
		numberLerperForUpgradeCostAmount = new NumberLerp();
		numberLerperForSafeAmount = new NumberLerp();
		numberLerperForCurrentResourceAmount = new NumberLerp();
	}

	public void SetUpFromResourceInfo(GhostBankResourceInfo _info, bool _useNumberLerper)
	{
		info = _info;
		string empty = string.Empty;
		resourceVaultLevelTextObj.SetAllColours(ColourData.GoldTextColour);
		resourceVaultLevelTextObj.scale = AssetContainer.TextScaleFour;
		empty = LootTypes.GetLootTypeToString(_info.resourceKind);
		empty += Localization.GetText(2137);
		empty += info.currentLevel;
		resourceVaultLevelTextObj.SetText(empty, AssetContainer.PixelFont, CenterJustify: true, RightJustify: false, ForceUpperCase: false, empty);
		resourceVaultLevelTextObj.SetVerticalAllignment(0.5f);
		resourceVaultDescriptorTextObj.SetAllColours(ColourData.GreyBrownTextColour);
		resourceVaultDescriptorTextObj.scale = AssetContainer.TextBoxTextSize;
		empty = Localization.GetText(2138);
		resourceVaultDescriptorTextObj.SetText(empty, AssetContainer.PixelFont, CenterJustify: true, RightJustify: false, ForceUpperCase: false, empty);
		resourceVaultDescriptorTextObj.SetVerticalAllignment(0.5f);
		capacityDescriptorTextObj.SetAllColours(ColourData.GreyBrownTextColour);
		capacityDescriptorTextObj.scale = AssetContainer.TextBoxTextSize;
		empty = Localization.GetText(2139);
		capacityDescriptorTextObj.SetText(empty, AssetContainer.PixelFont, CenterJustify: true, RightJustify: false, ForceUpperCase: false, empty);
		capacityDescriptorTextObj.SetVerticalAllignment(0.5f);
		capacityTextObj.scale = AssetContainer.TextBoxTextSize;
		if (_useNumberLerper)
		{
			float currentTransitioningValue = numberLerperForCapacityAmount.CurrentTransitioningValue;
			numberLerperForCapacityAmount.SetBasicNumberAndTarget(info.currentCapacity, 0.5f);
			numberLerperForCapacityAmount.CurrentTransitioningValue = currentTransitioningValue;
			numberLerperForCapacityAmount.SetNewValue(info.currentCapacity);
			capacityTextObj.SetAllColours(1f, 1f, 1f);
			capacityTextObj.SetColours(TargetColoursOnly: false, 0.5f, 1f, 1f, 1f, ColourData.GoldTextColour.X, ColourData.GoldTextColour.Y, ColourData.GoldTextColour.Z);
		}
		else
		{
			numberLerperForCapacityAmount.SetBasicNumberAndTarget(info.currentCapacity, 0.5f);
			numberLerperForCapacityAmount.CurrentTransitioningValue = info.currentCapacity;
			numberLerperForCapacityAmount.SetNewValue(info.currentCapacity);
			empty = info.currentCapacity.ToString();
			capacityTextObj.SetText(empty, AssetContainer.PixelFont, CenterJustify: true, RightJustify: false, ForceUpperCase: false, empty);
			capacityTextObj.SetVerticalAllignment(0.5f);
			capacityTextObj.SetAllColours(ColourData.GoldTextColour);
		}
		atRiskDescriptorTextObj.SetAllColours(ColourData.GreyBrownTextColour);
		atRiskDescriptorTextObj.scale = AssetContainer.TextBoxTextSize;
		atRiskAmountTextObj.scale = AssetContainer.TextBoxTextSize;
		empty = LootTypes.GetLootTypeToString(_info.resourceKind);
		if (info.isSafe)
		{
			if (_useNumberLerper)
			{
				atRiskAmountTextObj.SetAllColours(1f, 1f, 1f);
				atRiskAmountTextObj.SetColours(TargetColoursOnly: false, 0.5f, 1f, 1f, 1f, ColourData.MainGreen.X, ColourData.MainGreen.Y, ColourData.MainGreen.Z);
			}
			else
			{
				atRiskAmountTextObj.SetAllColours(ColourData.MainGreen);
			}
			empty = empty + Localization.GetText(2131) + ":";
		}
		else
		{
			if (_useNumberLerper)
			{
				atRiskAmountTextObj.SetAllColours(1f, 1f, 1f);
				atRiskAmountTextObj.SetColours(TargetColoursOnly: false, 1f, 1f, 1f, 1f, ColourData.MainRed.X, ColourData.MainRed.Y, ColourData.MainRed.Z);
			}
			else
			{
				atRiskAmountTextObj.SetAllColours(ColourData.MainRed);
			}
			empty = empty + Localization.GetText(2132) + ": ";
		}
		atRiskDescriptorTextObj.SetText(empty, AssetContainer.PixelFont, CenterJustify: true, RightJustify: false, ForceUpperCase: false, empty);
		atRiskDescriptorTextObj.SetVerticalAllignment(0.5f);
		int num = 0;
		int num2 = 0;
		if (info.isSafe)
		{
			num2 = info.currentResourceCount;
			if (info.currentResourceCount > info.amountSafeOrRisky)
			{
				num = info.currentResourceCount;
			}
		}
		else
		{
			num = info.amountSafeOrRisky;
			if (info.currentResourceCount > info.amountSafeOrRisky)
			{
				num2 = info.currentResourceCount - info.amountSafeOrRisky;
			}
		}
		if (_useNumberLerper)
		{
			float currentTransitioningValue2 = numberLerperForAtRiskAmount.CurrentTransitioningValue;
			numberLerperForAtRiskAmount.SetBasicNumberAndTarget(num, 0.5f);
			numberLerperForAtRiskAmount.CurrentTransitioningValue = currentTransitioningValue2;
			numberLerperForAtRiskAmount.SetNewValue(num);
		}
		else
		{
			numberLerperForAtRiskAmount.SetBasicNumberAndTarget(num, 0.5f);
			numberLerperForAtRiskAmount.CurrentTransitioningValue = info.amountSafeOrRisky;
			numberLerperForAtRiskAmount.SetNewValue(num);
			empty = info.amountSafeOrRisky.ToString();
			atRiskAmountTextObj.SetText(empty, AssetContainer.PixelFont, CenterJustify: true, RightJustify: false, ForceUpperCase: false, empty);
			atRiskAmountTextObj.SetVerticalAllignment(0.5f);
		}
		upgradeCostAmountTextObj.scale = AssetContainer.TextBoxTextSize;
		if (_useNumberLerper)
		{
			float currentTransitioningValue3 = numberLerperForUpgradeCostAmount.CurrentTransitioningValue;
			numberLerperForUpgradeCostAmount.SetBasicNumberAndTarget(info.upgradeCost, 0.5f);
			numberLerperForUpgradeCostAmount.CurrentTransitioningValue = currentTransitioningValue3;
			numberLerperForUpgradeCostAmount.SetNewValue(info.upgradeCost);
			upgradeCostAmountTextObj.SetAllColours(1f, 1f, 1f);
			upgradeCostAmountTextObj.SetColours(TargetColoursOnly: false, 2f, 1f, 1f, 1f, ColourData.GoldTextColour.X, ColourData.GoldTextColour.Y, ColourData.GoldTextColour.Z);
		}
		else
		{
			numberLerperForUpgradeCostAmount.SetBasicNumberAndTarget(info.upgradeCost, 0.5f);
			numberLerperForUpgradeCostAmount.CurrentTransitioningValue = info.upgradeCost;
			numberLerperForUpgradeCostAmount.SetNewValue(info.upgradeCost);
			empty = info.upgradeCost.ToString();
			upgradeCostAmountTextObj.SetText(empty, AssetContainer.PixelFont, CenterJustify: false, RightJustify: false, ForceUpperCase: false, empty);
			upgradeCostAmountTextObj.SetVerticalAllignment(0.5f);
			upgradeCostAmountTextObj.SetAllColours(ColourData.GoldTextColour);
		}
		if (LootType.Gold == info.resourceKind)
		{
			upgradeCostIcon.DrawRect = IconData.GetRectange(IconData.SPRITE.COINS);
		}
		else if (info.resourceKind == LootType.Wood)
		{
			upgradeCostIcon.DrawRect = IconData.GetRectange(IconData.SPRITE.WOOD_SMALL);
		}
		else if (LootType.Cloth == info.resourceKind)
		{
			upgradeCostIcon.DrawRect = IconData.GetRectange(IconData.SPRITE.CLOTH_SMALL);
		}
		else if (LootType.Nails == info.resourceKind)
		{
			upgradeCostIcon.DrawRect = IconData.GetRectange(IconData.SPRITE.NAIL_SMALL);
		}
		else if (LootType.Rope == info.resourceKind)
		{
			upgradeCostIcon.DrawRect = IconData.GetRectange(IconData.SPRITE.ROPE_SMALL);
		}
		upgradeCostIcon.SetDrawOriginToCentre();
		nextUpgradeDescriptorTextObj.scale = AssetContainer.TextBoxTextSize;
		nextUpgradeDescriptorTextObj.SetAllColours(ColourData.GreyBrownTextColour);
		empty = Localization.GetText(2140) + "+" + info.nextLevelCapacityIncrement + Localization.GetText(2141);
		nextUpgradeDescriptorTextObj.SetText(empty, AssetContainer.PixelFont, CenterJustify: false, RightJustify: true, ForceUpperCase: false, empty);
		nextUpgradeDescriptorTextObj.SetVerticalAllignment(0.5f);
		empty = LootTypes.GetLootTypeToString(_info.resourceKind);
		empty = empty + Localization.GetText(2131) + ":";
		safeResourceDescriptorTextObj.SetAllColours(ColourData.GreyBrownTextColour);
		safeResourceDescriptorTextObj.SetText(empty, AssetContainer.PixelFont, CenterJustify: true, RightJustify: false, ForceUpperCase: false, empty);
		safeResourceDescriptorTextObj.SetVerticalAllignment(0.5f);
		empty = num2.ToString();
		empty += " / ";
		empty += _info.currentResourceCount;
		safeResourceAmountTextObj.SetAllColours(ColourData.MainGreen);
		if (_useNumberLerper)
		{
			float currentTransitioningValue4 = numberLerperForSafeAmount.CurrentTransitioningValue;
			numberLerperForSafeAmount.SetBasicNumberAndTarget(num2, 0.5f);
			numberLerperForSafeAmount.CurrentTransitioningValue = currentTransitioningValue4;
			numberLerperForSafeAmount.SetNewValue(num2);
			float currentTransitioningValue5 = numberLerperForCurrentResourceAmount.CurrentTransitioningValue;
			numberLerperForCurrentResourceAmount.SetBasicNumberAndTarget(info.currentResourceCount, 0.5f);
			numberLerperForCurrentResourceAmount.CurrentTransitioningValue = currentTransitioningValue5;
			numberLerperForCurrentResourceAmount.SetNewValue(info.currentResourceCount);
			safeResourceAmountTextObj.SetAllColours(1f, 1f, 1f);
			safeResourceAmountTextObj.SetColours(TargetColoursOnly: false, 1.5f, 1f, 1f, 1f, ColourData.MainGreen.X, ColourData.MainGreen.Y, ColourData.MainGreen.Z);
		}
		else
		{
			numberLerperForSafeAmount.SetBasicNumberAndTarget(num2, 0.5f);
			numberLerperForSafeAmount.CurrentTransitioningValue = num2;
			numberLerperForSafeAmount.SetNewValue(num2);
			numberLerperForCurrentResourceAmount.SetBasicNumberAndTarget(info.currentResourceCount, 0.5f);
			numberLerperForCurrentResourceAmount.CurrentTransitioningValue = info.currentResourceCount;
			numberLerperForCurrentResourceAmount.SetNewValue(info.currentResourceCount);
		}
		safeResourceAmountTextObj.SetText(empty, AssetContainer.PixelFont, CenterJustify: true, RightJustify: false, ForceUpperCase: false, empty);
		safeResourceAmountTextObj.SetVerticalAllignment(0.5f);
		resourceVaultLevelTextObj.scale = AssetContainer.TextScaleFour;
		resourceVaultDescriptorTextObj.scale = AssetContainer.TextScaleFour;
		capacityDescriptorTextObj.scale = AssetContainer.TextScaleFour;
		capacityTextObj.scale = AssetContainer.TextScaleFour;
		atRiskDescriptorTextObj.scale = AssetContainer.TextScaleFour;
		atRiskAmountTextObj.scale = AssetContainer.TextScaleFour;
		nextUpgradeDescriptorTextObj.scale = AssetContainer.TextScaleFour;
		upgradeCostAmountTextObj.scale = AssetContainer.TextScaleFour;
		upgradeCostTextObj.scale = AssetContainer.TextScaleFour;
		safeResourceDescriptorTextObj.scale = AssetContainer.TextScaleFour;
		safeResourceAmountTextObj.scale = AssetContainer.TextScaleFour;
		resourceVaultLevelTextObj.scale *= Sengine.ScreenRationReductionMultiplier.Y;
		resourceVaultDescriptorTextObj.scale *= Sengine.ScreenRationReductionMultiplier.Y;
		capacityDescriptorTextObj.scale *= Sengine.ScreenRationReductionMultiplier.Y;
		capacityTextObj.scale *= Sengine.ScreenRationReductionMultiplier.Y;
		atRiskDescriptorTextObj.scale *= Sengine.ScreenRationReductionMultiplier.Y;
		atRiskAmountTextObj.scale *= Sengine.ScreenRationReductionMultiplier.Y;
		nextUpgradeDescriptorTextObj.scale *= Sengine.ScreenRationReductionMultiplier.Y;
		upgradeCostAmountTextObj.scale *= Sengine.ScreenRationReductionMultiplier.Y;
		upgradeCostTextObj.scale *= Sengine.ScreenRationReductionMultiplier.Y;
		safeResourceDescriptorTextObj.scale *= Sengine.ScreenRationReductionMultiplier.Y;
		safeResourceAmountTextObj.scale *= Sengine.ScreenRationReductionMultiplier.Y;
	}

	private void Follow()
	{
		string empty = string.Empty;
		empty = ((int)numberLerperForCapacityAmount.CurrentTransitioningValue).ToString();
		capacityTextObj.SetText(empty, AssetContainer.PixelFont, CenterJustify: true, RightJustify: false, ForceUpperCase: false, empty);
		capacityTextObj.SetVerticalAllignment(0.5f);
		empty = ((int)numberLerperForAtRiskAmount.CurrentTransitioningValue).ToString();
		atRiskAmountTextObj.SetText(empty, AssetContainer.PixelFont, CenterJustify: true, RightJustify: false, ForceUpperCase: false, empty);
		atRiskAmountTextObj.SetVerticalAllignment(0.5f);
		empty = ((int)numberLerperForUpgradeCostAmount.CurrentTransitioningValue).ToString();
		upgradeCostAmountTextObj.SetText(empty, AssetContainer.PixelFont, CenterJustify: false, RightJustify: false, ForceUpperCase: false, empty);
		upgradeCostAmountTextObj.SetVerticalAllignment(0.5f);
		empty = ((int)numberLerperForSafeAmount.CurrentTransitioningValue).ToString();
		empty += " / ";
		empty += (int)numberLerperForCurrentResourceAmount.CurrentTransitioningValue;
		safeResourceAmountTextObj.SetText(empty, AssetContainer.PixelFont, CenterJustify: true, RightJustify: false, ForceUpperCase: false, empty);
		safeResourceAmountTextObj.SetVerticalAllignment(0.5f);
		titleTextObj.vLocation.X = frame.vLocation.X;
		titleTextObj.vLocation.Y = frame.vLocation.Y - frame.GetTotalHeight() * 0.5f;
		hintButton.vLocation.X = frame.vLocation.X + frame.GetTotalWidth() * 0.3f;
		hintButton.vLocation.Y = titleTextObj.vLocation.Y + 0.5f * hintButton.scale * titleTextObj.MeasuredStringSize.Y + 0.27f * hintButton.scale * (float)hintButton.DrawRect.Height;
		resourceVaultLevelTextObj.vLocation.X = frame.vLocation.X;
		resourceVaultLevelTextObj.vLocation.Y = titleTextObj.vLocation.Y + frame.GetTotalHeight() * 0.12f;
		resourceVaultDescriptorTextObj.vLocation.X = frame.vLocation.X;
		resourceVaultDescriptorTextObj.vLocation.Y = resourceVaultLevelTextObj.vLocation.Y + resourceVaultLevelTextObj.MeasuredStringSize.Y * resourceVaultLevelTextObj.scale + smallSpacing;
		capacityDescriptorTextObj.vLocation.X = frame.vLocation.X;
		capacityDescriptorTextObj.vLocation.Y = resourceVaultDescriptorTextObj.vLocation.Y + resourceVaultDescriptorTextObj.MeasuredStringSize.Y * resourceVaultDescriptorTextObj.scale + bigSpacing;
		capacityTextObj.vLocation.X = frame.vLocation.X;
		capacityTextObj.vLocation.Y = capacityDescriptorTextObj.vLocation.Y + capacityDescriptorTextObj.MeasuredStringSize.Y * capacityDescriptorTextObj.scale + smallSpacing;
		safeResourceDescriptorTextObj.vLocation.X = frame.vLocation.X;
		safeResourceDescriptorTextObj.vLocation.Y = capacityTextObj.vLocation.Y + capacityTextObj.MeasuredStringSize.Y * capacityTextObj.scale + bigSpacing;
		safeResourceAmountTextObj.vLocation.X = frame.vLocation.X;
		safeResourceAmountTextObj.vLocation.Y = safeResourceDescriptorTextObj.vLocation.Y + safeResourceDescriptorTextObj.MeasuredStringSize.Y * safeResourceDescriptorTextObj.scale + smallSpacing;
		atRiskDescriptorTextObj.vLocation.X = frame.vLocation.X;
		atRiskDescriptorTextObj.vLocation.Y = safeResourceAmountTextObj.vLocation.Y + safeResourceAmountTextObj.MeasuredStringSize.Y * safeResourceAmountTextObj.scale + bigSpacing;
		atRiskAmountTextObj.vLocation.X = frame.vLocation.X;
		atRiskAmountTextObj.vLocation.Y = atRiskDescriptorTextObj.vLocation.Y + atRiskDescriptorTextObj.MeasuredStringSize.Y * atRiskDescriptorTextObj.scale + smallSpacing;
		purchaseUpgradeButton.vLocation.X = frame.vLocation.X + frame.GetTotalWidth() * 0.5f - (float)purchaseUpgradeButton.DrawRect.Width * purchaseUpgradeButton.scale * 0.8f;
		purchaseUpgradeButton.vLocation.Y = frame.vLocation.Y + frame.GetTotalHeight() * 0.5f - (float)purchaseUpgradeButton.DrawRect.Height * purchaseUpgradeButton.scale * 0.7f * Sengine.ScreenRatioUpwardsMultiplier.Y;
		upgradeCostTextField.vLocation.X = purchaseUpgradeButton.vLocation.X - (float)purchaseUpgradeButton.DrawRect.Width * purchaseUpgradeButton.scale * 0.5f;
		upgradeCostTextField.vLocation.Y = purchaseUpgradeButton.vLocation.Y - 70f;
		upgradeCostAmountTextObj.vLocation.X = upgradeCostTextField.vLocation.X + smallSpacing;
		upgradeCostAmountTextObj.vLocation.Y = upgradeCostTextField.vLocation.Y;
		upgradeCostIcon.vLocation.X = upgradeCostTextField.vLocation.X + (float)upgradeCostTextField.DrawRect.Width * upgradeCostTextField.scale + (float)upgradeCostIcon.DrawRect.Width * upgradeCostIcon.scale;
		upgradeCostIcon.vLocation.Y = upgradeCostTextField.vLocation.Y;
		upgradeCostTextObj.vLocation.X = upgradeCostTextField.vLocation.X - smallSpacing;
		upgradeCostTextObj.vLocation.Y = upgradeCostTextField.vLocation.Y;
		nextUpgradeDescriptorTextObj.vLocation.X = upgradeCostIcon.vLocation.X + (float)upgradeCostIcon.DrawRect.Width * upgradeCostIcon.scale * 0.5f;
		nextUpgradeDescriptorTextObj.vLocation.Y = upgradeCostTextField.vLocation.Y - (float)upgradeCostTextField.DrawRect.Height * upgradeCostTextField.scale - smallSpacing;
		tintPanel.vLocation.X = frame.vLocation.X;
		tintPanel.vLocation.Y = frame.vLocation.Y + frame.GetTotalHeight() * 0.385f;
	}

	public void UpdateGhostBankWindowFrame(float _deltaTime, Player _player, out bool _tappedHintButton, out bool _tappedPurchase)
	{
		numberLerperForCapacityAmount.UpdateNumberLerp(_deltaTime);
		numberLerperForAtRiskAmount.UpdateNumberLerp(_deltaTime);
		numberLerperForUpgradeCostAmount.UpdateNumberLerp(_deltaTime);
		numberLerperForSafeAmount.UpdateNumberLerp(_deltaTime);
		numberLerperForCurrentResourceAmount.UpdateNumberLerp(_deltaTime);
		capacityTextObj.UpdateColours(_deltaTime);
		atRiskAmountTextObj.UpdateColours(_deltaTime);
		upgradeCostAmountTextObj.UpdateColours(_deltaTime);
		safeResourceAmountTextObj.UpdateColours(_deltaTime);
		_tappedHintButton = hintButton.UpdateQuestionMarkButton(_player, Vector2.Zero);
		_tappedPurchase = false;
		if (info != null)
		{
			if (info.currentResourceCount >= info.upgradeCost)
			{
				purchaseUpgradeButton.SetToGreen();
				purchaseUpgradeButton.bActive = true;
				_tappedPurchase = purchaseUpgradeButton.IsClicked(_player.player.touchinput, Vector2.Zero);
			}
			else
			{
				purchaseUpgradeButton.SetToGreyedOut();
				purchaseUpgradeButton.bActive = false;
			}
		}
	}

	public void DrawGhostBankWindowFrame(SpriteBatch _targetSpriteBatch, Vector2 _offset)
	{
		Follow();
		frame.DrawFramebox(_targetSpriteBatch, _offset);
		tintPanel.Draw(_targetSpriteBatch, AssetContainer.UISheet, _offset);
		titleTextObj.DrawText(AssetContainer.PixelFont, _targetSpriteBatch, _offset, DrawWithDropShadow: false);
		hintButton.DrawQuestionMarkButton(_targetSpriteBatch, _offset);
		resourceVaultLevelTextObj.DrawText(AssetContainer.PixelFont, _targetSpriteBatch, _offset, DrawWithDropShadow: false);
		resourceVaultDescriptorTextObj.DrawText(AssetContainer.PixelFont, _targetSpriteBatch, _offset, DrawWithDropShadow: false);
		capacityDescriptorTextObj.DrawText(AssetContainer.PixelFont, _targetSpriteBatch, _offset, DrawWithDropShadow: false);
		capacityTextObj.DrawText(AssetContainer.PixelFont, _targetSpriteBatch, _offset, DrawWithDropShadow: false);
		atRiskDescriptorTextObj.DrawText(AssetContainer.PixelFont, _targetSpriteBatch, _offset, DrawWithDropShadow: false);
		atRiskAmountTextObj.DrawText(AssetContainer.PixelFont, _targetSpriteBatch, _offset, DrawWithDropShadow: false);
		safeResourceDescriptorTextObj.DrawText(AssetContainer.PixelFont, _targetSpriteBatch, _offset, DrawWithDropShadow: false);
		safeResourceAmountTextObj.DrawText(AssetContainer.PixelFont, _targetSpriteBatch, _offset, DrawWithDropShadow: false);
		nextUpgradeDescriptorTextObj.DrawText(AssetContainer.PixelFont, _targetSpriteBatch, _offset, DrawWithDropShadow: false);
		upgradeCostTextField.Draw(_targetSpriteBatch, AssetContainer.UISheet, _offset);
		upgradeCostIcon.Draw(_targetSpriteBatch, AssetContainer.UISheet, _offset);
		upgradeCostTextObj.DrawText(AssetContainer.PixelFont, _targetSpriteBatch, _offset, DrawWithDropShadow: false);
		upgradeCostAmountTextObj.DrawText(AssetContainer.PixelFont, _targetSpriteBatch, _offset, DrawWithDropShadow: false);
		purchaseUpgradeButton.DrawButton(_targetSpriteBatch, _offset);
	}
}
