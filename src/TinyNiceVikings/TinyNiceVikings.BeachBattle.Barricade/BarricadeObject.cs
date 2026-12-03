using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Audio;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.BeachBattle.Barricade;

internal class BarricadeObject : GameObject
{
	private BarrierType barriertype;

	internal static float Xpos = 700f;

	public GameObject CentralBit;

	private CrashLerper crashlerper;

	private bool GateIsClosing;

	private bool IsDestoryed;

	internal static float DropHeightForCentralBit;

	public Vector2 TopLeft;

	public Vector2 BottomRight;

	public BarricadeObject()
	{
		IsDestoryed = false;
		DrawRect = Game1.WHitePixelRect;
		DrawOrigin = new Vector2(0.5f, 1f);
		vLocation = new Vector2(Xpos, 0f);
		crashlerper = new CrashLerper();
		crashlerper.SetCrashLerper();
		CentralBit = new GameObject();
		CentralBit.DrawRect = new Rectangle(125, 639, 12, 135);
		CentralBit.scale = SceneData.PixelScale;
		CentralBit.SetDrawOriginToCentre();
		CentralBit.DrawOrigin.Y = CentralBit.DrawRect.Height - 9;
		DropHeightForCentralBit = 100f * scale;
		DrawRect = new Rectangle(138, 663, 17, 111);
		scale = SceneData.PixelScale;
		SetDrawOriginToCentre();
		DrawOrigin.Y = DrawRect.Height;
		GateIsClosing = false;
		barriertype = BarrierType.Metal;
		TopLeft = vLocation - new Vector2((float)DrawRect.Width * 0.5f * scale, (float)DrawRect.Height * scale);
		BottomRight = vLocation + new Vector2((float)DrawRect.Width * 0.5f * scale, 0f);
		if ((int)BeachBattleManager.townnameUnderAttack % 3 == 0)
		{
			barriertype = BarrierType.Wood;
			DrawRect = new Rectangle(173, 683, 74, 91);
			DrawOrigin.Y = DrawRect.Height;
			DrawOrigin.X = 17f;
			CentralBit.DrawRect = new Rectangle(156, 649, 16, 125);
			CentralBit.SetDrawOriginToCentre();
			CentralBit.DrawOrigin.Y = CentralBit.DrawRect.Height - 9;
			DropHeightForCentralBit = 70f;
			TopLeft = vLocation - new Vector2(16f * scale, (float)DrawRect.Height * scale);
			BottomRight = vLocation + new Vector2(15f * scale, 0f);
		}
		CentralBit.vLocation = vLocation - new Vector2(0f, (1f - crashlerper.CurrentValue) * scale * DropHeightForCentralBit);
	}

	public void CloseGate()
	{
		GateIsClosing = true;
	}

	public void HitBarricade()
	{
		if (!IsDestoryed)
		{
			SoundEffectsManager.PlaySpecificSound(SoundEffectType.BarricadeHit);
			SetColours(TargetColoursOnly: false, 0.5f, 1f, 0f, 0f, 1f, 1f, 1f);
			CentralBit.SetColours(TargetColoursOnly: false, 0.5f, 1f, 0f, 0f, 1f, 1f, 1f);
		}
	}

	public void DestroyBarricade()
	{
		if (!IsDestoryed)
		{
			SoundEffectsManager.PlaySpecificSound(SoundEffectType.BarricadeSmash);
			IsDestoryed = true;
			SetAllColours(1f, 0f, 0f);
			CentralBit.SetAllColours(1f, 0f, 0f);
			SetAlpha(AlphaTargetOnly: true, 0.5f, 1f, 0f);
			CentralBit.SetAlpha(AlphaTargetOnly: true, 0.5f, 1f, 0f);
		}
	}

	public void UpdateBarricadeObject(float DeltaTIme, out bool GateJustClosed)
	{
		GateJustClosed = false;
		CentralBit.UpdateColours(DeltaTIme);
		UpdateColours(DeltaTIme);
		CentralBit.vLocation = vLocation - new Vector2(0f, (1f - crashlerper.CurrentValue) * scale * DropHeightForCentralBit);
		if (GateIsClosing && crashlerper.UpdateCrashLerper(DeltaTIme))
		{
			CameraShake.BeginCameraShake(Game1.Rnd);
			SoundEffectsManager.PlaySpecificSound(SoundEffectType.GateClosed);
			GateJustClosed = true;
		}
	}

	public void DrawBarricadeObject(SpriteBatch pointspritebatch)
	{
		float y = Sengine.WorldOriginandScale.Y;
		WorldOffsetDraw(pointspritebatch, AssetContainer.vikingIslands3);
		CentralBit.WorldOffsetDraw(pointspritebatch, AssetContainer.vikingIslands3);
	}
}
