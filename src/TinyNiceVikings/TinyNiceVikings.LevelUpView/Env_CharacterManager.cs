using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter;
using SEngine;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.TownMenu.Recruitment.Heroes.HeroButtons;

namespace TinyNiceVikings.LevelUpView;

internal class Env_CharacterManager : AnimatedGameObject
{
	public Character character;

	private Texture2D texturetodrawherowith;

	public Env_CharacterManager(Player player)
	{
		character = new Character(HeroData.GetHeroPortraitRectangle((HEROTYPE)HeroSelectButtonManager.SelectedJeroForLevellingUp, ref texturetodrawherowith, player.herostatusinfo.herostatuses[HeroSelectButtonManager.SelectedJeroForLevellingUp].GetEvolutionLevel() == 1), Game1.Rnd, SceneData.PixelScale, 500f, 3f, _WorldOffsetDraw: true);
		character.vLocation = new Vector2(Sengine.WorldOriginandScale.X + 300f, 0f);
		character.WalkSpeed = 500f;
		character.TargetLocation.X = Sengine.WorldOriginandScale.X;
	}

	public void UpdateEnv_CharacterManager(float DeltaTime)
	{
		character.UpdateCharacter(DeltaTime);
	}

	public void DrawEnv_CharacterManager(SpriteBatch pointspritebatch, bool LightningWhiteFlashIsOn)
	{
		if (LightningWhiteFlashIsOn)
		{
			character.SetAllColours(0f, 0f, 0f);
			character.DrawCharacter(pointspritebatch, texturetodrawherowith, Vector2.Zero);
			character.SetAllColours(1f, 1f, 1f);
		}
		else
		{
			character.DrawCharacter(pointspritebatch, texturetodrawherowith, Vector2.Zero);
		}
	}
}
