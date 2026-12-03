using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter;

namespace TinyNiceVikings.Game.GameBoat.BoatArmy.Behavior;

internal class CharacterBehaviorManager
{
	public enum STATE
	{
		ROWING,
		LAUNCHED
	}

	private STATE state = STATE.ROWING;

	private int innerState = 0;

	private STATE nextState;

	private Character character;

	private RowingAnimationController rowingAnimationOffset;

	private FallFromBoatController fallController;

	private Oar oar;

	private Texture2D texturetodrawherowith;

	public CharacterBehaviorManager(Character _character, float scale, int rowerindex, float floorY, Player player, Texture2D _texturetodrawherowith)
	{
		texturetodrawherowith = _texturetodrawherowith;
		character = _character;
		oar = new Oar(scale, rowerindex, player);
		rowingAnimationOffset = new RowingAnimationController(rowerindex);
		fallController = new FallFromBoatController(_character, floorY);
	}

	public void ChangeState(STATE targetState)
	{
		nextState = targetState;
		innerState = 2;
	}

	public void DoRow(float speedMod = 1f, bool force = true)
	{
		if (state == STATE.ROWING)
		{
			oar.DoRow(speedMod, force);
		}
	}

	public void FallOffBoat()
	{
		fallController.FallOffBoat();
		ChangeState(STATE.LAUNCHED);
	}

	public void Update(float dt)
	{
		switch (state)
		{
		case STATE.ROWING:
			if (innerState == 0)
			{
				innerState = 1;
			}
			if (innerState == 1)
			{
				oar.Update(dt);
			}
			if (innerState == 2)
			{
				state = nextState;
				innerState = 0;
			}
			break;
		case STATE.LAUNCHED:
			if (innerState == 0)
			{
				innerState = 1;
			}
			if (innerState == 1)
			{
				fallController.UpdateFallFromBoatController(dt);
			}
			if (innerState == 2)
			{
				state = nextState;
				innerState = 0;
			}
			break;
		}
	}

	public void DrawCharacter(SpriteBatch pointspritebatch, Vector2 vLocation)
	{
		rowingAnimationOffset.SetFrame(oar.AnimatedObj.CurrentFrame);
		character.vLocation = vLocation + rowingAnimationOffset.GetAnimationOffset() * character.scale;
		if (state == STATE.ROWING)
		{
			character.DrawCharacter(pointspritebatch, texturetodrawherowith, Vector2.Zero, _isDrawingBaseObject: true, _isUsingScreenReductionMultiplier: false);
		}
	}

	public void DrawFront(SpriteBatch pointspritebatch, Vector2 vLocation)
	{
		if (state == STATE.LAUNCHED)
		{
			fallController.DrawTrailAndCharacter(pointspritebatch, texturetodrawherowith);
			return;
		}
		oar.vLocation = vLocation;
		oar.Draw(pointspritebatch);
	}
}
