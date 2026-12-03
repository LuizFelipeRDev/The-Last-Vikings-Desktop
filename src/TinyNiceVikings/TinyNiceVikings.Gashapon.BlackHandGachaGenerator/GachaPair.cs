using SEngine;
using SEngine.Localization;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.LootUsage;

namespace TinyNiceVikings.Gashapon.BlackHandGachaGenerator;

internal class GachaPair
{
	public LootType loottype;

	private GACHATYPE gachatype;

	public int CountOrIndex;

	public int HackSilverCost;

	public RarityDropType rarity_droptype;

	public int Weapon_Or_Hero_Or_Pet_Level;

	public int Evolution_OrPetTokenCount;

	public int HSo;

	public void SetGachaType(GACHATYPE _gachatype, bool IsSpecialCaseShouldAlwaysBeFalse = false)
	{
		gachatype = _gachatype;
	}

	public GACHATYPE GetGachaType()
	{
		return gachatype;
	}

	public void SetHeroType(Player player, HSData hsdata, DropLocation droploc)
	{
		HSo = -1;
		gachatype = GACHATYPE.Hero;
		if (gachatype == GACHATYPE.Hero && player.herostatusinfo.herostatuses[CountOrIndex].Getherocollectedstatus() != HeroCollectedState.NeverBeenFound)
		{
			HSo = hsdata.GetHSDropforHero((HEROTYPE)CountOrIndex, Weapon_Or_Hero_Or_Pet_Level, Evolution_OrPetTokenCount, droploc);
		}
	}

	internal static string GetRarityDropTypeToString(RarityDropType rarity)
	{
		string result = " ";
		switch (rarity)
		{
		case RarityDropType.Rare:
			result = Localization.GetText(424);
			break;
		case RarityDropType.VeryRare:
			result = "X-RARE";
			break;
		case RarityDropType.UltraRare:
			result = "XX-RARE";
			break;
		}
		return result;
	}

	internal static string GetGachaTyoeToString(GACHATYPE _gachatype, LootType loottype)
	{
		string result = Localization.GetText(411);
		if (_gachatype == GACHATYPE.Resource)
		{
			result = LootTypes.GetLootTypeToString(loottype);
		}
		else if (_gachatype == GACHATYPE.Hero)
		{
			result = Localization.GetText(410);
		}
		else if (_gachatype == GACHATYPE.Weapon || _gachatype == GACHATYPE.RareWeapon)
		{
			result = Localization.GetText(409);
		}
		else
		{
			switch (_gachatype)
			{
			case GACHATYPE.Recruits:
				result = Localization.GetText(417);
				break;
			case GACHATYPE.PremiumCurrency:
				result = Localization.GetText(414);
				break;
			case GACHATYPE.PetToken:
				result = Localization.GetText(423);
				break;
			}
		}
		return result;
	}

	public void SaveThisGacha(Writer writer)
	{
		writer.WriteByte("b", (byte)loottype);
		writer.WriteByte("b", (byte)gachatype);
		writer.WriteInt("b", CountOrIndex);
		writer.WriteInt("b", HackSilverCost);
		writer.WriteByte("b", (byte)rarity_droptype);
		writer.WriteInt("b", Weapon_Or_Hero_Or_Pet_Level);
		writer.WriteInt("b", Evolution_OrPetTokenCount);
		writer.WriteInt("b", HSo);
	}

	public void LoadThisGacha(Reader reader)
	{
		byte _out = 0;
		reader.ReadByte("b", ref _out);
		loottype = (LootType)_out;
		reader.ReadByte("b", ref _out);
		gachatype = (GACHATYPE)_out;
		reader.ReadInt("b", ref CountOrIndex);
		reader.ReadInt("b", ref HackSilverCost);
		reader.ReadByte("b", ref _out);
		rarity_droptype = (RarityDropType)_out;
		reader.ReadInt("b", ref Weapon_Or_Hero_Or_Pet_Level);
		reader.ReadInt("b", ref Evolution_OrPetTokenCount);
		reader.ReadInt("b", ref HSo);
	}
}
