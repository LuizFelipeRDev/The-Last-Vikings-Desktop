using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter;
using SEngine;
using TinyNiceVikings.ExplodingFrontParticles;
using TinyNiceVikings.TownMenu.Army;
using TinyNiceVikings.VikingCharacters;

namespace TinyNiceVikings.TownMenu.Recruitment.Recruitment;

internal class NewVikingManager
{
	private static Character nextviking;

	public Vector2 Location;

	private LerpHandler_Float lerper;

	public NewVikingManager(float FrameTopLocation)
	{
		if (nextviking == null)
		{
			nextviking = GetViking.GetRandomViking(SceneData.PixelScale, useWorldOffsetDraw: false);
		}
		nextviking.vLocation = new Vector2(1110f, FrameTopLocation + 170f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		Location = nextviking.vLocation;
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, 1f, 1f, 3f);
	}

	public void BuyViking(Vector2 Offset, PopOutVikingManager popoutvikingmanager)
	{
		nextviking.vLocation += Offset;
		popoutvikingmanager.AddViking(nextviking);
		ExplodingCoinsManager.instance.Spawn(ParticleData.SPRITE.COIN, nextviking.vLocation);
		nextviking = GetViking.GetRandomViking(SceneData.PixelScale, useWorldOffsetDraw: false);
		nextviking.vLocation = Location;
		lerper.SetLerp(SetStartingSize: true, 0f, 1f, 1f);
	}

	public void updateNewVikingManager(float DeltaTime, TownArmyManager townarmymanager)
	{
		lerper.UpdateLerpHandler(DeltaTime);
	}

	public void DrawNewVikingManager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		nextviking.scale = lerper.Value * SceneData.PixelScale;
		nextviking.DrawCharacter(pointspritebatch, AssetContainer.PeopleSheet, Offset);
		nextviking.scale = SceneData.PixelScale;
	}
}
