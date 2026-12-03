using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Lerp;
using TinyNiceVikings.ExplodingFrontParticles;
using TinyNiceVikings.LootUsage;

namespace TinyNiceVikings.TownMenu.LootVault.GhostBank;

internal class GhostBankUIController
{
	private GhostBankPurchaseWindow purchaseWindow;

	private GhostBankPurchaseWindowHintManager purchaseWindowHintManager;

	private List<GhostBankResourceTab> resourceTabs;

	private LerpHandler_Float yLerperForPurchaseFrame;

	private PopLerper.OnReachedEndThisFrame onPurchaseWindowLerpOffReachedTargetLocation;

	private GameObject whiteFlash;

	private PopLerper whiteFlashAlphaLerper;

	internal static bool GhostVaultIsActive = false;

	internal static bool ForceGhistVaultTabsOffScreen = false;

	public GhostBankUIController(float _resourceTabScale, float _purchaseFrameScale, Player _player)
	{
		purchaseWindow = new GhostBankPurchaseWindow(_purchaseFrameScale);
		purchaseWindowHintManager = new GhostBankPurchaseWindowHintManager();
		resourceTabs = new List<GhostBankResourceTab>();
		yLerperForPurchaseFrame = new LerpHandler_Float();
		yLerperForPurchaseFrame.SetLerp(SetStartingSize: true, 0f - purchaseWindow.Height, 0f - purchaseWindow.Height, 0f);
		whiteFlash = new GameObject();
		whiteFlash.DrawRect = Game1.WHitePixelRect;
		whiteFlash.SetDrawOriginToCentre();
		whiteFlash.fAlpha = 0f;
		whiteFlash.vLocation.X = Sengine.ReferenceScreenRes.X * 0.5f;
		whiteFlash.vLocation.Y = Sengine.ReferenceScreenRes.Y * 0.5f;
		whiteFlashAlphaLerper = new PopLerper(0f, 0f, 0f);
		GhostBankResourceInfo info = GhostBankResourceInfo.GenerateGhostBankResourceInfo(LootType.Gold, _player);
		GhostBankResourceTab ghostBankResourceTab = new GhostBankResourceTab(_resourceTabScale, info);
		ghostBankResourceTab.vLocation = new Vector2(ghostBankResourceTab.xLerper.CurrentValue, Sengine.ReferenceScreenRes.Y * 0.15f);
		GhostBankResourceInfo info2 = GhostBankResourceInfo.GenerateGhostBankResourceInfo(LootType.Wood, _player);
		GhostBankResourceTab ghostBankResourceTab2 = new GhostBankResourceTab(_resourceTabScale, info2);
		ghostBankResourceTab2.vLocation = new Vector2(ghostBankResourceTab2.xLerper.CurrentValue, ghostBankResourceTab.vLocation.Y + ghostBankResourceTab.Height + 5f);
		GhostBankResourceInfo info3 = GhostBankResourceInfo.GenerateGhostBankResourceInfo(LootType.Cloth, _player);
		GhostBankResourceTab ghostBankResourceTab3 = new GhostBankResourceTab(_resourceTabScale, info3);
		ghostBankResourceTab3.vLocation = new Vector2(ghostBankResourceTab3.xLerper.CurrentValue, ghostBankResourceTab2.vLocation.Y + ghostBankResourceTab2.Height + 5f);
		GhostBankResourceInfo info4 = GhostBankResourceInfo.GenerateGhostBankResourceInfo(LootType.Nails, _player);
		GhostBankResourceTab ghostBankResourceTab4 = new GhostBankResourceTab(_resourceTabScale, info4);
		ghostBankResourceTab4.vLocation = new Vector2(ghostBankResourceTab4.xLerper.CurrentValue, ghostBankResourceTab3.vLocation.Y + ghostBankResourceTab3.Height + 5f);
		GhostBankResourceInfo info5 = GhostBankResourceInfo.GenerateGhostBankResourceInfo(LootType.Rope, _player);
		GhostBankResourceTab ghostBankResourceTab5 = new GhostBankResourceTab(_resourceTabScale, info5);
		ghostBankResourceTab5.vLocation = new Vector2(ghostBankResourceTab5.xLerper.CurrentValue, ghostBankResourceTab4.vLocation.Y + ghostBankResourceTab4.Height + 5f);
		resourceTabs.Add(ghostBankResourceTab);
		resourceTabs.Add(ghostBankResourceTab2);
		resourceTabs.Add(ghostBankResourceTab3);
		resourceTabs.Add(ghostBankResourceTab4);
		resourceTabs.Add(ghostBankResourceTab5);
		purchaseWindow.vLocationX = 90f + resourceTabs[0].Width * 0.5f + purchaseWindow.Width * 0.5f;
	}

