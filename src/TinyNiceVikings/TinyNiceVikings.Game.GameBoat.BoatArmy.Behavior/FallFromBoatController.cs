using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter;
using TinyNiceVikings.BeachBattle;
using TinyNiceVikings.Game.ParticleSystems;
using TinyNiceVikings.Utility;

namespace TinyNiceVikings.Game.GameBoat.BoatArmy.Behavior;

internal class FallFromBoatController
{
	private Vector2 JUMP_HORIZONTAL_POWER = new Vector2(-100f, 250f);

	private Vector2 JUMP_VERTICAL_POWER = new Vector2(-500f, -750f);

	public Color START_TRAIL_COLOR = Color.Orange;

	public Color END_TRAIL_COLOR = Color.Black;

	private const float GRAVITY = 1500f;

	private float accelY = 0f;

	private Vector2 localVec = Vector2.Zero;

	private Vector2 velVec = Vector2.Zero;

	public Character characterRef;

	private bool doJump = false;

	private bool landed = false;

	private float floorY;

	private TrailHandler trailHandler;

	private Texture2D texturetodraw;

	public bool Finished => landed && trailHandler.IsComplete;

	public FallFromBoatController(Character character, float _floorY)
	{
		characterRef = character;
		if (character.texturePointer != null)
		{
			texturetodraw = character.texturePointer;
		}
		trailHandler = new TrailHandler(30);
		trailHandler.interval = 0.04f;
		floorY = _floorY;
	}

	public void FallOffBoat()
	{
		doJump = true;
		velVec = new Vector2(JUMP_HORIZONTAL_POWER.X + (float)Game1.Rnd.NextDouble() * (JUMP_HORIZONTAL_POWER.Y - JUMP_HORIZONTAL_POWER.X), JUMP_VERTICAL_POWER.X + (float)Game1.Rnd.NextDouble() * (JUMP_VERTICAL_POWER.Y - JUMP_VERTICAL_POWER.X));
		trailHandler.location = characterRef.vLocation;
		trailHandler.Start(0.4f);
	}

	public void UpdateFallFromBoatController(float DeltaTime)
	{
		if (!doJump)
		{
			return;
		}
		accelY += 1500f * DeltaTime;
		velVec.Y += accelY * DeltaTime;
		localVec += velVec * DeltaTime;
		Vector2 vector = characterRef.vLocation + localVec;
		if (vector.Y > floorY && !landed)
		{
			landed = true;
			trailHandler.Stop();
			if (Game1.gamestate == GameState.PVPRaid)
			{
				if (vector.X < BeachBattleManager.ArmyLandingPoint.X + 70f)
				{
					CharacterWaterSplashManager.GetInstance().SpawnWaterSplash(vector - new Vector2(0f, 25f));
				}
			}
			else
			{
				CharacterWaterSplashManager.GetInstance().SpawnWaterSplash(vector - new Vector2(0f, 25f));
			}
		}
		trailHandler.Update(DeltaTime);
	}

	public void DrawTrailAndCharacter(SpriteBatch pointspritebatch, Texture2D costumeSheet)
	{
		if (!doJump)
		{
			return;
		}
		if (texturetodraw != null)
		{
			costumeSheet = texturetodraw;
		}
		Vector2 vLocation = characterRef.vLocation;
		Color colour = characterRef.GetColour();
		float fAlpha = characterRef.fAlpha;
		trailHandler.location = characterRef.vLocation + localVec;
		for (int i = 0; i < trailHandler.positions.Length; i++)
		{
			characterRef.vLocation = trailHandler.positions[i];
			characterRef.fAlpha = trailHandler.alphas[i];
			Color color = Color.Lerp(START_TRAIL_COLOR, END_TRAIL_COLOR, characterRef.fAlpha);
			characterRef.SetAllColours((float)(int)color.R / 255f, (float)(int)color.G / 255f, (float)(int)color.B / 255f);
			characterRef.DrawCharacter(pointspritebatch, costumeSheet, Vector2.Zero, _isDrawingBaseObject: true, _isUsingScreenReductionMultiplier: false);
		}
		characterRef.SetAllColours((float)(int)colour.R / 255f, (float)(int)colour.G / 255f, (float)(int)colour.B / 255f);
		characterRef.fAlpha = fAlpha;
		characterRef.vLocation = trailHandler.location;
		if (!landed)
		{
			if (characterRef.texturePointer != null)
			{
				characterRef.DrawCharacterWithInternalTexturePointer(pointspritebatch, AssetContainer.RevisedPixelFont, Vector2.Zero, _isDrawingBaseObject: true, _isUsingScreenReductionMultiplier: false);
			}
			else
			{
				characterRef.DrawCharacter(pointspritebatch, costumeSheet, Vector2.Zero, _isDrawingBaseObject: true, _isUsingScreenReductionMultiplier: false);
			}
		}
		characterRef.fAlpha = fAlpha;
		characterRef.vLocation = vLocation;
	}
}
