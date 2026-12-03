using TinyNiceVikings.HeroInfo;

namespace TinyNiceVikings.Adverts_Custom.AdData;

internal class CharacterText
{
	public string Text;

	public HEROTYPE GuyToSpeak;

	public CharacterText(string _Text, HEROTYPE _GuyToSpeak)
	{
		Text = _Text;
		GuyToSpeak = _GuyToSpeak;
	}
}
