using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.Game.EnemyAttacks;

internal class UpwardFireBall : AnimatedGameObject
{
	private Vector2 LaunchSpeed;

	private float Speed;

	private bool HasMovedToFrontLayer;

	public UpwardFireBall()
	{
		bActive = false;
		DrawRect = new Rectangle(172, 43, 7, 15);
		scale = SceneData.PixelScale;
		SetUpAnimation(DrawRect, 4, StartOnRandomFrame: true, 0.03f, 0.09f, Game1.Rnd);
		DrawOrigin = new Vector2(3.5f, 3.5f);
		Speed = Game1.Rnd.Next(200, 150);
		HasMovedToFrontLayer = false;
	}

	public void SpawnUpwardsFireBall(float DeltaTime)
	{
		bActive = true;
		HasMovedToFrontLayer = false;
	}

	public void UpdateUpwardFireBall()
	{
		HasMovedToFrontLayer = true;
	}

	public void DrawUpwardFireBall(SpriteBatch pointspritebatch)
	{
		WorldOffsetDistanceDraw(pointspritebatch, AssetContainer.vikingIslands, CheckCull: false);
	}
}
