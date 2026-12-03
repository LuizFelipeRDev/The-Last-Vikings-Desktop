using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Boats;

namespace TinyNiceVikings.Game.ParticleSystems;

internal class WaterTrailManager
{
	public enum TRAIL_TYPE
	{
		BOAT_BASE,
		SAIL
	}

	private int POOL_SIZE = 20;

	public Vector2 vLocation = Vector2.Zero;

	public float sprayInterval = 0.05f;

	private List<WaterTrailParticle> waterParticles;

	private int currentPoolIndex;

	private bool toSpray;

	private float currentElapsed;

	private float sprayDuration;

	private float particleScaleMod;

	private TRAIL_TYPE trailType;

	private TRAILCOLOURTYPE trailcolourtype;

	public WaterTrailManager(TRAIL_TYPE _trailtype)
	{
		currentPoolIndex = 0;
		sprayDuration = 0f;
		toSpray = false;
		particleScaleMod = 1f;
		trailcolourtype = TRAILCOLOURTYPE.None;
		trailType = _trailtype;
		float scale = 0f;
		switch (trailType)
		{
		case TRAIL_TYPE.BOAT_BASE:
			scale = 35f;
			break;
		case TRAIL_TYPE.SAIL:
			scale = 50f;
			break;
		}
		waterParticles = new List<WaterTrailParticle>();
		for (int i = 0; i < POOL_SIZE; i++)
		{
			waterParticles.Add(new WaterTrailParticle(scale));
		}
	}

	public void StartSpraying(bool spray, float duration = 0f, float _particlescaleMod = 1f, TRAILCOLOURTYPE _trailcolourtype = TRAILCOLOURTYPE.None)
	{
		toSpray = spray;
		sprayDuration = duration;
		currentElapsed = 0f;
		trailcolourtype = _trailcolourtype;
		particleScaleMod = _particlescaleMod;
	}

	public void UpdateWaterTrailManager(float DeltaTime, Boat boat)
	{
		if (trailType == TRAIL_TYPE.BOAT_BASE)
		{
			vLocation = boat.GetBoatPositionWithOscillatorOffset();
			vLocation.X -= boat.FullBoatLength - 24f;
			vLocation.Y -= 5f;
		}
		else if (trailType == TRAIL_TYPE.SAIL && boat.HasSail)
		{
			vLocation = boat.GetBoatPositionWithOscillatorOffset() + boat.sail.vLocation;
		}
		if (toSpray && sprayDuration > 0f)
		{
			sprayDuration -= DeltaTime;
			currentElapsed -= DeltaTime;
			if (currentElapsed < 0f)
			{
				waterParticles[currentPoolIndex].Spawn(vLocation, particleScaleMod, trailcolourtype);
				currentPoolIndex++;
				currentPoolIndex %= waterParticles.Count;
				currentElapsed = sprayInterval;
			}
		}
		foreach (WaterTrailParticle waterParticle in waterParticles)
		{
			waterParticle.UpdateParticle(DeltaTime);
		}
	}

	public void DrawWaterTrailManager(SpriteBatch pointspritebatch)
	{
		foreach (WaterTrailParticle waterParticle in waterParticles)
		{
			waterParticle.DrawParticle(pointspritebatch);
		}
	}
}
