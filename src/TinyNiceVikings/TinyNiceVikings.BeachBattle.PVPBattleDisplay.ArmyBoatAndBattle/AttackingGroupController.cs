using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter;
using SEngine;
using TinyNiceVikings.Game.GameBoat.BoatArmy.Behavior;
using TinyNiceVikings.Game.PlayerProjectileSystem;
using TinyNiceVikings.LandBattles.LandBattleCombat;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings.BeachBattle.PVPBattleDisplay.ArmyBoatAndBattle;

internal class AttackingGroupController
{
	private Vector2 ATTACK_OFFSET = new Vector2(0f, -45f);

	private Vector2 ATTACK_INTERVAL_MINMAX = new Vector2(0.1f, 0.3f);

	private float CHANCE_TO_MISS;

	public List<Character> aliveCharacters;

	public List<bool> opponentsTaggedForDeath;

	private int LeftEnemiesNotDeathTagged;

	public List<Character> aliveOpponents;

	private PVPBattleProjectileManager projectileManager;

	private List<Weapon> weaponSelectionList;

	private float attackInterval = 0f;

	private float targetInterval = 0f;

	private bool isAttacking = false;

	private bool doneattacking = false;

	private int numOfOpponentsToLeaveAlive;

	private int NumberOfTargetsAtStart_incrementedDownwardsOnEachKill;

	private bool ExtendedBattle;

	private int GuarnteedNumberOfMissesBeforeEachtHit;

	private int DefauktGuarnteedNumberOfMissesBeforeEachtHit;

	private List<Character> Ref_OpponentsList;

	public AttackingGroupController(List<Character> _characters, List<Character> _opponents, int opponentsToBeLeftAlive, bool _ExtendedBattle = false, int _GuarnteedNumberOfMissesBeforeEachtHit = 0)
	{
		Ref_OpponentsList = _opponents;
		for (int i = 0; i < _opponents.Count; i++)
		{
			_opponents[i].SpecialUseInt = 0;
		}
		DefauktGuarnteedNumberOfMissesBeforeEachtHit = _GuarnteedNumberOfMissesBeforeEachtHit;
		GuarnteedNumberOfMissesBeforeEachtHit = _GuarnteedNumberOfMissesBeforeEachtHit;
		ExtendedBattle = _ExtendedBattle;
		CHANCE_TO_MISS = 0.2f;
		if (ExtendedBattle)
		{
			CHANCE_TO_MISS = 0.5f;
		}
		weaponSelectionList = new List<Weapon>();
		aliveCharacters = _characters.GetRange(0, _characters.Count);
		aliveOpponents = _opponents.GetRange(0, _opponents.Count);
		projectileManager = new PVPBattleProjectileManager();
		opponentsTaggedForDeath = new List<bool>();
		LeftEnemiesNotDeathTagged = 0;
		numOfOpponentsToLeaveAlive = opponentsToBeLeftAlive;
		aliveOpponents = new List<Character>();
		for (int j = 0; j < _opponents.Count; j++)
		{
			if (_opponents[j].bActive)
			{
				LeftEnemiesNotDeathTagged++;
				NumberOfTargetsAtStart_incrementedDownwardsOnEachKill++;
				opponentsTaggedForDeath.Add(item: false);
				aliveOpponents.Add(_opponents[j]);
			}
		}
	}

	public int GetNumberOfCharactersAlive()
	{
		aliveCharacters.RemoveAll(isInactive);
		int num = 0;
		for (int i = 0; i < aliveCharacters.Count; i++)
		{
			if (aliveCharacters[i].bActive)
			{
				num++;
			}
		}
		return num;
	}

	public int GetRemainingOpponentsToKill()
	{
		return aliveOpponents.Count - numOfOpponentsToLeaveAlive;
	}

	public void StartAttack()
	{
		isAttacking = true;
		attackInterval = 0f;
		targetInterval = GetAttackInterval();
	}

	public void StopAttack()
	{
		isAttacking = false;
	}

	private float GetAttackInterval()
	{
		return ATTACK_INTERVAL_MINMAX.X + (float)Game1.Rnd.NextDouble() * (ATTACK_INTERVAL_MINMAX.Y - ATTACK_INTERVAL_MINMAX.X);
	}

	private int GetRandomCharacterIndex()
	{
		return Game1.Rnd.Next(aliveCharacters.Count);
	}

	private int GetRandomOpponentIndexOld()
	{
		return Game1.Rnd.Next(aliveOpponents.Count);
	}

