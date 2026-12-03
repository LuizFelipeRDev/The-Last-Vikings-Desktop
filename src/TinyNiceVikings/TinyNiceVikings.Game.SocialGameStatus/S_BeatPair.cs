using Spring.Comms;

namespace TinyNiceVikings.Game.SocialGameStatus;

internal class S_BeatPair
{
	public string UID;

	public SocialType socialtype;

	public S_BeatPair(string _uid, SocialType _socialtype)
	{
		UID = _uid;
	}
}
