using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu.AnimatedBitsManagement;

namespace TinyNiceVikings.TownMenu.PotionTavern;

internal class PotionTavernDecoBits
{
	private List<AnimatedBit> animatedbits;

	public PotionTavernDecoBits()
	{
		animatedbits = new List<AnimatedBit>();
		Rectangle baseAnimationRectangle = new Rectangle(346, 787, 53, 53);
		Vector2 position = new Vector2(317f, Sengine.ReferenceScreenRes.Y - 285f * Sengine.ScreenRatioUpwardsMultiplier.Y - SceneData.FloorHeight * SceneData.PixelScale);
		AnimatedBit item = new AnimatedBit(position, baseAnimationRectangle, AssetContainer.UISheetTwo, 3, 0.2f, IsInWorldSpace: false, 0.3f);
		animatedbits.Add(item);
		baseAnimationRectangle = new Rectangle(346, 787, 53, 53);
		position = new Vector2(521f, Sengine.ReferenceScreenRes.Y - 285f * Sengine.ScreenRatioUpwardsMultiplier.Y - SceneData.FloorHeight * SceneData.PixelScale);
		item = new AnimatedBit(position, baseAnimationRectangle, AssetContainer.UISheetTwo, 3, 0.2f, IsInWorldSpace: false, 0.3f);
		animatedbits.Add(item);
		baseAnimationRectangle = new Rectangle(346, 787, 53, 53);
		position = new Vector2(725f, Sengine.ReferenceScreenRes.Y - 285f * Sengine.ScreenRatioUpwardsMultiplier.Y - SceneData.FloorHeight * SceneData.PixelScale);
		item = new AnimatedBit(position, baseAnimationRectangle, AssetContainer.UISheetTwo, 3, 0.2f, IsInWorldSpace: false, 0.3f);
		animatedbits.Add(item);
		baseAnimationRectangle = new Rectangle(346, 841, 342, 183);
		position = new Vector2(Sengine.ReferenceScreenRes.X / 2f, (float)(baseAnimationRectangle.Height - 10) * SceneData.PixelScale);
		item = new AnimatedBit(position, baseAnimationRectangle, AssetContainer.UISheetTwo, 1, 0.2f, IsInWorldSpace: false, 0.3f);
		animatedbits.Add(item);
		foreach (AnimatedBit animatedbit in animatedbits)
		{
			animatedbit.scale = SceneData.PixelScale;
		}
	}

	public void UpdatePotionTavernDecoBits(float DeltaTime)
	{
		foreach (AnimatedBit animatedbit in animatedbits)
		{
			animatedbit.UpdateAnimatedBit(DeltaTime);
		}
	}

	public void DrawPotionTavernDecoBits(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		foreach (AnimatedBit animatedbit in animatedbits)
		{
			animatedbit.DrawAnimatedBit(pointspritebatch, Offset);
		}
	}
}
