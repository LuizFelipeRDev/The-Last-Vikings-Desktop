using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Particles;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.ExplodingFrontParticles;

internal sealed class ExplodingCoinsManager
{
	private Vector2 GRAVITY = new Vector2(0f, 1f);

	private const float MIN_SPEED = 700f;

	private const float MAX_SPEED = 800f;

	private const int POOL_SIZE = 100;

	public static ExplodingCoinsManager instance = null;

	private ExplodingThing[] explodingCoins;

	private ExplodingThing[] explodingWoods;

	private ExplodingThing[] explodingCloths;

	private ExplodingThing[] explodingNails;

	private ExplodingThing[] explodingRopes;

	private Texture2D coinTexture;

	private Texture2D woodTexture;

	private Texture2D clothTexture;

	private Texture2D nailTexture;

	private Texture2D ropeTexture;

	private int currentIndexToSpawn = 0;

	private bool Initialized = false;

	public static ExplodingCoinsManager GetInstance()
	{
		if (instance == null)
		{
			instance = new ExplodingCoinsManager();
		}
		return instance;
	}

	public void Init()
	{
		Initialized = true;
		ParticleData.RectTextureData data = ParticleData.GetData(ParticleData.SPRITE.COIN);
		ParticleData.RectTextureData data2 = ParticleData.GetData(ParticleData.SPRITE.WOOD);
		ParticleData.RectTextureData data3 = ParticleData.GetData(ParticleData.SPRITE.CLOTH);
		ParticleData.RectTextureData data4 = ParticleData.GetData(ParticleData.SPRITE.NAILS);
		ParticleData.RectTextureData data5 = ParticleData.GetData(ParticleData.SPRITE.ROPE);
		explodingCoins = new ExplodingThing[100];
		explodingWoods = new ExplodingThing[100];
		explodingCloths = new ExplodingThing[100];
		explodingNails = new ExplodingThing[100];
		explodingRopes = new ExplodingThing[100];
		for (int i = 0; i < explodingCoins.Length; i++)
		{
			explodingCoins[i] = new ExplodingThing(data.rect, Game1.Rnd, IsAnimating: true, data.frameInterval, data.frameCount);
		}
		for (int j = 0; j < explodingWoods.Length; j++)
		{
			explodingWoods[j] = new ExplodingThing(data2.rect, Game1.Rnd, IsAnimating: true, data2.frameInterval, data2.frameCount);
		}
		for (int k = 0; k < explodingCloths.Length; k++)
		{
			explodingCloths[k] = new ExplodingThing(data3.rect, Game1.Rnd, IsAnimating: true, data3.frameInterval, data3.frameCount);
		}
		for (int l = 0; l < explodingNails.Length; l++)
		{
			explodingNails[l] = new ExplodingThing(data4.rect, Game1.Rnd, IsAnimating: true, data4.frameInterval, data4.frameCount);
		}
		for (int m = 0; m < explodingRopes.Length; m++)
		{
			explodingRopes[m] = new ExplodingThing(data5.rect, Game1.Rnd, IsAnimating: true, data5.frameInterval, data5.frameCount);
		}
		coinTexture = data.texture;
		woodTexture = data2.texture;
		clothTexture = data3.texture;
		nailTexture = data4.texture;
		ropeTexture = data5.texture;
	}

	public void Spawn(ParticleData.SPRITE _spriteType, Vector2 screenspacePos, int count = 20)
	{
		float pixelScale = SceneData.PixelScale;
		for (int i = 0; i < count; i++)
		{
			ExplodingThing explodingThing = null;
			explodingThing = ((_spriteType == ParticleData.SPRITE.COIN) ? GetValidResource(explodingCoins) : ((ParticleData.SPRITE.WOOD == _spriteType) ? GetValidResource(explodingWoods) : ((ParticleData.SPRITE.CLOTH == _spriteType) ? GetValidResource(explodingCloths) : ((ParticleData.SPRITE.NAILS != _spriteType) ? GetValidResource(explodingRopes) : GetValidResource(explodingNails)))));
			if (explodingThing == null)
			{
				break;
			}
			explodingThing.SpawnExplodingShit(screenspacePos, GRAVITY, Game1.Rnd, pixelScale, pixelScale, 700f, 800f, 450f, -100, 0, -50, 50);
			currentIndexToSpawn++;
			currentIndexToSpawn %= explodingCoins.Length;
		}
	}

