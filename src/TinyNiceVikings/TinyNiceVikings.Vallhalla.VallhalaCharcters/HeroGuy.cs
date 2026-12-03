using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter;
using SEngine;
using SEngine.Particles;
using TinyNiceVikings.HeroInfo;

namespace TinyNiceVikings.Vallhalla.VallhalaCharcters;

internal class HeroGuy : AnimatedGameObject
{
	private bool IsAttachedToValktrie;

	private BounceController bouncer;

	private Character hero;

	private bool AllowNormalUpdate;

	private HeroStarManager herostarmanager;

	private bool DoingStarTransition;

	private bool Reviving;

	private float F_OffTimer;

	public HeroGuy(Player player)
	{
		Texture2D DrawWithThisTexture = AssetContainer.PeopleSheet;
		scale = 3f;
		vLocation = Vector2.Zero;
		vLocation.X = 100000f;
		SetUpAnimation(HeroData.GetHeroPortraitRectangle((HEROTYPE)player.herostatusinfo.PrimarySelectedHeroID, ref DrawWithThisTexture, player.herostatusinfo.herostatuses[player.herostatusinfo.PrimarySelectedHeroID].GetEvolutionLevel() > 0), 5, StartOnRandomFrame: true, 0.04f, 0.04f, Game1.Rnd);
		SetDrawOriginToCentre();
		DrawOrigin.Y = DrawRect.Height;
		IsAttachedToValktrie = true;
		hero = new Character(HeroData.GetHeroPortraitRectangle((HEROTYPE)player.herostatusinfo.PrimarySelectedHeroID, ref DrawWithThisTexture, player.herostatusinfo.herostatuses[player.herostatusinfo.PrimarySelectedHeroID].GetEvolutionLevel() > 0), Game1.Rnd, 3f, 500f, 1f, _WorldOffsetDraw: true);
		hero.vLocation = vLocation;
		hero.SetTextureToUse(DrawWithThisTexture);
		hero.FacingRightMultiplier = -1f;
		AllowNormalUpdate = false;
		DoingStarTransition = false;
		Reviving = false;
	}

	public void Revive()
	{
		herostarmanager.Revive();
		Reviving = true;
		F_OffTimer = 0f;
	}

	public void TurnInToStar()
	{
		herostarmanager = new HeroStarManager(hero);
		DoingStarTransition = true;
	}

	public void WalkAwayToFreedom()
	{
		hero.TargetLocation.X = vLocation.X + 1000f;
		AllowNormalUpdate = true;
	}

	public void UpdateHeroGuy(float DeltaTime, ValkyrieManager valkyriemanager)
	{
		if (IsAttachedToValktrie)
		{
			vLocation = valkyriemanager.Valkyries[0].flyinglady.vLocation;
			vLocation.X -= scale * 1f;
			vLocation.Y += 18f * scale;
			if (valkyriemanager.Valkyries[0].flyinglady.Frame == 0)
			{
				vLocation.Y -= 1f * scale;
			}
			else if (valkyriemanager.Valkyries[0].flyinglady.Frame == 2 || valkyriemanager.Valkyries[0].flyinglady.Frame == 3)
			{
				vLocation.Y += 1f * scale;
			}
			if (valkyriemanager.DropVikingNow)
			{
				IsAttachedToValktrie = false;
				bouncer = new BounceController(vLocation, -20f, 0f, 0.1f);
			}
		}
		else if (bouncer.IsActive)
		{
			vLocation += bouncer.UpdateBounceController_GetChangeFromLastFrame(DeltaTime);
		}
		if (AllowNormalUpdate)
		{
			hero.UpdateCharacter(DeltaTime);
		}
		else
		{
			hero.vLocation = vLocation;
			hero.TargetLocation = vLocation;
		}
		if (DoingStarTransition || Reviving)
		{
			herostarmanager.UpdateHeroStarManager(hero, DeltaTime);
		}
		if (Reviving && F_OffTimer < 3f)
		{
			F_OffTimer += DeltaTime;
			if (F_OffTimer >= 3f)
			{
				hero.TargetLocation.X = 1000f;
				AllowNormalUpdate = true;
			}
		}
	}

	public void DrawHeroGuy(SpriteBatch pointspritebatch)
	{
		hero.DrawCharacterWithInternalTexturePointer(pointspritebatch, AssetContainer.PixelFont, Vector2.Zero);
		if (DoingStarTransition || Reviving)
		{
			herostarmanager.DrawHeroStarManager(pointspritebatch);
		}
	}
}
