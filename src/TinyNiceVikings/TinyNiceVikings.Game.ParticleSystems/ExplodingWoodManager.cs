using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Particles;
using TinyNiceVikings.Game.WaterSplashSystem;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.Game.ParticleSystems;

internal sealed class ExplodingWoodManager
{
	private Vector2 GRAVITY = new Vector2(0f, 1f);

	private const float MIN_SPEED = 400f;

	private const float MAX_SPEED = 500f;

	private const int POOL_SIZE = 100;

	private static ExplodingWoodManager instance = null;

	private ExplodingThing[] explodingThings;

	private float[] waterLevel;

	private int currentIndexToSpawn = 0;

	private Texture2D woodTexture;

	public static ExplodingWoodManager GetInstance()
	{
		if (instance == null)
		{
			instance = new ExplodingWoodManager();
		}
		return instance;
	}

	public ExplodingWoodManager()
	{
		waterLevel = new float[100];
		explodingThings = new ExplodingThing[100];
		for (int i = 0; i < explodingThings.Length; i++)
		{
			ParticleData.SPRITE type = (ParticleData.SPRITE)Game1.Rnd.Next(16);
			explodingThings[i] = new ExplodingThing(ParticleData.GetRectangle(type), Game1.Rnd, IsAnimating: true, 0f, 1);
			explodingThings[i].SetDrawOriginToCentre();
		}
		woodTexture = ParticleData.GetTexture(ParticleData.SPRITE.WOOD_0);
	}

	public void Spawn(Vector2 worldspacePos, float _waterlevel, int count = 20)
	{
		float num = SceneData.PixelScale * 0.5f;
		for (int i = 0; i < count; i++)
		{
			if (!explodingThings[currentIndexToSpawn].bActive)
			{
				waterLevel[currentIndexToSpawn] = _waterlevel;
				explodingThings[currentIndexToSpawn].SpawnExplodingShit(worldspacePos, GRAVITY, Game1.Rnd, num, num, 400f, 500f, 400f, -200, -100, -50, 80);
				currentIndexToSpawn++;
				currentIndexToSpawn %= explodingThings.Length;
			}
		}
	}

	public void UpdateExplodingWoodManager(float DeltaTime)
	{
		DeltaTime *= 2f;
		for (int i = 0; i < explodingThings.Length; i++)
		{
			ExplodingThing explodingThing = explodingThings[i];
			explodingThing.updateExplodingShit(DeltaTime);
			explodingThing.UpdateAnimation(DeltaTime);
			if (explodingThing.vLocation.Y > waterLevel[i] && explodingThing.bActive)
			{
				explodingThing.bActive = false;
				WaterSplashManagerWorld.Singleton.CreateWaterSplash(explodingThing.vLocation);
			}
		}
	}

	public void DrawExplodingWoodManager(SpriteBatch pointspritebatch)
	{
		ExplodingThing[] array = explodingThings;
		foreach (ExplodingThing explodingThing in array)
		{
			if (explodingThing.bActive)
			{
				explodingThing.WorldOffsetDraw(pointspritebatch, woodTexture);
			}
		}
	}
}
