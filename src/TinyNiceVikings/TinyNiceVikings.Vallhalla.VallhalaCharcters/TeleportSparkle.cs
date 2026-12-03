using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.Vallhalla.VallhalaCharcters;

internal class TeleportSparkle : GameObject
{
	private GameObject BackSpin;

	private float ScaleMultiplier;

	private float BackRotSpeed;

	private float FrontRotSpeed;

	private LerpHandler_Float lerper;

	private bool IsComplete;

	public bool SparkleChangedDirection;

	public TeleportSparkle(float MasterScale)
	{
		IsComplete = false;
		SparkleChangedDirection = false;
		BackSpin = new GameObject();
		BackSpin.DrawRect = new Rectangle(967, 982, 19, 19);
		BackSpin.scale = MasterScale;
		BackSpin.SetDrawOriginToCentre();
		DrawRect = new Rectangle(955, 982, 11, 11);
		SetDrawOriginToCentre();
		BackRotSpeed = Game1.Rnd.Next(240, 300);
		FrontRotSpeed = Game1.Rnd.Next(240, 300);
		BackRotSpeed *= 0.06f;
		FrontRotSpeed *= 0.06f;
		if (Game1.Rnd.Next(0, 2) == 0)
		{
			BackRotSpeed = 0f - BackRotSpeed;
		}
		else
		{
			BackRotSpeed = 0f - BackRotSpeed;
		}
		ScaleMultiplier = 0f;
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, 0f, 1f, 1.5f);
	}

	public bool UpdateTeleportSparkle(float DeltaTime)
	{
		bool result = false;
		SparkleChangedDirection = false;
		if (!IsComplete)
		{
			BackSpin.Rotation += BackRotSpeed * DeltaTime;
			Rotation += FrontRotSpeed * DeltaTime;
			lerper.UpdateLerpHandler(DeltaTime);
			if (lerper.Value == 1f && lerper.TargetValue == 1f)
			{
				lerper.SetLerp(SetStartingSize: false, 1f, 0f, 2f, ForceResetSpeed: true);
				SparkleChangedDirection = true;
			}
			if (lerper.TargetValue == 0f && lerper.Value == 0f && !IsComplete)
			{
				result = true;
				IsComplete = true;
			}
		}
		return result;
	}

	public void DrawTeleportSparkle(SpriteBatch pointspritebatch)
	{
		if (lerper.Value > 0f)
		{
			BackSpin.WorldOffsetDraw(pointspritebatch, AssetContainer.UISheetTwo, vLocation, BackSpin.scale * lerper.Value, BackSpin.Rotation);
			WorldOffsetDraw(pointspritebatch, AssetContainer.UISheetTwo, vLocation, scale * lerper.Value, Rotation);
		}
	}
}
