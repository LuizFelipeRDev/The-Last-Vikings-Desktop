using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.Font;
using TinyNiceVikings.LootUsage;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.GenericUI;

internal class GenericBuyText : GameObject
{
	public int Cost;

	private int PlayerGold;

	public bool CanAfford;

	private LerpHandler_Float lerper;

	private bool CyclingToNewView;

	private string textstring;

	private bool UsingCOinsForCost_NotLoot;

	private LootList LootlistAsCost;

	private GameObject Frame;

	public bool AtMax;

	public GenericBuyText(int GoldCoinCost, Player player)
	{
		MakeFrame();
		UsingCOinsForCost_NotLoot = true;
		CyclingToNewView = false;
		Cost = GoldCoinCost;
		SetUp();
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, 0f, 1f, 3f);
		CheckCost(player);
	}

	public GenericBuyText(LootList costAsLootList, Player player)
	{
		MakeFrame();
		LootlistAsCost = costAsLootList;
		CyclingToNewView = false;
		Cost = 0;
		UsingCOinsForCost_NotLoot = false;
		CheckCost(player);
		SetUp();
	}

	public void SetToMax()
	{
		CanAfford = false;
		AtMax = true;
		textstring = Localization.GetText(1572);
		SetAllColours(ColourData.PaleBrownTextColourForRouteIcons.X, ColourData.PaleBrownTextColourForRouteIcons.Y, ColourData.PaleBrownTextColourForRouteIcons.Z);
	}

	public void SetToLocked()
	{
		CanAfford = false;
		AtMax = true;
		textstring = Localization.GetText(430);
		SetAllColours(ColourData.BrownTextColour.X * 0.5f, ColourData.BrownTextColour.Y * 0.5f, ColourData.BrownTextColour.Z * 0.5f);
	}

	private void MakeFrame()
	{
		Frame = new GameObject();
		Frame.scale = SceneData.PixelScale;
		Frame.DrawRect = new Rectangle(968, 659, 23, 11);
		Frame.SetDrawOriginToCentre();
	}

	private void SetUp()
	{
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, 0f, 1f, 3f);
	}

	public void CheckCost(Player player)
	{
		if (UsingCOinsForCost_NotLoot)
		{
			if (Cost <= player.inventory.GetItemCount(LootType.Gold))
			{
				CanAfford = true;
			}
			else
			{
				CanAfford = false;
			}
		}
		else
		{
			CanAfford = player.inventory.CanPlayerAffordThs(LootlistAsCost);
		}
		if (CanAfford)
		{
			textstring = Localization.GetText(430);
			SetAllColours(0.3f, 0.9f, 0.3f);
		}
		else
		{
			SetAllColours(0.9f, 0.3f, 0.3f);
			textstring = Localization.GetText(430);
		}
	}

	public void UpdateGenericBuyText(float DeltaTime, Player player)
	{
		if (player.inventory.GetItemCount(LootType.Gold) != PlayerGold)
		{
			if (!CanAfford)
			{
				if (Cost <= player.inventory.GetItemCount(LootType.Gold))
				{
					BeginCycle();
				}
			}
			else if (Cost > player.inventory.GetItemCount(LootType.Gold))
			{
				BeginCycle();
			}
		}
		lerper.UpdateLerpHandler(DeltaTime);
		if (CyclingToNewView && lerper.TargetValue == lerper.Value)
		{
			CyclingToNewView = false;
			lerper.SetLerp(SetStartingSize: true, 0f, 1f, 3f);
			CheckCost(player);
		}
	}

	private void BeginCycle()
	{
		CyclingToNewView = true;
		lerper.SetLerp(SetStartingSize: true, 1f, 0f, 3f, ForceResetSpeed: true);
	}

	public void DoPopScale()
	{
		lerper.SetLerp(SetStartingSize: true, 1.3f, 1f, 3f, ForceResetSpeed: true);
	}

	public void DrawBuyText(SpriteBatch pointspritebatch, Vector2 Location)
	{
		Frame.Draw(pointspritebatch, AssetContainer.UISheet, Location);
		TextFunctions.DrawJustifiedText(textstring, 4f * lerper.Value * FontHolder.PixelFontScaleMod, Location + new Vector2(0f, 3f), GetColour(), fAlpha, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: false, Uppercase: true);
	}
}
