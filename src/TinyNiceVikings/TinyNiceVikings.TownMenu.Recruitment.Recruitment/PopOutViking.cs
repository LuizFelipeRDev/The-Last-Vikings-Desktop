using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter;
using SEngine;
using TinyNiceVikings.TownMenu.Army;

namespace TinyNiceVikings.TownMenu.Recruitment.Recruitment;

internal class PopOutViking
{
	public bool Active;

	private Character viking;

	private float Speed;

	private Vector2 Velocity;

	private bool HasLanded;

	private Vector2 Gravity;

	public void PopOutNewViking(Character _viking)
	{
		HasLanded = false;
		viking = _viking;
		Velocity = new Vector2(Game1.Rnd.Next(150, 180), -Game1.Rnd.Next(150, 220));
		Gravity = new Vector2(0f, 4f);
		Speed = Game1.Rnd.Next(500, 510);
		Active = true;
		HasLanded = false;
		viking.TargetLocation = viking.vLocation;
		viking.IsAnimating = false;
		viking.WalkSpeed = 0f;
	}

	public void UpdatePopOutViking(float DeltaTime, TownArmyManager townarmymanager, Player player, ref int GuysWalkingAroundWaitingToBeConvertedInToPlayerUnits)
	{
		if (!Active)
		{
			return;
		}
		if (!HasLanded)
		{
			Velocity += Vector2.One * DeltaTime * Speed * Gravity;
			viking.vLocation += Velocity * DeltaTime;
			viking.TargetLocation = viking.vLocation;
			if (viking.vLocation.Y >= Sengine.ReferenceScreenRes.Y - SceneData.FloorHeight * SceneData.PixelScale)
			{
				HasLanded = true;
				viking.vLocation.Y = Sengine.ReferenceScreenRes.Y - SceneData.FloorHeight * SceneData.PixelScale;
				viking.TargetLocation = viking.vLocation;
				viking.WalkSpeed = Game1.Rnd.Next(220, 300);
				viking.TargetLocation.X = 1040f;
			}
		}
		else
		{
			viking.UpdateCharacter(DeltaTime);
			if (viking.vLocation.X > 1030f)
			{
				ClearAllActiveVikingsOnExitingShop(townarmymanager, player, ref GuysWalkingAroundWaitingToBeConvertedInToPlayerUnits);
			}
		}
	}

	public void ClearAllActiveVikingsOnExitingShop(TownArmyManager townarmymanager, Player player, ref int GuysWalkingAroundWaitingToBeConvertedInToPlayerUnits)
	{
		if (Active)
		{
			GuysWalkingAroundWaitingToBeConvertedInToPlayerUnits--;
			Active = false;
			viking.vLocation = RenderMath.TranslateScreenSpaceToWorldSpace(viking.vLocation);
			townarmymanager.AddExistingViking(viking, AssetContainer.PeopleSheet);
			player.playerarmy.AddUnitToArmy();
		}
	}

	public void DrawPopOutViking(SpriteBatch pointspritebatch)
	{
		if (Active)
		{
			viking.DrawCharacter(pointspritebatch, AssetContainer.PeopleSheet, Vector2.Zero);
		}
	}
}
