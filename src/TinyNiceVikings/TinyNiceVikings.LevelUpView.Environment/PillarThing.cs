using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.LevelUpView.Environment;

internal class PillarThing : GameObject
{
	public bool AnimationIsCompleted;

	private GameObject LightedPillar;

	private GameObject BeamOfLight;

	public GameObject BeamOfLightTwo;

	private Vector2 BeamOfLghtScale;

	private GameObject GlowingTriangle;

	public static float PillarHeight;

	private float Speed;

	public bool PillarHasReachedTop;

	private float RumbleTimer;

	private bool DeactivatedBeams;

	private float AlphaTimer;

	private bool ReadyToSink;

	public PillarThing()
	{
		AnimationIsCompleted = false;
		DrawRect = LevelUpData.GetPillarRect();
		scale = SceneData.PixelScale;
		SetDrawOriginToCentre();
		DrawOrigin.Y = 0f;
		vLocation = new Vector2(Sengine.WorldOriginandScale.X, 0f);
		LightedPillar = new GameObject();
		LightedPillar.DrawRect = LevelUpData.GetPillarWithLightRect();
		LightedPillar.scale = scale;
		LightedPillar.DrawOrigin = DrawOrigin;
		PillarHeight = DrawRect.Height;
		PillarHeight *= scale * -1f;
		Speed = 50f;
		RumbleTimer = 0.5f;
		BeamOfLight = new GameObject();
		BeamOfLight.DrawRect = LevelUpData.GetLightBeamsRect();
		BeamOfLghtScale = new Vector2(SceneData.PixelScale, 0f);
		BeamOfLight.SetDrawOriginToCentre();
		BeamOfLight.DrawOrigin.Y = 0f;
		BeamOfLight.vLocation.X = vLocation.X;
		BeamOfLight.vLocation.Y = 0f - Sengine.ReferenceScreenRes.Y;
		BeamOfLightTwo = new GameObject();
		BeamOfLightTwo.DrawRect = LevelUpData.GetLightBeamsRect();
		BeamOfLightTwo.DrawOrigin = BeamOfLight.DrawOrigin;
		BeamOfLightTwo.vLocation = BeamOfLight.vLocation;
		BeamOfLightTwo.SetAlpha(0f);
		GlowingTriangle = new GameObject();
		GlowingTriangle.DrawRect = LevelUpData.GetGlowTriangleRect();
		GlowingTriangle.scale = scale;
		GlowingTriangle.SetDrawOriginToCentre();
		GlowingTriangle.DrawOrigin.Y -= 40f;
		GlowingTriangle.DrawOrigin.Y = -13f;
		GlowingTriangle.DrawOrigin.X = 14f;
		DeactivatedBeams = false;
		ReadyToSink = false;
	}

	public void DeactivateLightBeams()
	{
		DeactivatedBeams = true;
		GlowingTriangle.SetAlpha(AlphaTargetOnly: true, 1f, 0f, 0f);
		BeamOfLightTwo.SetAlpha(AlphaTargetOnly: true, 1f, 0f, 0f);
		BeamOfLight.SetAlpha(AlphaTargetOnly: true, 2f, 0f, 0f);
		ReadyToSink = true;
	}

	public void UpdatePillarThing(float DeltaTime, PillarState pillarstate)
	{
		if (pillarstate == PillarState.Rising && !PillarHasReachedTop)
		{
			if (BeamOfLghtScale.Y < Sengine.ReferenceScreenRes.Y)
			{
				BeamOfLghtScale.Y += DeltaTime * 1200f;
			}
			vLocation.Y -= Speed * DeltaTime;
			if (vLocation.Y < PillarHeight)
			{
				PillarHasReachedTop = true;
				BeamOfLightTwo.SetAlpha(AlphaTargetOnly: true, 0.5f, 0f, 1f);
				vLocation.Y = PillarHeight;
				CameraShake.BeginCameraShake(Game1.Rnd, 0.7f, 0.7f, Vertical: true, Lateral: true, 1.2f);
			}
			else
			{
				RumbleTimer -= DeltaTime;
				if (RumbleTimer < 0f)
				{
					CameraShake.BeginCameraShake(Game1.Rnd, (float)Game1.Rnd.Next(20, 50) * 0.005f, (float)Game1.Rnd.Next(60, 100) * 0.005f);
					RumbleTimer = (float)Game1.Rnd.Next(0, 10) * 0.01f;
				}
			}
		}
		if (ReadyToSink && BeamOfLight.fAlpha == 0f && vLocation.Y < 0f)
		{
			RumbleTimer -= DeltaTime;
			if (RumbleTimer < 0f)
			{
				RumbleTimer = (float)Game1.Rnd.Next(0, 10) * 0.01f;
			}
			vLocation.Y += Speed * DeltaTime;
			if (vLocation.Y > 0f)
			{
				vLocation.Y = 0f;
				AnimationIsCompleted = true;
			}
		}
		if (!DeactivatedBeams)
		{
			AlphaTimer -= DeltaTime;
			if (AlphaTimer <= 0f)
			{
				AlphaTimer = Game1.Rnd.Next(10, 50);
				AlphaTimer *= 0.01f;
				BeamOfLight.SetAlpha(AlphaTargetOnly: true, AlphaTimer, BeamOfLight.fAlpha, (float)Game1.Rnd.Next(50, 100) * 0.01f);
			}
		}
		BeamOfLight.UpdateColours(DeltaTime);
		LightedPillar.fAlpha = BeamOfLight.fAlpha;
		LightedPillar.vLocation = vLocation;
		GlowingTriangle.vLocation = vLocation;
		BeamOfLightTwo.UpdateColours(DeltaTime);
		GlowingTriangle.fAlpha = BeamOfLightTwo.fAlpha;
	}

	public void DrawPillarThing(SpriteBatch pointspritebatch, bool LightnigIsOn)
	{
		if (LightnigIsOn)
		{
			SetAllColours(0f, 0f, 0f);
			WorldOffsetDraw(pointspritebatch, AssetContainer.UISheetTwo);
			SetAllColours(1f, 1f, 1f);
			GlowingTriangle.fAlpha = 0.2f;
			GlowingTriangle.WorldOffsetDraw(pointspritebatch, AssetContainer.UISheetTwo);
			return;
		}
		if (BeamOfLghtScale.Y > 0f)
		{
			BeamOfLightTwo.WorldOffsetDraw(pointspritebatch, AssetContainer.UISheetTwo, BeamOfLight.vLocation, BeamOfLghtScale, 0f);
			BeamOfLight.WorldOffsetDraw(pointspritebatch, AssetContainer.UISheetTwo, BeamOfLight.vLocation, BeamOfLghtScale, 0f);
		}
		WorldOffsetDraw(pointspritebatch, AssetContainer.UISheetTwo);
		LightedPillar.WorldOffsetDraw(pointspritebatch, AssetContainer.UISheetTwo);
		GlowingTriangle.WorldOffsetDraw(pointspritebatch, AssetContainer.UISheetTwo);
	}
}
