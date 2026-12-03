using TinyNiceVikings.Gashapon.BlackHandGachaGenerator;

namespace TinyNiceVikings.Network.Events;

internal class EventReard_GachaContainer
{
	public RewardClass rewardtype;

	public int Rank_Or_TokenCount;

	public GachaPair gachapair;

	public EventReard_GachaContainer(GachaPair _gachapair)
	{
		gachapair = _gachapair;
	}
}
