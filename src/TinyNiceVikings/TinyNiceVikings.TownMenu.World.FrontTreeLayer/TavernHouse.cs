using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu.ShortCuts;

namespace TinyNiceVikings.TownMenu.World.FrontTreeLayer;

internal class TavernHouse : GameObject
{
	private GameObject AnimatedTavernLight;

	private GameObject Light2;

	private Vector2 OffsetToCentre;

	internal static float TavernX = -1112f;

	public TavernHouse()
	{
		DrawRect = new Rectangle(939, 381, 53, 22);
		scale = SceneData.PixelScale;
		vLocation.X = -1112f;
		DrawOrigin.Y = DrawRect.Height - 3;
		SetZDepth(SceneData.ZDepthOfFrontTrees);
		OffsetToCentre = new Vector2((float)DrawRect.Width * scale * 0.5f, (float)DrawRect.Height * 0.5f * scale);
		Light2 = new GameObject();
		Light2.DrawRect = new Rectangle(939, 404, 53, 22);
		Light2.scale = SceneData.PixelScale;
		Light2.vLocation.X = -1112f;
		Light2.DrawOrigin.Y = DrawRect.Height - 3;
		Light2.SetZDepth(SceneData.ZDepthOfFrontTrees);
		AnimatedTavernLight = new GameObject();
		AnimatedTavernLight.DrawRect = new Rectangle(688, 637, 154, 83);
		AnimatedTavernLight.scale = scale;
		AnimatedTavernLight.SetDrawOriginToCentre();
		AnimatedTavernLight.vLocation.X = -1103f;
		AnimatedTavernLight.DrawOrigin.Y = (float)AnimatedTavernLight.DrawRect.Height - SceneData.FloorHeight + 8f;
		AnimatedTavernLight.SetZDepth(SceneData.ZDepthOfFrontTrees);
	}

	public void UpdateTavernHouse(float DeltaTime)
	{
		AlphaCycle(1.2f, 0.8f, 0.5f);
		UpdateColours(DeltaTime);
		Light2.AlphaCycle(0.5f, 0.5f, 0f);
		Light2.UpdateColours(DeltaTime);
	}

	public bool CheckTavernForClicks(Player player)
	{
		if (!CanOpen(player) || !(player.player.touchinput.ReleaseTapArray[0].X > 0f))
		{
			return false;
		}
		Vector2 vector = RenderMath.TranslateWorldOffsetDistanceToScreenSpace(AnimatedTavernLight);
		return MathStuff.CheckPointCollision(CollisionFromCentre: false, vector - AnimatedTavernLight.DrawOrigin * scale, scale, (int)((float)AnimatedTavernLight.DrawRect.Width * 1.5f), Sengine.ScreenRatioUpwardsMultiplier.Y * (float)AnimatedTavernLight.DrawRect.Height, player.player.touchinput.ReleaseTapArray[0]);
	}

	internal bool CanOpen(Player player)
	{
		return player.petinventory.IsShopOpen(player) && menuStateManager.menustate == MenuState.TownHub && !FlagSettings.HideTavernLadyText && !ShortCutmanager.IsInShop && Math.Abs(Sengine.WorldOriginandScale.X - Sengine.TargetWorldOriginandScale.X) < 15f;
	}

	internal Rectangle GetFocusScreenRect()
	{
		RenderMath.TranslateWorldOffsetDistanceToScreenSpace(AnimatedTavernLight, out var TopLeft, out var BottomRight);
		return new Rectangle((int)TopLeft.X, (int)TopLeft.Y, (int)(BottomRight.X - TopLeft.X), (int)(BottomRight.Y - TopLeft.Y));
	}

	public void DrawTavernHouse(SpriteBatch pointspritebatch)
	{
		AnimatedTavernLight.WorldOffsetDistanceDraw(pointspritebatch, AssetContainer.SpriteSheet, CheckCull: false);
		WorldOffsetDistanceDraw(pointspritebatch, AssetContainer.SpriteSheet, CheckCull: false);
		Light2.WorldOffsetDistanceDraw(pointspritebatch, AssetContainer.SpriteSheet, CheckCull: false);
	}
}
