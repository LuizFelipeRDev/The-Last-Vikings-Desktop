using System.Collections.Generic;
using SEngine;
using TinyNiceVikings.Adverts_Custom.AdWorld;

namespace TinyNiceVikings.Adverts_Custom.AdData;

internal class AdInfo
{
	public List<CharacterText> Text;

	public AD_WORLD_FLOOR floor;

	public ADVERT_SKYTYPE Sky;

	public AdverBitsType bits;

	public ExternalLinks appstorelinkerShortCut;

	public string ButtonText;

	public string WWWLINK;

	public bool HasGrass;

	public AdInfo(AD_WORLD_FLOOR _AD_WORLD_FLOOR, ADVERT_SKYTYPE _ADVERT_SKYTYPE, AdverBitsType _AdverBitsType, bool _HasGrass, List<CharacterText> TextToSay, string _ButtonText, string WWLink, ExternalLinks extrenallink)
	{
		HasGrass = _HasGrass;
		floor = _AD_WORLD_FLOOR;
		Sky = _ADVERT_SKYTYPE;
		bits = _AdverBitsType;
		Text = TextToSay;
		ButtonText = _ButtonText;
		WWWLINK = WWLink;
		appstorelinkerShortCut = extrenallink;
	}
}
