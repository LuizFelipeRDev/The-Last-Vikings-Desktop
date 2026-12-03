using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.LootUsage;
using TinyNiceVikings.TownMenu.RoutePicker;

namespace TinyNiceVikings.TownMenu.LootVault.LootLayout;

internal class LootItem : GameObject
{
	public LootType This_loottype;

	private Vector2Int OriginalLocation;

	private Vector2Int CurrentSlotLocationLocation;

	private Vector2 TargetLocation;

	private float Speed;

	private float DestructionDelay;

	private bool IsWaitingToBeDestroyed;

	public bool IsDestroyed;

	private LootItemGhostComponent ghostComponent;

	private bool isGhost;

	public bool HasGhostComponent => ghostComponent != null;

	public bool IsGhost => isGhost;

	public LootItem(LootType loottype, Vector2Int Location)
	{
		This_loottype = loottype;
		IsDestroyed = false;
		scale = SceneData.PixelScale;
		OriginalLocation = new Vector2Int(Location.X, Location.Y);
		CurrentSlotLocationLocation = new Vector2Int(OriginalLocation.X, OriginalLocation.Y);
		switch (Game1.Rnd.Next(0, 8))
		{
		case 0:
			DrawRect = new Rectangle(959, 258, 16, 16);
			break;
		case 1:
			DrawRect = new Rectangle(976, 258, 16, 16);
			break;
		case 2:
			DrawRect = new Rectangle(993, 258, 16, 16);
			break;
		case 3:
			DrawRect = new Rectangle(959, 275, 16, 16);
			break;
		case 4:
			DrawRect = new Rectangle(976, 275, 16, 16);
			break;
		case 5:
			DrawRect = new Rectangle(993, 275, 16, 16);
			break;
		case 6:
			DrawRect = new Rectangle(959, 292, 16, 16);
			break;
		case 7:
			DrawRect = new Rectangle(976, 292, 16, 16);
			break;
		default:
			DrawRect = new Rectangle(993, 292, 16, 16);
			break;
		}
		SetDrawOriginToCentre();
		SetZDepth(SceneData.ZDepthOfVaultLoot);
		int num = 4;
		int num2 = 2;
		float num3 = SceneData.XPositionForLeftPointOVaultToot;
		if (RouteSelectionManager.currentlyselectedRoute == Route.MultiPlayer)
		{
			num3 = SceneData.XPositionForLeftPointOVaultLoot_PVP;
		}
		vLocation = new Vector2(num3 + (float)(DrawRect.Width + num) * scale * (float)Location.X / ZDepth_Inverted, 0f - (float)DrawRect.Height * scale * Sengine.ScreenRatioUpwardsMultiplier.Y * (float)Location.Y);
		vLocation.X += (float)Game1.Rnd.Next(-num2, num2) * scale / ZDepth_Inverted;
		DrawOrigin.Y = DrawRect.Height;
		TargetLocation = vLocation;
	}

	public void SetAsGhost(bool Instant, int Index)
	{
		Rectangle ghostDrawRect = new Rectangle(DrawRect.X - 292, DrawRect.Y + 80, DrawRect.Width, DrawRect.Height);
		Rectangle whiteFlashDrawRect = new Rectangle(DrawRect.X - 292, 389, DrawRect.Width, DrawRect.Height);
		ghostComponent = new LootItemGhostComponent(whiteFlashDrawRect, ghostDrawRect, DrawOrigin, scale, base.Z_Depth, (float)Index * 0.15f, Instant);
		isGhost = true;
	}

	public void UnsetAsGhost(bool Instant)
	{
		if (HasGhostComponent)
		{
			ghostComponent.FadeOut(Instant);
		}
		isGhost = false;
	}

	public void DestroyThisPiece()
	{
		IsWaitingToBeDestroyed = true;
		DestructionDelay = Game1.Rnd.Next(0, 400);
		if (DestructionDelay < 280f)
		{
			DestructionDelay = Game1.Rnd.Next(0, 100);
			DestructionDelay *= 0.01f;
		}
		else if (DestructionDelay < 350f)
		{
			DestructionDelay = Game1.Rnd.Next(100, 200);
			DestructionDelay *= 0.01f;
		}
		else
		{
			DestructionDelay = Game1.Rnd.Next(200, 300);
			DestructionDelay *= 0.01f;
		}
	}

	public void UpdateLootItemGhostComponent(float _deltaTime)
	{
		if (HasGhostComponent)
		{
			ghostComponent.UpdateLootItemGhostComponent(_deltaTime);
		}
	}

	public bool UpdateLootItemForExplodionLoot(float DeltaTime, List<LootItem> lootitems)
	{
		bool result = false;
		if (!IsDestroyed)
		{
			if (IsWaitingToBeDestroyed)
			{
				DestructionDelay -= DeltaTime;
				if (DestructionDelay < 0f)
				{
					IsWaitingToBeDestroyed = false;
					result = true;
					SetAlpha(AlphaTargetOnly: true, 0.2f, 1f, 0f);
					foreach (LootItem lootitem in lootitems)
					{
						if (lootitem != this && lootitem.OriginalLocation.X == OriginalLocation.X && lootitem.CurrentSlotLocationLocation.Y > CurrentSlotLocationLocation.Y)
						{
							lootitem.CurrentSlotLocationLocation.Y++;
							lootitem.TargetLocation.Y += (float)DrawRect.Height * scale;
						}
					}
				}
			}
			if (vLocation != TargetLocation)
			{
				Speed += DeltaTime * 1000f;
				vLocation.Y += Speed * DeltaTime;
				if (vLocation.Y > TargetLocation.Y)
				{
					vLocation = TargetLocation;
					Speed = 0f;
				}
			}
			UpdateColours(DeltaTime);
			if (fAlpha == 0f)
			{
				IsDestroyed = false;
			}
		}
		return result;
	}

	public void DrawLootItem(SpriteBatch pointspritebatch)
	{
		if (!IsGhost || (HasGhostComponent && !ghostComponent.IsWhiteFlashEffectPastPeak()))
		{
			WorldOffsetDistanceDraw(pointspritebatch, AssetContainer.SpriteSheet, CheckCull: true, UseZDepthForScale: false, XOnly: true);
		}
		if (HasGhostComponent)
		{
			ghostComponent.DrawLootItemGhostComponent(pointspritebatch, vLocation);
		}
	}
}
