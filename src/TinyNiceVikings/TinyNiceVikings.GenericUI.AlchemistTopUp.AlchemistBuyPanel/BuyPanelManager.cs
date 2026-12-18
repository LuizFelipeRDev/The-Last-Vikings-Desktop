using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using Spring.Comms;
using TinyNiceVikings.Annalytics.gpgs;

namespace TinyNiceVikings.GenericUI.AlchemistTopUp.AlchemistBuyPanel;

internal class BuyPanelManager
{
	private AlchemistInfoButtons alchemistbuttons;

	private GenericFrame_Revised genericframe;

	private Vector2 Offset;

	private LerpHandler_Float lerper;

	private Vector2 FranePos;

	private HackSilver hacksilver;

	private DescriptionOfAlchem buyitdesc;

	private bool HasSpent;

	private bool CanAfford;

	private GameObject ExtraHeading;

	private string ExtraHeadingText;

	private string ExtraTextTwo;

	private string ExtraTextThree;

	public BuyPanelManager(bool _CanAfford)
	{
		CanAfford = _CanAfford;
		HasSpent = false;
		FranePos = new Vector2(800f, 140f);
		genericframe = new GenericFrame_Revised(400f, 400f, FranePos, 0f, 0f, MiddleIsBlack: false, SetAlphaToFull: true);
		alchemistbuttons = new AlchemistInfoButtons(CanAfford, SpringCommManager.Singleton.ConnectedToServer);
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, 500f, 0f, 3f);
		Offset = new Vector2(lerper.Value, 100f);
		hacksilver = new HackSilver(3f);
		hacksilver.vLocation = new Vector2(0f, 245f);
		buyitdesc = new DescriptionOfAlchem(CanAfford);
		ExtraHeading = new GameObject();
		ExtraHeading.SetAllColours(ColourData.MainRed);
		ExtraHeading.scale = AssetContainer.TextScaleFour;
		ExtraHeading.vLocation = new Vector2(512f, 50f);
		ExtraHeadingText = Localization.GetText(458);
		ExtraTextTwo = Localization.GetText(459);
	}

	public void BegindExit()
	{
		lerper.SetLerp(SetStartingSize: false, 0f, 500f, 3f);
	}

	public void AddKeyboardFocusTargets(List<KeyboardFocusTarget> targets)
	{
		Offset = new Vector2(lerper.Value, 100f);
		if (Offset.X != 0f)
		{
			return;
		}
		alchemistbuttons.AddKeyboardFocusTargets(Offset + FranePos, targets);
	}

	public bool UpdateBuyPanelManager(float DeltaTime, Player player, bool CanAfford, out bool ForceExit)
	{
		bool result = false;
		ForceExit = false;
		lerper.UpdateLerpHandler(DeltaTime);
		Offset = new Vector2(lerper.Value, 100f);
		genericframe.UpdateGenericFrame_Revised(DeltaTime);
		if (alchemistbuttons.UpdateAlchemistInfoButtons(player, DeltaTime, Offset + FranePos) && Offset.X == 0f)
		{
			if (CanAfford)
			{
				if (!HasSpent && player.inventory.Spc(AlchemistTopUpButton.acdc.GetHCS(), Gpgs_SoftCurrency.GetLocationOfSpendToPCSource(AlchemistTopUpButton.acdc.spendloc)))
				{
					player.inventory.AddLootFromAlchemist(AlchemistTopUpButton.acdc.lootlist, AlchemistTopUpButton.acdc.GetSpendLoc(), player.pvp_ticketsystem);
					result = true;
					AlchemistTopUpButton.MadePurchase = true;
					AlchemistTopUpButton.ForceResetViewNow = true;
					AlchemistTopUpButton.ForcePress = true;
					AlchemistTopUpButton.UsedHS = true;
				}
			}
			else
			{
				AlchemistTopUpButton.ForceIAPPopUp = true;
				ForceExit = true;
			}
		}
		hacksilver.UpdateHackSilver(DeltaTime);
		buyitdesc.UpdateDescriptionOfAlchem();
		return result;
	}

	public void DrawBuyPanelManager(SpriteBatch pointspritebatch)
	{
		TextFunctions.DrawJustifiedText(ExtraHeadingText, ExtraHeading.scale, ExtraHeading.vLocation + new Vector2(0f, 0f - lerper.Value), ExtraHeading.GetColour(), ExtraHeading.fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch);
		TextFunctions.DrawJustifiedText(ExtraTextTwo, ExtraHeading.scale, ExtraHeading.vLocation + new Vector2(0f, 0f - lerper.Value + 35f * Sengine.ScreenRatioUpwardsMultiplier.Y), ExtraHeading.GetColour(), ExtraHeading.fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch);
		genericframe.DrawGenericFrame_Revised(pointspritebatch, Offset);
		if (CanAfford)
		{
			hacksilver.DrawHackSilver(pointspritebatch, Offset + FranePos);
		}
		alchemistbuttons.DrawUITextButton(pointspritebatch, Offset + FranePos);
		buyitdesc.DrawDescriptionOfAlchem(pointspritebatch, Offset + FranePos);
	}
}