	private Character GetGuyToHit(bool IsForKill, bool ReturnNullIfNoEnemy = false)
	{
		int index = Game1.Rnd.Next(0, Ref_OpponentsList.Count);
		bool flag = true;
		if (IsForKill)
		{
			flag = false;
			for (int i = 0; i < Ref_OpponentsList.Count; i++)
			{
				if (!flag && Ref_OpponentsList[i].SpecialUseInt == 0 && Ref_OpponentsList[i].bActive)
				{
					index = i;
					StaticIntForCount.KillIndex_UID++;
					Ref_OpponentsList[i].SpecialUseInt = StaticIntForCount.KillIndex_UID;
					if (StaticIntForCount.KillIndex_UID > 10000)
					{
						StaticIntForCount.KillIndex_UID = 0;
					}
					flag = true;
				}
			}
			if (!flag)
			{
				if (ReturnNullIfNoEnemy)
				{
					return null;
				}
				index = 0;
			}
		}
		return Ref_OpponentsList[index];
	}

	private Character getguytohit_IfAllaretaken(List<FallFromBoatController> fallfromboatcontrollers)
	{
		bool flag = false;
		for (int i = 0; i < Ref_OpponentsList.Count; i++)
		{
			if (flag)
			{
				continue;
			}
			bool flag2 = false;
			if (!Ref_OpponentsList[i].bActive)
			{
				continue;
			}
			for (int j = 0; j < fallfromboatcontrollers.Count; j++)
			{
				if (!flag2 && fallfromboatcontrollers[j].characterRef == Ref_OpponentsList[i])
				{
					flag2 = true;
				}
			}
			if (!flag2)
			{
				flag = true;
				return Ref_OpponentsList[i];
			}
		}
		if (!flag)
		{
		}
		return null;
	}

	private int GetRandomOpponentIndex(bool IsForKill)
	{
		int num = Game1.Rnd.Next(0, LeftEnemiesNotDeathTagged);
		int num2 = -1;
		bool flag = false;
		int num3 = 0;
		for (int i = 0; i < opponentsTaggedForDeath.Count; i++)
		{
			if (!opponentsTaggedForDeath[i] && !flag)
			{
				num2++;
				if (num2 == num)
				{
					flag = true;
					num3 = i;
				}
			}
		}
		if (IsForKill)
		{
			opponentsTaggedForDeath[num3] = true;
			LeftEnemiesNotDeathTagged--;
		}
		return num3;
	}

	private void UpdateAliveLists()
	{
		aliveCharacters.RemoveAll(isInactive);
		for (int num = aliveOpponents.Count - 1; num > -1; num--)
		{
			if (!aliveOpponents[num].bActive)
			{
				aliveOpponents.RemoveAt(num);
				if (num < opponentsTaggedForDeath.Count)
				{
					opponentsTaggedForDeath.RemoveAt(num);
				}
			}
		}
	}

	private bool isInactive(Character mychar)
	{
		return !mychar.bActive;
	}

	public void PopulateWeaponList(List<Vector2Int> weaponList)
	{
		List<Weapon> list = new List<Weapon>();
		for (int i = 0; i < weaponList.Count; i++)
		{
			if (weaponList[i].X != -1)
			{
				Weapon x = (Weapon)weaponList[i].X;
				if (PlayerProjectileUtility.Check_ThrowableWeapon(x))
				{
					weaponSelectionList.Add(x);
				}
			}
		}
		if (weaponSelectionList.Count == 0)
		{
			weaponSelectionList.Add(Weapon.None);
		}
	}

