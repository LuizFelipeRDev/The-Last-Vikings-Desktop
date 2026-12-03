using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.VikingCharacters.CharacterManager.ShopKeepers;

namespace TinyNiceVikings.Game.Tutorial.TeachRowing;

internal class FlyingLady : AnimatedGameObject
{
	private int FlapCounter;

	private float SpeedMultiplier;

	public FlyingLady()
	{
		scale = SceneData.PixelScale;
		DrawRect = OptionsLady.baseFlyingRect;
		SetUpAnimation(DrawRect, 4, StartOnRandomFrame: true, 0.1f, 0.1f, Game1.Rnd);
		FlapCounter = Game1.Rnd.Next(2, 5);
	}

	public void UpdateFlyingLady(float DeltaTime)
	{
		if (UpdateAnimation(DeltaTime))
		{
			FlapCounter--;
			if (FlapCounter <= 0)
			{
				AnimationFrameRate = Game1.Rnd.Next(8, 30);
				AnimationFrameRate *= 0.01f;
				FlapCounter = Game1.Rnd.Next(2, 5);
			}
		}
	}

	public void DrawFlyingLady(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, AssetContainer.PeopleSheet, Offset);
	}
}
