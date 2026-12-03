using System.Collections.Generic;
using SEngine;
using TinyNiceVikings.Annalytics.gpgs;
using TinyNiceVikings.TownMenu.ShortCuts;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings;

internal class ActiveWeapon
{
	public int BattlesRemainingUntilDestroyed;

	public bool IsCurrentlyInUse;

	public Weapon weapon;

	public int NumberHeldInReserve;

	public int CurrentUpgradeLevel;

	public bool IsNew;

	public int MergeAtemptsForThisLevel;

	internal static int NumberOfBattlesRemainingUntilShowAlert = 3;

	private List<int> LevelledUpCountInReserve;

	private List<int> LevelledUp_CurrentUpgradeLevel;

	public ActiveWeapon(Weapon weapontype)
	{
		LevelledUpCountInReserve = new List<int>();
		LevelledUp_CurrentUpgradeLevel = new List<int>();
		NumberHeldInReserve = -1;
		BattlesRemainingUntilDestroyed = -1;
		weapon = weapontype;
		CurrentUpgradeLevel = 0;
		IsNew = false;
		MergeAtemptsForThisLevel = 0;
	}

	public void GiveNewWeaponToThisSlot(Player player)
	{
		if (NumberHeldInReserve == -1)
		{
			BattlesRemainingUntilDestroyed = WeaponData.GetNumberOfBattlesThisWeaponSurvivesFor(weapon);
			NumberHeldInReserve = 0;
			IsNew = true;
			ShortCutmanager.NewWeapon = true;
			player.stats.TotalUniqueWeaponsFound++;
			player.achievements.HasFoundAWeapon(player.stats.TotalUniqueWeaponsFound);
			Gpgs_Weapons.FoundANewUniqueWeapon();
		}
		else if (NumberHeldInReserve > 0)
		{
			ShortCutmanager.UpgradeWeapon = true;
		}
		Gpgs_Weapons.FoundAWeapon_IncludesDuplicates();
		NumberHeldInReserve++;
		if (NumberHeldInReserve == 1)
		{
			BattlesRemainingUntilDestroyed = WeaponData.GetNumberOfBattlesThisWeaponSurvivesFor(weapon);
		}
	}

	public void BattleComplete_WeaponTakesDamage()
	{
		BattlesRemainingUntilDestroyed--;
		if (BattlesRemainingUntilDestroyed < NumberOfBattlesRemainingUntilShowAlert)
		{
			ShortCutmanager.WeaponFix = true;
		}
		if (BattlesRemainingUntilDestroyed >= 0)
		{
		}
	}

	public void AssignThisWeaponToAWeaponSlot()
	{
		if (BattlesRemainingUntilDestroyed == 0 && NumberHeldInReserve > 0)
		{
			BattlesRemainingUntilDestroyed = WeaponData.GetNumberOfBattlesThisWeaponSurvivesFor(weapon);
		}
	}

	public void SaveThisWeapon(Writer writer)
	{
		writer.WriteInt("w", BattlesRemainingUntilDestroyed);
		writer.WriteBool("w", IsCurrentlyInUse);
		writer.WriteInt("w", (int)weapon);
		writer.WriteInt("w", NumberHeldInReserve);
		writer.WriteInt("w", CurrentUpgradeLevel);
		writer.WriteBool("w", IsNew);
		writer.WriteInt("w", MergeAtemptsForThisLevel);
	}

	public void LoadThisWeapon(Reader reader)
	{
		reader.ReadInt("w", ref BattlesRemainingUntilDestroyed);
		reader.ReadBool("w", ref IsCurrentlyInUse);
		int _out = 0;
		reader.ReadInt("w", ref _out);
		weapon = (Weapon)_out;
		reader.ReadInt("w", ref NumberHeldInReserve);
		reader.ReadInt("w", ref CurrentUpgradeLevel);
		reader.ReadBool("w", ref IsNew);
		reader.ReadInt("w", ref MergeAtemptsForThisLevel);
	}

	public void SaveV33(Writer writer)
	{
		writer.WriteInt("w", LevelledUpCountInReserve.Count);
		for (int i = 0; i < LevelledUpCountInReserve.Count; i++)
		{
			writer.WriteInt("w", LevelledUpCountInReserve[i]);
			writer.WriteInt("w", LevelledUp_CurrentUpgradeLevel[i]);
		}
	}

	public void LoadV33(Reader reader)
	{
		int _out = -1;
		reader.ReadInt("w", ref _out);
		LevelledUpCountInReserve = new List<int>();
		LevelledUp_CurrentUpgradeLevel = new List<int>();
		int _out2 = 0;
		for (int i = 0; i < _out; i++)
		{
			reader.ReadInt("w", ref _out2);
			LevelledUpCountInReserve.Add(_out2);
			reader.ReadInt("w", ref _out2);
			LevelledUp_CurrentUpgradeLevel.Add(_out2);
		}
	}
}
