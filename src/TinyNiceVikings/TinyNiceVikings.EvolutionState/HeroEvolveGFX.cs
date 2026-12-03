using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Objects;
using TinyNiceVikings.GenericUI.UIData;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.LevelUpView;

namespace TinyNiceVikings.EvolutionState;

internal class HeroEvolveGFX
{
	private HeroSoulSpinner souldspinner;

	private Vector2 Position;

	private float Speed;

	private GameObject NonEvolvedHero;

	private GameObject EvolvedHero;

	private bool Started;

	private Vector2 SpinnerOffset;

	private DualSinOscillator dual;

	private HeadingManager heading;

	private Texture2D texturetodrawherowith;

	public HeroEvolveGFX()
	{
		souldspinner = new HeroSoulSpinner(LevelUpViewManager.CostInHSForEvolve);
		Speed = 200f;
		Position = new Vector2(512f, 20f);
		NonEvolvedHero = new GameObject();
		EvolvedHero = new GameObject();
		NonEvolvedHero.DrawRect = HeroData.GetHeroPortraitRectangle((HEROTYPE)LevelUpViewManager.HeroIDForEvolve, ref texturetodrawherowith);
		EvolvedHero.DrawRect = HeroData.GetHeroPortraitRectangle((HEROTYPE)LevelUpViewManager.HeroIDForEvolve, ref texturetodrawherowith, IsEvolved: true);
		NonEvolvedHero.SetDrawOriginToCentre();
		NonEvolvedHero.DrawOrigin.Y = NonEvolvedHero.DrawRect.Height;
		NonEvolvedHero.scale = 20f;
		EvolvedHero.SetDrawOriginToCentre();
		EvolvedHero.DrawOrigin.Y = EvolvedHero.DrawRect.Height;
		EvolvedHero.scale = 20f;
		heading = new HeadingManager();
		EvolvedHero.SetAlpha(0f);
		NonEvolvedHero.scale = 10f;
		EvolvedHero.scale = 10f;
		Started = false;
		SpinnerOffset = new Vector2(0f, -9f * EvolvedHero.scale);
		dual = new DualSinOscillator(0.7f, 0.5f, 10f, 20f);
	}

	public void UpdateHeroEvolveGFX(float DeltaTime, Player player)
	{
		float num = 520f;
		Position.Y += (num - Position.Y) * DeltaTime * 5f;
		if (Position.Y > 400f && !Started)
		{
			Started = true;
			souldspinner.StartTransition();
		}
		if (Position.Y > num)
		{
			Position.Y = num;
		}
		if (souldspinner.UpdateHeroSoulSpinner(DeltaTime))
		{
			EvolvedHero.SetAlpha(AlphaTargetOnly: true, 1f, 0f, 1f);
			NonEvolvedHero.SetAlpha(AlphaTargetOnly: false, 1.4f, 1f, 0f);
			heading.Start();
		}
		NonEvolvedHero.UpdateColours(DeltaTime);
		EvolvedHero.UpdateColours(DeltaTime);
		dual.UpdateDualSinOscillator(DeltaTime);
		heading.UpdateHeadingManager(DeltaTime, player);
	}

	public void DrawHeroEvolveGFX(SpriteBatch pointspritebatch)
	{
		NonEvolvedHero.Draw(pointspritebatch, texturetodrawherowith, Position + dual.CurrentOffset);
		souldspinner.DrawHeroSoulSpinner(pointspritebatch, Position + SpinnerOffset + dual.CurrentOffset);
		EvolvedHero.Draw(pointspritebatch, texturetodrawherowith, Position + dual.CurrentOffset);
		heading.DrawHeadingManager(pointspritebatch);
	}
}
