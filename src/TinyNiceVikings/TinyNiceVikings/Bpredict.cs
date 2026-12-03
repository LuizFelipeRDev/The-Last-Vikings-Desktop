using SEngine;
using TinyNiceVikings.Gashapon.BlackHandGachaGenerator;

namespace TinyNiceVikings;

internal class Bpredict
{
	public GachaPair Gac;

	public Bpredict(GachaPair gp)
	{
		Gac = gp;
	}

	public Bpredict()
	{
	}

	public void LoadThisBred(Reader reader)
	{
		Gac = new GachaPair();
		Gac.LoadThisGacha(reader);
	}

	public void SaveThisBpre(Writer writer)
	{
		Gac.SaveThisGacha(writer);
	}
}
