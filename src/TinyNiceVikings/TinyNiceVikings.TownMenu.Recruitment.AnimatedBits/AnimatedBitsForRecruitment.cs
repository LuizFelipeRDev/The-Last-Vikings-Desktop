using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu.AnimatedBitsManagement;

namespace TinyNiceVikings.TownMenu.Recruitment.AnimatedBits;

internal class AnimatedBitsForRecruitment
{
	private List<AnimatedBit> animatedbits;

	public AnimatedBitsForRecruitment()
	{
		animatedbits = new List<AnimatedBit>();
		Rectangle baseAnimationRectangle = new Rectangle(864, 539, 47, 69);
		Vector2 position = new Vector2(280f, Sengine.ReferenceScreenRes.Y - SceneData.FloorHeight * SceneData.PixelScale);
		AnimatedBit item = new AnimatedBit(position, baseAnimationRectangle, AssetContainer.UISheet, 3, 0.2f, IsInWorldSpace: false, 0.3f);
		animatedbits.Add(item);
		foreach (AnimatedBit animatedbit in animatedbits)
		{
			animatedbit.scale = SceneData.PixelScale;
		}
	}

	public void UpdateAnimatedBitsForRecruitment(float DeltaTime)
	{
		foreach (AnimatedBit animatedbit in animatedbits)
		{
			animatedbit.UpdateAnimatedBit(DeltaTime);
		}
	}

	public void DrawAnimatedBitsForRecruitment(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		foreach (AnimatedBit animatedbit in animatedbits)
		{
			animatedbit.DrawAnimatedBit(pointspritebatch, Offset);
		}
	}
}
