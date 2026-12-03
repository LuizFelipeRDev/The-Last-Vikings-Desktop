using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace SEngine.Particles;

public class ExplodingGameObject
{
	public List<GameObject> pieces;

	private BounceController[] bouncers;

	private Vector2[] Locations;

	private bool IsBlowingUp;

	private float Delay;

	private List<Vector2> TempLocations;

	private bool WillWorldOffsetDraw;

	private Vector2 VSCale;

	private bool ForceFixWorldOffset;

	public Texture2D DrawWIthThis;

	public ExplodingGameObject(GameObject gameobjecttodestroy, int PieceSize, bool _WillWorldOffsetDraw = false, bool IsXFlipped = false, bool _ForceFixWorldOffset = false)
	{
		ForceFixWorldOffset = _ForceFixWorldOffset;
		WillWorldOffsetDraw = _WillWorldOffsetDraw;
		pieces = new List<GameObject>();
		bool flag = false;
		int num = 0;
		int num2 = 0;
		TempLocations = new List<Vector2>();
		VSCale = Vector2.One;
		if (IsXFlipped)
		{
			VSCale.X *= -1f;
		}
		float num3 = 1f;
		if (WillWorldOffsetDraw)
		{
			num3 = -1f;
		}
		while (!flag)
		{
			for (int i = 0; i < gameobjecttodestroy.DrawRect.Width; i += PieceSize)
			{
				int num4 = 0;
				if (i + PieceSize > gameobjecttodestroy.DrawRect.Width)
				{
					num4 = i + PieceSize - gameobjecttodestroy.DrawRect.Width;
				}
				GameObject gameObject = new GameObject
				{
					DrawRect = new Rectangle(gameobjecttodestroy.DrawRect.X + i, gameobjecttodestroy.DrawRect.Y + num, PieceSize - num4, PieceSize - num2),
					scale = gameobjecttodestroy.scale,
					DrawOrigin = new Vector2(-i, -num)
				};
				gameObject.DrawOrigin += gameobjecttodestroy.DrawOrigin;
				pieces.Add(gameObject);
				if (ForceFixWorldOffset)
				{
					TempLocations.Add(Vector2.Zero);
				}
				else
				{
					TempLocations.Add(new Vector2(0f, (float)(-num) * gameobjecttodestroy.scale * num3));
				}
				if (IsXFlipped)
				{
					gameObject.FlipRender = true;
				}
				_ = WillWorldOffsetDraw;
				if (ForceFixWorldOffset)
				{
					float y = Sengine.ScreenRatioUpwardsMultiplier.Y;
					if (!Orientation.IsLandscape)
					{
						y = Sengine.ScreenRationReductionMultiplier.Y;
					}
					gameObject.vLocation.Y -= gameObject.DrawOrigin.Y * gameObject.scale * y;
					gameObject.DrawOrigin.Y = 0f;
					gameObject.DrawOrigin.Y += gameObject.DrawRect.Height;
					gameObject.vLocation.Y += (float)gameObject.DrawRect.Height * gameObject.scale * y;
				}
			}
			num += PieceSize;
			if (num > gameobjecttodestroy.DrawRect.Height)
			{
				flag = true;
			}
			else if (num + PieceSize > gameobjecttodestroy.DrawRect.Height)
			{
				num2 = num + PieceSize - gameobjecttodestroy.DrawRect.Height;
			}
		}
	}

	public void SetDelay(float _Delay)
	{
		Delay = _Delay;
	}

	public void SetColourDelay(float _Delay)
	{
		for (int i = 0; i < pieces.Count; i++)
		{
			pieces[i].SetColourDelay(_Delay);
		}
	}

	public void SetAllColours(Vector3 NewColour)
	{
		for (int i = 0; i < pieces.Count; i++)
		{
			pieces[i].SetAllColours(NewColour);
		}
	}

	public void SetAlpha(bool AlphaTargetOnly, float blendTime, float CurrentAlpha, float AlphaTarget)
	{
		for (int i = 0; i < pieces.Count; i++)
		{
			pieces[i].SetAlpha(AlphaTargetOnly, blendTime, CurrentAlpha, AlphaTarget);
		}
	}

	public void Explode(Vector2 StartPosition, float _GroundY = 0f, float _HorizontalDirectionMin = -300f, float HorizontalDirectionMax = 300f, float _VerticalMultiplierOnBouce = 0.3f, float _HorizontalMultiplierOnBouce = 0.5f, float ForceStartingVelocityMax = 150f, float ForceStartingVelocityMin = -700f, float _Gravity = 1300f, int _MaxBounces = 5, bool UseStaticParticlesIfColliderExists = true)
	{
		if (IsBlowingUp)
		{
			return;
		}
		Locations = new Vector2[pieces.Count];
		IsBlowingUp = true;
		bouncers = new BounceController[pieces.Count];
		for (int i = 0; i < bouncers.Length; i++)
		{
			Vector2 startPosition = StartPosition;
			if (ForceFixWorldOffset)
			{
				pieces[i].vLocation += StartPosition;
				startPosition += pieces[i].vLocation;
			}
			bouncers[i] = new BounceController(startPosition, MathStuff.getRandomFloat(_HorizontalDirectionMin, HorizontalDirectionMax, Game1.Rnd), _GroundY + TempLocations[i].Y, _VerticalMultiplierOnBouce, _HorizontalMultiplierOnBouce, MathStuff.getRandomFloat(ForceStartingVelocityMin, ForceStartingVelocityMax, Game1.Rnd), _Gravity, _MaxBounces);
			if (UseStaticParticlesIfColliderExists && BounceController.simpleparticlecollider != null)
			{
				bouncers[i].UseStaticParticles_IfolliderNotNull = true;
			}
			if (WillWorldOffsetDraw)
			{
				bouncers[i].InvertYForWorldOffset();
			}
		}
	}

	public void UpdateExplodeingGameObject(float DeltaTime, float ColourUpdateDeltaTime = 0f, bool UpdateColours = false)
	{
		if (!IsBlowingUp)
		{
			return;
		}
		if (Delay > 0f)
		{
			Delay -= DeltaTime;
			return;
		}
		for (int i = 0; i < bouncers.Length; i++)
		{
			Locations[i] += bouncers[i].UpdateBounceController_GetChangeFromLastFrame(DeltaTime);
			if (UpdateColours)
			{
				pieces[i].UpdateColours(ColourUpdateDeltaTime);
			}
		}
	}

	public void DrawExplodeingGameObject(SpriteBatch spritebatch, Texture2D Sprite, Vector2 Offset)
	{
		if (WillWorldOffsetDraw)
		{
			if (IsBlowingUp)
			{
				for (int i = 0; i < pieces.Count; i++)
				{
					pieces[i].WorldOffsetDraw(spritebatch, Sprite, pieces[i].vLocation + Offset + Locations[i], pieces[i].scale * VSCale, pieces[i].Rotation);
				}
			}
			else
			{
				for (int j = 0; j < pieces.Count; j++)
				{
					pieces[j].WorldOffsetDraw(spritebatch, Sprite, pieces[j].vLocation + Offset, pieces[j].scale * VSCale, pieces[j].Rotation);
				}
			}
		}
		else if (IsBlowingUp)
		{
			for (int k = 0; k < pieces.Count; k++)
			{
				pieces[k].Draw(spritebatch, Sprite, Offset + Locations[k]);
			}
		}
		else
		{
			for (int l = 0; l < pieces.Count; l++)
			{
				pieces[l].Draw(spritebatch, Sprite, Offset);
			}
		}
	}
}
