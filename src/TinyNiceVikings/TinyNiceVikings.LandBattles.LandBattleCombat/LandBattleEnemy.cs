using Microsoft.Xna.Framework;
using PixelCharacter;
using SEngine.Objects;
using TinyNiceVikings.LandBattles.landBattleEnemyData.UnitTypes;

namespace TinyNiceVikings.LandBattles.LandBattleCombat;

internal class LandBattleEnemy
{
	public Character characterREF_DoNotTouchThisUnderAnyCircumstances;

	public Vector2 ExtraDrawOffset;

	private DualSinOscillator flightoscilator;

	public Vector2 FireLocation;

	private bool UsingOscilator;

	private float FlightHeight;

	private Rectangle rectangle;

	private int Frames;

	private float FrameRate;

	private int CurrentFrame;

	private float FrameTimer;

	private bool HasIdle;

	public LandBattleEnemy(LandBattleEnemyUnit unittype, Character character)
	{
		characterREF_DoNotTouchThisUnderAnyCircumstances = character;
		FireLocation = LandBattleUnit_CustomData.GetFirePosition_RelativeToDraworigin(unittype, out UsingOscilator, out var OscilalationScaleX, out var OscialationScaleY, out var OscillationSpeedX, out var OscillationSpeedY, out FlightHeight);
		float FrameRateMin = 0f;
		float FrameRateMax = 0f;
		HasIdle = LandBattleIdleData.GetIdle(unittype, out rectangle, out Frames, out FrameRateMin, out FrameRateMax);
		if (HasIdle)
		{
			FrameRate = (float)Game1.Rnd.Next((int)(FrameRateMin * 100f), (int)(FrameRateMax * 100f)) * 0.01f;
		}
		if (UsingOscilator)
		{
			flightoscilator = new DualSinOscillator(Randomize(OscillationSpeedX), Randomize(OscillationSpeedY), Randomize(OscilalationScaleX), Randomize(OscialationScaleY));
		}
	}

	private float Randomize(float NumberToRandomize)
	{
		NumberToRandomize *= 1000f;
		float num = NumberToRandomize * 0.15f;
		NumberToRandomize = Game1.Rnd.Next((int)(NumberToRandomize - num), (int)(NumberToRandomize + num));
		return NumberToRandomize * 0.001f;
	}

	public void UpdateCharacter(float DeltaTime, float CharacterScale, Character character)
	{
		ExtraDrawOffset = new Vector2(0f, FlightHeight);
		if (UsingOscilator)
		{
			flightoscilator.UpdateDualSinOscillator(DeltaTime);
			ExtraDrawOffset += flightoscilator.CurrentOffset * CharacterScale;
		}
		if (!HasIdle || character.TargetLocation.X != character.vLocation.X)
		{
			return;
		}
		FrameTimer -= DeltaTime;
		if (FrameTimer < 0f)
		{
			FrameTimer += FrameRate;
			if (FrameTimer < 0f - FrameRate)
			{
				FrameTimer = 0f;
			}
			CurrentFrame++;
			if (CurrentFrame > Frames)
			{
				CurrentFrame = 0;
			}
		}
		character.DrawRect = new Rectangle(rectangle.X + (character.DrawRect.Width + 1) * CurrentFrame, rectangle.Y, rectangle.Width, rectangle.Height);
	}
}
