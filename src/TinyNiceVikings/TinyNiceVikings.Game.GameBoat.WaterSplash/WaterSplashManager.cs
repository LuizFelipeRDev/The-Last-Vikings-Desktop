using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Boats;
using TinyNiceVikings.Game.RowBar.Balancing;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.Game.GameBoat.WaterSplash;

internal class WaterSplashManager
{
	public enum ANIM_TYPE
	{
		CONSTANT_LOOP,
		CONSTANT_TO_BOOST,
		BOOST_TO_LOOP,
		BOOST_TO_CONSTANT,
		CONSTANT_TO_STAGNANT,
		STAGNANT_LOOP
	}

	private static Dictionary<ANIM_TYPE, string> ANIM_TO_STRING = new Dictionary<ANIM_TYPE, string>
	{
		{
			ANIM_TYPE.CONSTANT_LOOP,
			"constant_loop"
		},
		{
			ANIM_TYPE.CONSTANT_TO_BOOST,
			"constant_to_boost"
		},
		{
			ANIM_TYPE.BOOST_TO_LOOP,
			"boost_to_loop"
		},
		{
			ANIM_TYPE.BOOST_TO_CONSTANT,
			"boost_to_constant"
		},
		{
			ANIM_TYPE.CONSTANT_TO_STAGNANT,
			"constant_to_stagnant"
		},
		{
			ANIM_TYPE.STAGNANT_LOOP,
			"stagnant_loop"
		}
	};

	private Boat boatRef = null;

	private FrontSplash frontSplash;

	private MiddleSplash middleSplash;

	private BackSplash backSplash;

	private bool nightTime;

	public WaterSplashManager(Boat boat, bool _nightTime = false)
	{
		float scale = SceneData.PixelScale + 0.05f;
		nightTime = _nightTime;
		boatRef = boat;
		frontSplash = new FrontSplash(scale);
		middleSplash = new MiddleSplash(scale);
		backSplash = new BackSplash(scale);
		frontSplash.nightTime = (middleSplash.nightTime = (backSplash.nightTime = nightTime));
	}

	public void ForceAnimation(ANIM_TYPE type)
	{
		string name = ANIM_TO_STRING[type];
		frontSplash.PlayAnimation(name);
		middleSplash.PlayAnimation(name);
		backSplash.PlayAnimation(name);
	}

	public void DoAction(TargetZone targetzone, bool StartBoostNow)
	{
		if (targetzone == TargetZone.EasyRow || targetzone == TargetZone.NormalRow || targetzone == TargetZone.PerfectRow || targetzone == TargetZone.UpgradedEasyRow_NowMedium || targetzone == TargetZone.UpgradedNormalRow_NowPerfect)
		{
			PlayBoostingAnimation();
		}
	}

	public void PlayBoostingAnimation()
	{
		frontSplash.PlayBoostAnimation();
		middleSplash.PlayBoostAnimation();
		backSplash.PlayBoostAnimation();
	}

	public void SetNewColour(Vector3 NewColour, float BlendTime)
	{
		frontSplash.SetColours(NewColour, BlendTime);
		middleSplash.SetColours(NewColour, BlendTime);
		backSplash.SetColours(NewColour, BlendTime);
	}

	public void PlaySinkingAnimation()
	{
		frontSplash.PlayStagnantAnimation();
		middleSplash.PlayStagnantAnimation();
		backSplash.PlayStagnantAnimation();
	}

	public void PlayStoppingAnimation()
	{
		frontSplash.PlayStagnantAnimation();
		middleSplash.PlayStagnantAnimation();
		backSplash.PlayStagnantAnimation();
	}

	public void UpdateWaterSplashManager(float dt)
	{
		frontSplash.Update(dt);
		middleSplash.Update(dt);
		backSplash.Update(dt);
	}

	public void DrawWaterSplashManager(SpriteBatch pointspritebatch)
	{
		int num = BoatData.WaterOffsetFromFrontOfBoat(boatRef.boatType);
		Vector2 vLocation = frontSplash.vLocation;
		Vector2 vector = boatRef.GetBoatPositionWithOscillatorOffset() + new Vector2(num, 0f);
		if (boatRef.boatsinkingmanager.isSinking)
		{
			vector.Y = vLocation.Y;
		}
		frontSplash.vLocation = vector;
		frontSplash.Draw(pointspritebatch);
		float num2 = 0f - frontSplash.Width;
		float num3 = 0f;
		int num4 = boatRef.boatseats.Length;
		if (boatRef.boatType == BoatType.FourteenthBoat_Griffin)
		{
			num4++;
		}
		for (int i = 0; i < num4; i++)
		{
			num3 = num2 - (float)i * middleSplash.Width;
			middleSplash.vLocation = vector + new Vector2(num3, 0f);
			middleSplash.Draw(pointspritebatch);
		}
		num3 -= middleSplash.Width;
		backSplash.vLocation = vector + new Vector2(num3, 0f);
		backSplash.Draw(pointspritebatch);
	}
}
