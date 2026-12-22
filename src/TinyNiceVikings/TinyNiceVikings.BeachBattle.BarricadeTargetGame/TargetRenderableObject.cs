using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Input;
using TinyNiceVikings.Game.PlayerProjectileSystem.Criticals;

namespace TinyNiceVikings.BeachBattle.BarricadeTargetGame;

internal class TargetRenderableObject : GameObject
{
	private float SpinningTargetSpeed;

	internal static Vector2 LastTappedTarget;

	private GameObject SpinningTarget;

	private float BaseScale;

	private float OscillatorTime;

	private float SinValue;

	public TargetRenderableObject()
	{
		DrawRect = new Rectangle(347, 340, 40, 40);
		scale = 3f;
		SetDrawOriginToCentre();
		SpinningTarget = new GameObject();
		SpinningTarget.Rotation = Game1.Rnd.Next(0, 25);
		SpinningTargetSpeed = (float)Game1.Rnd.Next(90, 120) * 0.01f;
		SpinningTarget.DrawRect = new Rectangle(306, 340, 40, 40);
		SpinningTarget.SetDrawOriginToCentre();
		SpinningTarget.scale = scale;
		BaseScale = scale;
	}

	public void SetForOcean(bool Usingbarricadehint)
	{
		DrawRect = new Rectangle(688, 257, 32, 32);
		SetDrawOriginToCentre();
		SpinningTarget.DrawRect = new Rectangle(744, 340, 38, 38);
		SpinningTarget.SetDrawOriginToCentre();
		float alpha = 1f;
		if (Usingbarricadehint)
		{
			alpha = 0.6f;
		}
		SpinningTarget.SetAlpha(alpha);
		SetAlpha(0.5f);
	}

	public void Reset()
	{
		SetAlpha(1f);
		SpinningTarget.SetAlpha(1f);
	}

	public void Spawn(Vector2 Position)
	{
		vLocation = Position;
		SetAlpha(AlphaTargetOnly: false, 0.1f, 0f, 1f);
		SpinningTarget.vLocation = vLocation;
		SpinningTarget.SetAlpha(AlphaTargetOnly: false, 0.1f, 0f, 1f);
	}

	public void Deactivate()
	{
		SetAlpha(AlphaTargetOnly: true, 0.1f, 1f, 0f);
		SpinningTarget.SetAlpha(AlphaTargetOnly: true, 0.1f, 1f, 0f);
	}

	public int PlayerHitTarget(CritcalDisplayEntry criticaldisplay, float DefaultPlayerDamage, CriticalType crittype, bool Miss)
	{
		SetAlpha(AlphaTargetOnly: true, 0.1f, 1f, 0f);
		SpinningTarget.SetAlpha(AlphaTargetOnly: true, 0.1f, 1f, 0f);
		float num = 0f;
		if (!Miss)
		{
			num = CriticalManager.getDamage(DefaultPlayerDamage, crittype);
		}
		else
		{
			crittype = CriticalType.Miss;
		}
		criticaldisplay.Spawn(vLocation, (int)(num * 10f), crittype);
		return (int)(num * 10f);
	}

	public bool UpdateTargetRenderableObject(float DeltaTime, bool IsActive, bool HasBeen, Player player, bool allowInputHit, out bool inputConsumed)
	{
		bool flag = false;
		inputConsumed = false;
		UpdateColours(DeltaTime);
		SpinningTarget.Rotation += SpinningTargetSpeed * DeltaTime;
		SpinningTarget.UpdateColours(DeltaTime);
		if (IsActive)
		{
			// Desktop simplification: while the gate targets are up, a click
			// anywhere (or Space / E / Q) hits the active target. The player no
			// longer has to place the pointer over the spinning target. Targets
			// that were already hit stay active only to fade out, so they must
			// not swallow the click that belongs to the next untapped target.
			bool hasTap = player.player.touchinput.MultiTouchTapArray[0].X >= 0f;
			bool fireKey = PC_KeyState.Spacebar_PressedThisFrame || PC_KeyState.E_PressedThisFrame || PC_KeyState.Q_PressedThisFrame;
			if ((hasTap || fireKey) && allowInputHit && !HasBeen)
			{
				flag = true;
				inputConsumed = true;
				LastTappedTarget = vLocation;
			}
			SpinningTarget.fAlpha = fAlpha;
		}
		return flag;
	}

	public void UpdateTargetRenderableObjectForOceanRaid(float DeltaTime)
	{
		SpinningTarget.Rotation += SpinningTargetSpeed * DeltaTime;
		SinValue = SinOscillator.OscillateWithSin(ref OscillatorTime, 0.7f, DeltaTime);
		SpinningTarget.scale = BaseScale + (SinValue * 0.22f + 0.22f);
	}

	public void DrawTargetRenderableObjectInOCean(SpriteBatch pointspritebatch, Vector2 Pos, float Alpha)
	{
		SpinningTarget.Draw(pointspritebatch, AssetContainer.UISheet, Pos + SpinningTarget.vLocation, SpinningTarget.scale, SpinningTarget.Rotation, DrawInToRectangle: true, SpinningTarget.DrawRect, SpinningTarget.fAlpha * Alpha, SpinningTarget.GetColour());
		Draw(pointspritebatch, AssetContainer.UISheet, Pos + vLocation, scale, Rotation, DrawInToRectangle: true, DrawRect, fAlpha * Alpha, GetColour());
	}

	public void DrawTargetRenderableObject(SpriteBatch pointspritebatch)
	{
		SpinningTarget.WorldOffsetDraw(pointspritebatch, AssetContainer.UISheet);
		WorldOffsetDraw(pointspritebatch, AssetContainer.UISheet);
	}
}