	public void LerpOnResourceTabs()
	{
		for (int i = 0; i < resourceTabs.Count; i++)
		{
			resourceTabs[i].xLerper.Init(resourceTabs[i].xLerper.CurrentValue, 90f, 90f, 0.5f, 0.5f, 0.25f);
		}
	}

	public void LerpOffResourceTabs()
	{
		if (ForceGhistVaultTabsOffScreen)
		{
			ForceGhistVaultTabsOffScreen = false;
			for (int i = 0; i < resourceTabs.Count; i++)
			{
				resourceTabs[i].xLerper.Init(-200f, -200f, -200f, 0.5f, 0.5f, 0f);
			}
		}
		else
		{
			for (int j = 0; j < resourceTabs.Count; j++)
			{
				resourceTabs[j].xLerper.Init(resourceTabs[j].xLerper.CurrentValue + resourceTabs[j].xTargetOffsetFromDrag, -200f, -200f, 0.5f, 0.5f, 0f);
			}
		}
	}

	public void SetUpPurchaseWindow(bool _useNumberLerper)
	{
		GhostVaultIsActive = true;
		for (int i = 0; i < resourceTabs.Count; i++)
		{
			if (resourceTabs[i].isSelected)
			{
				purchaseWindow.SetUpFromResourceInfo(resourceTabs[i].info, _useNumberLerper);
				break;
			}
		}
	}

	public void SetUpAndLerpOnPurchaseWindow()
	{
		SetUpPurchaseWindow(_useNumberLerper: false);
		LerpOnPurchaseFrame();
	}

	public void LerpOnPurchaseFrame()
	{
		yLerperForPurchaseFrame.SetLerp(SetStartingSize: true, yLerperForPurchaseFrame.Value, purchaseWindow.Height * 0.5f + 20f, 3f);
	}

	public void LerpOffPurchaseFrame(PopLerper.OnReachedEndThisFrame _onComplete)
	{
		onPurchaseWindowLerpOffReachedTargetLocation = _onComplete;
		if (yLerperForPurchaseFrame.TargetValue > 0f)
		{
			GhostVaultIsActive = false;
			yLerperForPurchaseFrame.SetLerp(SetStartingSize: true, yLerperForPurchaseFrame.Value, (0f - purchaseWindow.Height) * 0.5f, 3f);
		}
	}

	public void UnselectAllTabs()
	{
		for (int i = 0; i < resourceTabs.Count; i++)
		{
			resourceTabs[i].SetSelected(_want: false);
		}
	}

	public void SetUpResourcesTabInfo(Player _player)
	{
		for (int i = 0; i < resourceTabs.Count; i++)
		{
			GhostBankResourceInfo info = GhostBankResourceInfo.GenerateGhostBankResourceInfo(resourceTabs[i].info.resourceKind, _player);
			resourceTabs[i].UpdateResourceInfo(info, _useNumberLerper: false);
		}
	}

