using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.LootVault.LootLayout;

internal class LootExplodeEffect : AnimatedGameObject
{
	public LootExplodeEffect()
	{
		bActive = false;
		scale = SceneData.PixelScale * 1.5f;
		Rectangle rootAnimationRectangle = new Rectangle(801, 151, 19, 22);
		SetUpAnimation(rootAnimationRectangle, 4, StartOnRandomFrame: false, 0.1f, 0.2f, Game1.Rnd);
		SetDrawOriginToCentre();
	}

	public bool TryToSpawnExplosion(Vector2 Position, float _ZDepth)
	{
		bool result = false;
		if (!bActive)
		{
			CameraShake.BeginCameraShake(Game1.Rnd, 0.2f, 0.4f, Vertical: true, Lateral: true, 1.3f);
			vLocation = Position;
			bActive = true;
			result = true;
			SetUpAnimation(new Rectangle(801, 151, 19, 22), 4, StartOnRandomFrame: false, 0.05f, 0.1f, Game1.Rnd);
			SetZDepth(_ZDepth);
			SetDrawOriginToCentre();
			PlayOnlyOnce = true;
		}
		return result;
	}

	public void UpdateLootExplodeEffect(float DeltaTime)
	{
		if (bActive && UpdateAnimation(DeltaTime))
		{
			bActive = false;
		}
	}

	public void DrawLootExplodeEffect(SpriteBatch pointspritebatch)
	{
		if (bActive)
		{
			WorldOffsetDistanceDraw(pointspritebatch, AssetContainer.SpriteSheet2, CheckCull: false);
		}
	}
}
