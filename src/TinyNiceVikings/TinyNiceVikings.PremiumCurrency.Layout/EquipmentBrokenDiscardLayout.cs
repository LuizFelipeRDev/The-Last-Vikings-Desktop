using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Input;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.PremiumCurrency.Layout.equipment;
using TinyNiceVikings.PremiumCurrency.Strings;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.TownMenu.Recruitment.CurrentWeapons;
using TinyNiceVikings.Utility;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings.PremiumCurrency.Layout;

internal class EquipmentBrokenDiscardLayout : BaseLayout
{
	private const float DESCRIPTION_OFFSET_X = 200f;

	private const float DESCRIPTION_OFFSET_Y = 70f;

	private UILabelAndCounter durabilityCount = null;

	private WeaponPanel weaponPanel;

	private FrameSpecialStringPlacementManager descriptionObj;

	private int WeaponID = 0;

	private int weaponDurability = 0;

	private int totalDurability = 0;

	private UIButton backButton = null;

	private UIButton yesButton = null;

	public EquipmentBrokenDiscardLayout(int _weaponSlotIndex, Player player)
	{
		WeaponID = _weaponSlotIndex;
		frameBox = new UITiledFramebox(6, 4, SceneData.PixelScale);
		frameBox.vLocation = CommonData.FrameboxInitialPosTopOfScreen;
		initialYValue = frameBox.vLocation.Y;
		frameBox.title = "EQUIPMENT INFO";
		WeaponData.GetWeaponRepairCost(LayoutSharedData.weaponRef, out LayoutSharedData.goldToSpend, out LayoutSharedData.hacksilverToSpend);
		weaponPanel = new WeaponPanel();
		weaponPanel.vLocation.X = (0f - frameBox.GetTotalWidth()) / 2f + 60f;
		weaponPanel.vLocation.Y = -110f * Sengine.ScreenRatioUpwardsMultiplier.Y;
		weaponPanel.SetWeapon(LayoutSharedData.weaponRef, WeaponIconStatus.Broken);
		weaponDurability = 0;
		totalDurability = WeaponData.GetNumberOfBattlesThisWeaponSurvivesFor(LayoutSharedData.weaponRef);
		durabilityCount = new UILabelAndCounter("Durability");
		durabilityCount.vLocation.X = -25f;
		durabilityCount.vLocation.Y = -100f * Sengine.ScreenRatioUpwardsMultiplier.Y;
		durabilityCount.currentCount = weaponDurability;
		durabilityCount.totalCount = totalDurability;
		List<SpecialString> strings = SpecialStringUtil.ConvertNormalStringsToSpecialStrings(StringData.EQUIPMENT_DISCARD_BROKEN, CommonData.FrameTextOrangeColor, "left");
		descriptionObj = new FrameSpecialStringPlacementManager(strings, this, FrameSpecialStringPlacementManager.ALIGNMENT.LEFT, 70f, 200f);
		buttons = ButtonManager.CreateButtons(BUTTON_LAYOUT.BACK_AND_YES);
		backButton = buttons[0];
		yesButton = buttons[1];
	}

	public override BUTTON_RESULT UpdateButtons(float DeltaTime, Player player)
	{
		weaponPanel.UpdateWeaponPanel(DeltaTime);
		TouchInput touchinput = player.player.touchinput;
		if (backButton.IsClicked(touchinput, Vector2.Zero))
		{
			return BUTTON_RESULT.BACK;
		}
		if (yesButton.IsClicked(touchinput, Vector2.Zero))
		{
			return BUTTON_RESULT.SPECIAL_ACTION;
		}
		return BUTTON_RESULT.NONE;
	}

	public override void Draw(SpriteBatch pointspritebatch)
	{
		frameBox.DrawFramebox(pointspritebatch, Vector2.Zero);
		weaponPanel.DrawWeaponPanel(pointspritebatch, frameBox.vLocation);
		if (durabilityCount != null)
		{
			durabilityCount.DrawIconAndCounter(pointspritebatch, frameBox.vLocation);
		}
		descriptionObj.DrawStrings(pointspritebatch);
		ButtonManager.Draw(frameBox, pointspritebatch, BUTTON_LAYOUT.BACK_AND_YES, buttons);
	}
}
