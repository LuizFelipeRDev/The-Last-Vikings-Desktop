using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Input;
using SEngine.Objects;
using TinyNiceVikings.TownMenu.Options.owls;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.Support;

internal class EmailOwl : GameObject
{
	private Owl owl;

	private Vector2 offsetToBeak;

	private LerpHandler_Vector2 offset;

	private DualSinOscillator osci;

	private float flightVariance;

	private Vector2 _actualPosition;

	private EmailSender emailsender;

	public EmailOwl()
	{
		emailsender = new EmailSender();
		DrawRect = new Rectangle(304, 43, 30, 44);
		scale = SceneData.PixelScale;
		offsetToBeak = new Vector2(11f * SceneData.PixelScale, 0f);
		owl = new Owl();
		offset = new LerpHandler_Vector2();
		offset.Value = (offset.TargetValue = new Vector2(1000f, -500f));
		osci = new DualSinOscillator((float)Game1.Rnd.Next(20, 50) * 0.01f, (float)Game1.Rnd.Next(20, 50) * 0.01f);
		flightVariance = Game1.Rnd.Next(5, 10);
	}

	public void SetActualPosition(Vector2 actualPosition)
	{
		_actualPosition = actualPosition;
	}

	public void FlyIn()
	{
		offset.SetLerp(SetStartingSize: true, offset.Value, Vector2.Zero, (float)Game1.Rnd.Next(300, 400) * 0.002f);
	}

	public void FlyOff()
	{
		offset.SetLerp(SetStartingSize: true, offset.Value, new Vector2(1000f, -500f), (float)Game1.Rnd.Next(300, 400) * 0.002f);
	}

	public bool CheckForSupportTaps(TouchInput touchinput)
	{
		bool result = false;
		if (touchinput.ReleaseTapArray[0].X >= 0f)
		{
			Vector2 location = RenderMath.TranslateWorldSpaceToScreenSpace(_actualPosition);
			result = MathStuff.CheckPointCollision(CollisionFromCentre: false, location, scale, DrawRect.Width, (float)DrawRect.Height * Sengine.ScreenRatioUpwardsMultiplier.Y, touchinput.ReleaseTapArray[0]);
		}
		return result;
	}

	public void UpdateEmailOwl(float deltaTime, TouchInput touchinput, Player player)
	{
		if (CheckForSupportTaps(touchinput))
		{
			emailsender.Setup(player);
		}
		offset.UpdateLerpHandler(deltaTime);
		osci.UpdateDualSinOscillator(deltaTime);
		owl.UpdateOwl(deltaTime);
	}

	public void DrawEmailOwl(SpriteBatch pointSpriteBatch)
	{
		Vector2 vector = RenderMath.TranslateWorldSpaceToScreenSpace(_actualPosition + osci.CurrentOffset * flightVariance + offset.Value);
		vLocation = vector;
		owl.DrawOwl(pointSpriteBatch, vLocation + offsetToBeak);
		Draw(pointSpriteBatch, AssetContainer.UISheet);
	}
}
