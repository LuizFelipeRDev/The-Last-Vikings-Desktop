using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.HeroInfo.HeroSpecials;
using TinyNiceVikings.LandBattles.LandBattleTutorials;

namespace TinyNiceVikings.LandBattles.SpecialAttack.SpecialQueue;

internal class SpecialQueedIcon : GameObject
{
	private LerpHandler_Vector2 lerper;

	public HEROSKILL heroskill;

	public int herolevel;

	public bool IsBeingConsumed;

	public SpecialQueedIcon()
	{
		if (StaticSpecialQueedIcon.FrameForQueue == null)
		{
			StaticSpecialQueedIcon.FrameForQueue = new GameObject();
			StaticSpecialQueedIcon.FrameForQueue.DrawRect = new Rectangle(0, 0, 18, 18);
			StaticSpecialQueedIcon.FrameForQueue.scale = 2f;
			StaticSpecialQueedIcon.FrameForQueue.SetDrawOriginToCentre();
		}
	}

	public void ActivateSpecialQueedIcon(HEROSKILL _heroskill, Vector2 Origin, Vector2 Target, int _herolevel)
	{
		heroskill = _heroskill;
		herolevel = _herolevel;
		bActive = true;
		IsBeingConsumed = false;
		lerper = new LerpHandler_Vector2();
		lerper.SetLerp(SetStartingSize: true, Origin - Target, Vector2.Zero, 3f);
		DrawRect = HeroSpecialsLandBattle.GetSpecialDrawRect(heroskill);
		int width = DrawRect.Width;
		DrawRect.X += (width - 16) / 2;
		DrawRect.Y += (width - 16) / 2;
		DrawRect.Width = 16;
		DrawRect.Height = 16;
		scale = StaticSpecialQueedIcon.FrameForQueue.scale;
		vLocation = Target;
		SetAlpha(1f);
	}

	public void Consume()
	{
		SetAlpha(AlphaTargetOnly: false, 0.3f, 0f, 0f);
		IsBeingConsumed = true;
		bActive = false;
	}

	public void UpdateSpecialQueedIcon(float DeltaTime)
	{
		lerper.UpdateLerpHandler(DeltaTime);
		UpdateColours(DeltaTime);
		if (IsBeingConsumed && fAlpha == 0f)
		{
			bActive = false;
		}
	}

	public void DrawSpecialQueedIcon(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		if (bActive)
		{
			if (LandTutorialChecker.landbattletutorialtyoe == NEWTUTORIALS.ShownFirstIntroForLandBattleChains)
			{
				bool flag = true;
			}
			else
			{
				Draw(pointspritebatch, AssetContainer.UISheetThree, lerper.Value + Offset);
			}
		}
	}
}
