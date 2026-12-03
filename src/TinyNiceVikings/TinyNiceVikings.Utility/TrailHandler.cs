using Microsoft.Xna.Framework;

namespace TinyNiceVikings.Utility;

internal class TrailHandler
{
	public Vector2 location;

	public Vector2[] positions;

	public float[] alphas;

	public float interval = 0.08f;

	public float spawnAlpha = 0f;

	public float alphaDecrementMod = 1f;

	private float elapsed = 0f;

	private int currIndex = 0;

	private bool stopBool = false;

	public bool IsRunning => spawnAlpha > 0f;

	public bool IsComplete
	{
		get
		{
			float[] array = alphas;
			foreach (float num in array)
			{
				if (num > 0f)
				{
					return false;
				}
			}
			return spawnAlpha <= 0f;
		}
	}

	public TrailHandler(int trailLength = 20)
	{
		location = default(Vector2);
		positions = new Vector2[trailLength];
		for (int i = 0; i < positions.Length; i++)
		{
			positions[i] = default(Vector2);
		}
		alphas = new float[trailLength];
	}

	public void Start(float _spawnAlpha)
	{
		elapsed = interval;
		spawnAlpha = _spawnAlpha;
		stopBool = false;
	}

	public void Stop()
	{
		stopBool = true;
	}

	private void Spawn(float alpha)
	{
		alphas[currIndex] = alpha;
		positions[currIndex] = location;
		currIndex++;
		currIndex %= positions.Length;
	}

	public void Update(float DeltaTime)
	{
		elapsed += DeltaTime;
		if (elapsed > interval && spawnAlpha > 0f)
		{
			elapsed -= interval;
			if (!stopBool)
			{
				Spawn(spawnAlpha);
			}
		}
		spawnAlpha -= DeltaTime * 0.1f * alphaDecrementMod;
		for (int i = 0; i < alphas.Length; i++)
		{
			alphas[i] -= DeltaTime;
			alphas[i] = ((alphas[i] < 0f) ? 0f : alphas[i]);
		}
	}
}
