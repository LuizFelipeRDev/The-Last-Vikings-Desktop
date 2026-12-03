using System.Collections.Generic;
using Spring.Comms;

namespace TinyNiceVikings.Game.SocialGameStatus;

internal class Friends_ScoresBeaten
{
	public List<S_BeatPair> PeropleDefeated;

	public void JustBeatPerson(string UID, SocialType socialtype)
	{
		if (PeropleDefeated == null)
		{
			PeropleDefeated = new List<S_BeatPair>();
		}
		S_BeatPair item = new S_BeatPair(UID, socialtype);
		PeropleDefeated.Add(item);
	}
}