	private ExplodingThing GetValidResource(ExplodingThing[] pool)
	{
		ExplodingThing result = null;
		for (int num = pool.Length; num >= 0; num--)
		{
			ExplodingThing explodingThing = pool[currentIndexToSpawn];
			currentIndexToSpawn++;
			currentIndexToSpawn %= pool.Length;
			if (!explodingThing.bActive)
			{
				result = explodingThing;
				break;
			}
		}
		return result;
	}

	public void Update(float DeltaTime)
	{
		if (!Initialized)
		{
			return;
		}
		ExplodingThing[] array = explodingCoins;
		foreach (ExplodingThing explodingThing in array)
		{
			explodingThing.updateExplodingShit(DeltaTime);
			explodingThing.UpdateAnimation(DeltaTime);
			if (explodingThing.vLocation.Y > Sengine.ReferenceScreenRes.Y + 20f)
			{
				explodingThing.bActive = false;
			}
		}
		ExplodingThing[] array2 = explodingWoods;
		foreach (ExplodingThing explodingThing2 in array2)
		{
			explodingThing2.updateExplodingShit(DeltaTime);
			explodingThing2.UpdateAnimation(DeltaTime);
			if (explodingThing2.vLocation.Y > Sengine.ReferenceScreenRes.Y + 20f)
			{
				explodingThing2.bActive = false;
			}
		}
		ExplodingThing[] array3 = explodingCloths;
		foreach (ExplodingThing explodingThing3 in array3)
		{
			explodingThing3.updateExplodingShit(DeltaTime);
			explodingThing3.UpdateAnimation(DeltaTime);
			if (explodingThing3.vLocation.Y > Sengine.ReferenceScreenRes.Y + 20f)
			{
				explodingThing3.bActive = false;
			}
		}
		ExplodingThing[] array4 = explodingNails;
		foreach (ExplodingThing explodingThing4 in array4)
		{
			explodingThing4.updateExplodingShit(DeltaTime);
			explodingThing4.UpdateAnimation(DeltaTime);
			if (explodingThing4.vLocation.Y > Sengine.ReferenceScreenRes.Y + 20f)
			{
				explodingThing4.bActive = false;
			}
		}
		ExplodingThing[] array5 = explodingRopes;
		foreach (ExplodingThing explodingThing5 in array5)
		{
			explodingThing5.updateExplodingShit(DeltaTime);
			explodingThing5.UpdateAnimation(DeltaTime);
			if (explodingThing5.vLocation.Y > Sengine.ReferenceScreenRes.Y + 20f)
			{
				explodingThing5.bActive = false;
			}
		}
	}

	public void CancelAll()
	{
		ExplodingThing[] array = explodingCoins;
		foreach (ExplodingThing explodingThing in array)
		{
			explodingThing.bActive = false;
		}
		ExplodingThing[] array2 = explodingWoods;
		foreach (ExplodingThing explodingThing2 in array2)
		{
			explodingThing2.bActive = false;
		}
		ExplodingThing[] array3 = explodingCloths;
		foreach (ExplodingThing explodingThing3 in array3)
		{
			explodingThing3.bActive = false;
		}
		ExplodingThing[] array4 = explodingNails;
		foreach (ExplodingThing explodingThing4 in array4)
		{
			explodingThing4.bActive = false;
		}
		ExplodingThing[] array5 = explodingRopes;
		foreach (ExplodingThing explodingThing5 in array5)
		{
			explodingThing5.bActive = false;
		}
	}

	public void Draw(SpriteBatch pointspritebatch)
	{
		if (Initialized)
		{
			ExplodingThing[] array = explodingCoins;
			foreach (ExplodingThing explodingThing in array)
			{
				explodingThing.DrawExplodingThing(pointspritebatch, coinTexture, Vector2.Zero);
			}
			ExplodingThing[] array2 = explodingWoods;
			foreach (ExplodingThing explodingThing2 in array2)
			{
				explodingThing2.DrawExplodingThing(pointspritebatch, woodTexture, Vector2.Zero);
			}
			ExplodingThing[] array3 = explodingCloths;
			foreach (ExplodingThing explodingThing3 in array3)
			{
				explodingThing3.DrawExplodingThing(pointspritebatch, clothTexture, Vector2.Zero);
			}
			ExplodingThing[] array4 = explodingNails;
			foreach (ExplodingThing explodingThing4 in array4)
			{
				explodingThing4.DrawExplodingThing(pointspritebatch, nailTexture, Vector2.Zero);
			}
			ExplodingThing[] array5 = explodingRopes;
			foreach (ExplodingThing explodingThing5 in array5)
			{
				explodingThing5.DrawExplodingThing(pointspritebatch, ropeTexture, Vector2.Zero);
			}
		}
	}
}
