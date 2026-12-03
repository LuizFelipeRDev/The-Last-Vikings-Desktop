using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter;
using SEngine.Objects;
using TinyNiceVikings.LandBattles.Mounts;

namespace TinyNiceVikings.LandBattles.LandBattleCombat;

internal class CharacterMobMovementController
{
	public List<Character> MobGuys;

	public Vector2 CurrentMobTargetLocation;

	private List<SimpleSinJumpController_Depricated> jumpcontrolers;

	public bool HasReachedTarget;

	public CharacterMobMovementController(List<Character> characters)
	{
		MobGuys = characters;
		jumpcontrolers = new List<SimpleSinJumpController_Depricated>();
		for (int i = 0; i < MobGuys.Count; i++)
		{
			SimpleSinJumpController_Depricated item = new SimpleSinJumpController_Depricated();
			jumpcontrolers.Add(item);
		}
	}

	public void SetFacingDIrection(bool FaceLeft)
	{
		float facingRightMultiplier = 1f;
		if (FaceLeft)
		{
			facingRightMultiplier = -1f;
		}
		for (int i = 0; i < MobGuys.Count; i++)
		{
			MobGuys[i].FacingRightMultiplier = facingRightMultiplier;
		}
	}

	public void SetMobPositionTarget(Vector2 TargetPoint, float WidthForSpread, bool Instant = false)
	{
		HasReachedTarget = false;
		CurrentMobTargetLocation = TargetPoint;
		for (int i = 0; i < MobGuys.Count; i++)
		{
			float x = TargetPoint.X;
			if (WidthForSpread > 0f)
			{
				x = Game1.Rnd.Next((int)(TargetPoint.X - WidthForSpread * 0.5f), (int)(TargetPoint.X + WidthForSpread * 0.5f));
			}
			MobGuys[i].TargetLocation.X = x;
			MobGuys[i].TargetLocation.Y = TargetPoint.Y;
			if (Instant)
			{
				MobGuys[i].vLocation = MobGuys[i].TargetLocation;
			}
		}
	}

	public void JumpToPosition(Vector2 TargetPosition, float WidthForSpread, int IndexForJumper = -1, float JumpHeight = -400f)
	{
		int num = (int)(WidthForSpread * 0.5f);
		if (IndexForJumper != -1)
		{
			jumpcontrolers[IndexForJumper].StartJump(new Vector2(TargetPosition.X + (float)Game1.Rnd.Next(-num, num)), MobGuys[IndexForJumper].vLocation, JumpHeight, 0, Game1.Rnd, MobGuys[IndexForJumper].WalkSpeed);
			return;
		}
		for (int i = 0; i < jumpcontrolers.Count; i++)
		{
			jumpcontrolers[i].StartJump(new Vector2(TargetPosition.X + (float)Game1.Rnd.Next(-num, num), TargetPosition.Y), MobGuys[i].vLocation, JumpHeight, 0, Game1.Rnd, MobGuys[i].WalkSpeed);
		}
	}

	public void AddUnitToExistingMob(Character character)
	{
		MobGuys.Add(character);
		SimpleSinJumpController_Depricated item = new SimpleSinJumpController_Depricated();
		jumpcontrolers.Add(item);
	}

	public bool UpdateCharacterMobMovementController(float DeltaTime, MountManager mountmanager)
	{
		bool flag = true;
		for (int i = 0; i < MobGuys.Count; i++)
		{
			MobGuys[i].UpdateCharacter(DeltaTime);
			if (jumpcontrolers[i].Active)
			{
				flag = false;
				MobGuys[i].vLocation = jumpcontrolers[i].UpdateJumpAction(DeltaTime);
				MobGuys[i].TargetLocation = MobGuys[i].vLocation;
			}
			else if (MobGuys[i].vLocation != MobGuys[i].TargetLocation)
			{
				flag = false;
			}
			mountmanager?.UpdateMountManager(MobGuys[i], DeltaTime, i);
		}
		if (!HasReachedTarget && flag)
		{
			HasReachedTarget = true;
			return HasReachedTarget;
		}
		return false;
	}

	public void DrawCharacterMobMovementController(SpriteBatch pointspritebatch, List<LandBattleEnemy> landbatleenemies, MountManager mountmanager)
	{
		for (int i = 0; i < MobGuys.Count; i++)
		{
			if (MobGuys[i].bActive)
			{
				Vector2 Offset = Vector2.Zero;
				if (landbatleenemies != null && landbatleenemies.Count >= i && landbatleenemies[i].characterREF_DoNotTouchThisUnderAnyCircumstances == MobGuys[i])
				{
					Offset = landbatleenemies[i].ExtraDrawOffset;
				}
				mountmanager?.SetOffset(MobGuys[i], i, ref Offset, pointspritebatch);
				if (MobGuys[i].texturePointer != null)
				{
					MobGuys[i].DrawCharacterWithInternalTexturePointer(pointspritebatch, AssetContainer.RevisedPixelFont, Offset);
				}
				else
				{
					MobGuys[i].DrawCharacter(pointspritebatch, AssetContainer.PeopleSheet, Offset, _isDrawingBaseObject: true, _isUsingScreenReductionMultiplier: false);
				}
				mountmanager?.DrawMountManager(MobGuys[i], i, ref Offset, pointspritebatch);
			}
		}
	}
}
