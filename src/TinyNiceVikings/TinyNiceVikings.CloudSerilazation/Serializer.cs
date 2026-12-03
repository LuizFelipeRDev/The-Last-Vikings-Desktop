namespace TinyNiceVikings.CloudSerilazation;

internal class Serializer
{
	internal static string SerializeDataForPVP(Player player)
	{
		return StringGenerator.GeneratePVPString(player);
	}
}