	public bool UpdateAttackingGroupController(float DeltaTime, out List<Character> deathTargets, bool IsEnemyAttackingPlayer_DuringLandbattle = false, bool ThisArmyWon = false, bool UseThisArmyWonToDoubleCheck = false, List<LandBattleEnemy> landbattleenemyOffsets = null)
	{
		if (isAttacking)
		{
			attackInterval += DeltaTime;
		}
		if (attackInterval > targetInterval)
		{
			UpdateAliveLists();
			if (aliveCharacters.Count > 0 && aliveOpponents.Count > 0)
			{
				Character character = aliveCharacters[GetRandomCharacterIndex()];
				Character character2 = aliveOpponents[GetRandomOpponentIndexOld()];
				Weapon weaponType = weaponSelectionList[Game1.Rnd.Next(0, weaponSelectionList.Count)];
				doneattacking = aliveOpponents.Count <= numOfOpponentsToLeaveAlive;
				Vector2 vector = ATTACK_OFFSET;
				if (IsEnemyAttackingPlayer_DuringLandbattle && landbattleenemyOffsets != null)
				{
					for (int i = 0; i < landbattleenemyOffsets.Count; i++)
					{
						if (landbattleenemyOffsets[i].characterREF_DoNotTouchThisUnderAnyCircumstances == character)
						{
							vector = landbattleenemyOffsets[i].FireLocation * character.scale;
							vector += landbattleenemyOffsets[i].ExtraDrawOffset;
						}
					}
				}
				double num = (float)Game1.Rnd.Next(9, 101) * 0.01f;
				if (num > (double)CHANCE_TO_MISS && !doneattacking && GuarnteedNumberOfMissesBeforeEachtHit <= 0)
				{
					projectileManager.FireProjectileToKill(character.vLocation + vector, weaponType, character2);
					GuarnteedNumberOfMissesBeforeEachtHit = DefauktGuarnteedNumberOfMissesBeforeEachtHit;
				}
				else
				{
					projectileManager.FireProjectileToMiss(character.vLocation + vector, weaponType, character2.vLocation + ATTACK_OFFSET);
					GuarnteedNumberOfMissesBeforeEachtHit--;
				}
				attackInterval = 0f;
				targetInterval = GetAttackInterval();
			}
			else
			{
				doneattacking = true;
			}
		}
		projectileManager.UpdatePVPBattleProjectileManager(DeltaTime, out deathTargets, doneattacking);
		for (int num2 = deathTargets.Count - 1; num2 > -1; num2--)
		{
			if (NumberOfTargetsAtStart_incrementedDownwardsOnEachKill > 0 || numOfOpponentsToLeaveAlive == 0)
			{
				NumberOfTargetsAtStart_incrementedDownwardsOnEachKill--;
			}
			else
			{
				deathTargets.RemoveAt(num2);
			}
		}
		return doneattacking;
	}

	public void FlashAllRed()
	{
		for (int i = 0; i < aliveCharacters.Count; i++)
		{
			if (aliveCharacters[i].bActive)
			{
				aliveCharacters[i].SetColours(TargetColoursOnly: false, 0.5f, 1f, 0f, 0f, 1f, 1f, 1f);
			}
		}
	}

	public void UpdateAttackingGroupController_ForRevisedBattleSystem(float DeltaTime, out List<Character> deathTargets, int KillThisManyOpponents, int FireThisManyShotsToMiss, List<FallFromBoatController> fallfromboatcontrollers, int InstantlyKillThisManyEnemies)
	{
		int num = KillThisManyOpponents + FireThisManyShotsToMiss;
		int num2 = KillThisManyOpponents;
		while (num > 0 && aliveCharacters.Count > 0)
		{
			Vector2 aTTACK_OFFSET = ATTACK_OFFSET;
			Character character = aliveCharacters[GetRandomCharacterIndex()];
			Character guyToHit = GetGuyToHit(num2 > 0);
			Weapon weaponType = weaponSelectionList[Game1.Rnd.Next(0, weaponSelectionList.Count)];
			if (num2 > 0)
			{
				num2--;
				projectileManager.FireProjectileToKill(character.vLocation + aTTACK_OFFSET, weaponType, guyToHit);
			}
			else
			{
				projectileManager.FireProjectileToMiss(character.vLocation + aTTACK_OFFSET, weaponType, guyToHit.vLocation + ATTACK_OFFSET);
			}
			num--;
		}
		if (KillThisManyOpponents > 0 || FireThisManyShotsToMiss > 0)
		{
			UpdateAliveLists();
		}
		projectileManager.UpdatePVPBattleProjectileManager(DeltaTime, out deathTargets, doneattacking);
		if (InstantlyKillThisManyEnemies <= 0)
		{
			return;
		}
		for (int i = 0; i < InstantlyKillThisManyEnemies; i++)
		{
			Character guyToHit2 = GetGuyToHit(IsForKill: true, ReturnNullIfNoEnemy: true);
			if (guyToHit2 != null)
			{
				deathTargets.Add(guyToHit2);
				continue;
			}
			guyToHit2 = getguytohit_IfAllaretaken(fallfromboatcontrollers);
			if (guyToHit2 != null)
			{
				deathTargets.Add(guyToHit2);
			}
		}
	}

	public void DrawAttackingGroupController(SpriteBatch pointspritebatch)
	{
		projectileManager.DrawPVPBattleProjectileManager(pointspritebatch);
	}
}