	public void UpdateGhostBankWindow(float _deltaTime, Player _player)
	{
		purchaseWindowHintManager.UpdateGhostBankPurchaseWindowHintManager(_deltaTime, _player);
		if (purchaseWindowHintManager.IsActive)
		{
			return;
		}
		for (int i = 0; i < resourceTabs.Count; i++)
		{
			if (MenuPositionHandler.DragXOffsetFromNearestMenuLocation > 0f)
			{
				resourceTabs[i].xTargetOffsetFromDrag = 0f - (float)Math.Sqrt(MenuPositionHandler.DragXOffsetFromNearestMenuLocation * 4f);
			}
			else
			{
				resourceTabs[i].xTargetOffsetFromDrag = 0f;
			}
		}
		if (yLerperForPurchaseFrame.UpdateLerpHandler(_deltaTime) && onPurchaseWindowLerpOffReachedTargetLocation != null)
		{
			onPurchaseWindowLerpOffReachedTargetLocation();
			onPurchaseWindowLerpOffReachedTargetLocation = null;
		}
		whiteFlashAlphaLerper.OnUpdate(_deltaTime);
		purchaseWindow.UpdateGhostBankWindowFrame(_deltaTime, _player, out var _tappedHintButton, out var _tappedPurchase);
		if (_tappedHintButton)
		{
			purchaseWindowHintManager.Start();
			return;
		}
		if (_tappedPurchase)
		{
			for (int j = 0; j < resourceTabs.Count; j++)
			{
				if (!resourceTabs[j].isSelected)
				{
					continue;
				}
				if (_player.inventory.TryToPurchaseNextGhostBackUpgrade(resourceTabs[j].info.resourceKind, _player))
				{
					LootList.VallidateInvisibleCurrency(_player);
					GhostBankResourceInfo ghostBankResourceInfo = GhostBankResourceInfo.GenerateGhostBankResourceInfo(resourceTabs[j].info.resourceKind, _player);
					resourceTabs[j].UpdateResourceInfo(ghostBankResourceInfo, _useNumberLerper: false);
					purchaseWindow.SetUpFromResourceInfo(ghostBankResourceInfo, _useNumberLerper: false);
					SetUpPurchaseWindow(_useNumberLerper: false);
					whiteFlash.vLocation = resourceTabs[j].vLocationIncludingLerp;
					whiteFlashAlphaLerper.Init(0f, 1f, 0f, 0.4f, 0.2f, 0f);
					if (LootType.Gold == ghostBankResourceInfo.resourceKind)
					{
						ExplodingCoinsManager.instance.Spawn(ParticleData.SPRITE.COIN, purchaseWindow.PurchaseButtonPosition);
					}
					else if (ghostBankResourceInfo.resourceKind == LootType.Wood)
					{
						ExplodingCoinsManager.instance.Spawn(ParticleData.SPRITE.WOOD, purchaseWindow.PurchaseButtonPosition);
					}
					else if (LootType.Cloth == ghostBankResourceInfo.resourceKind)
					{
						ExplodingCoinsManager.instance.Spawn(ParticleData.SPRITE.CLOTH, purchaseWindow.PurchaseButtonPosition);
					}
					else if (LootType.Nails == ghostBankResourceInfo.resourceKind)
					{
						ExplodingCoinsManager.instance.Spawn(ParticleData.SPRITE.NAILS, purchaseWindow.PurchaseButtonPosition);
					}
					else
					{
						ExplodingCoinsManager.instance.Spawn(ParticleData.SPRITE.ROPE, purchaseWindow.PurchaseButtonPosition);
					}
					LiveStats.PlayerHasEarnedOrUsedResources = true;
					_player.SaveThisPlayer();
				}
				break;
			}
			return;
		}
		for (int k = 0; k < resourceTabs.Count; k++)
		{
			bool _tappedTab = false;
			resourceTabs[k].UpdateGhostBankResourceTab(_deltaTime, _player, out _tappedTab);
			if (!_tappedTab)
			{
				continue;
			}
			if (resourceTabs[k].isSelected)
			{
				for (int l = 0; l < resourceTabs.Count; l++)
				{
					resourceTabs[l].SetSelected(_want: false);
				}
				LerpOffPurchaseFrame(null);
				break;
			}
			for (int m = 0; m < k; m++)
			{
				resourceTabs[m].SetSelected(_want: false);
			}
			for (int n = k + 1; n < resourceTabs.Count; n++)
			{
				resourceTabs[n].SetSelected(_want: false);
			}
			resourceTabs[k].SetSelected(_want: true);
			LerpOffPurchaseFrame(SetUpAndLerpOnPurchaseWindow);
			break;
		}
		if (_player.player.touchinput.ReleaseTapArray[0].X > Sengine.ReferenceScreenRes.X * 0.2f)
		{
			for (int num = 0; num < resourceTabs.Count; num++)
			{
				resourceTabs[num].SetSelected(_want: false);
			}
			LerpOffPurchaseFrame(null);
		}
	}

	public void OnTappedUpgrade(GhostBankResourceTab _resourceTab, Player _player)
	{
		Console.WriteLine("tapped upgrade for: " + _resourceTab.info.resourceKind);
	}

	private void Follow()
	{
		purchaseWindow.vLocationY = yLerperForPurchaseFrame.Value;
	}

	public void DrawGhostBankWindow(SpriteBatch _targetSpriteBatch, Vector2 _offset)
	{
		Follow();
		purchaseWindow.DrawGhostBankWindowFrame(_targetSpriteBatch, _offset);
		for (int i = 0; i < resourceTabs.Count; i++)
		{
			resourceTabs[i].DrawGhostResourceTab(_targetSpriteBatch, _offset);
			if (resourceTabs[i].isSelected)
			{
				whiteFlash.fAlpha = whiteFlashAlphaLerper.CurrentValue;
				whiteFlash.Draw(_targetSpriteBatch, AssetContainer.SpriteSheet, Vector2.Zero, new Vector2(resourceTabs[i].Width, resourceTabs[i].Height));
			}
		}
		purchaseWindowHintManager.DrawGhostBankPurchaseWindowHintManager(_targetSpriteBatch);
	}
}
