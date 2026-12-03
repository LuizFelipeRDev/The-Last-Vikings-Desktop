using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter;
using TinyNiceVikings.Game.GameBoat.BoatArmy.Behavior;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.Game.GameBoat.BoatArmy;

internal class RowerCharacter
{
	public Vector2 vLocation = Vector2.Zero;

	private Character character;

	private CharacterBehaviorManager behaviorManager;

	private bool hasFallen = false;

	public bool HasFallen => hasFallen;

	public Character pixelCharacter => character;

	public RowerCharacter(float scale, int rowerindex, float floorY, Player player)
	{
		Texture2D DrawWithThisTexture = AssetContainer.PeopleSheet;
		scale = SceneData.PixelScale;
		if (rowerindex == 0)
		{
			character = new Character(HeroData.GetHeroPortraitRectangle((HEROTYPE)player.herostatusinfo.PrimarySelectedHeroID, ref DrawWithThisTexture, player.herostatusinfo.herostatuses[player.herostatusinfo.PrimarySelectedHeroID].GetEvolutionLevel() == 1), Game1.Rnd, SceneData.PixelScale, 150f, 0.5f);
			character.WillWorldOffsetDraw = true;
		}
		else
		{
			character = RaidCharacterManager.RaidCharacters[rowerindex];
		}
		behaviorManager = new CharacterBehaviorManager(character, scale, rowerindex, floorY, player, DrawWithThisTexture);
	}

	public void DoRow(float speedMod = 1f, bool force = true)
	{
		behaviorManager.DoRow(speedMod, force);
	}

	public void FallOffBoat()
	{
		hasFallen = true;
		behaviorManager.FallOffBoat();
	}

	public void UpdateRowerCharacter(float dt)
	{
		behaviorManager.Update(dt);
	}

	public void DrawCharacter(SpriteBatch pointspritebatch)
	{
		behaviorManager.DrawCharacter(pointspritebatch, vLocation);
	}

	public void DrawOar(SpriteBatch pointspritebatch)
	{
		behaviorManager.DrawFront(pointspritebatch, vLocation);
	}
}
