using SEngine;

namespace PixelCharacter.CustomisationScreen;

internal class SubPieceResult : ButtonResultBaseClass
{
	public enum CustomisationButtonResultType
	{
		Feet,
		Pants,
		Skirt,
		Shirt,
		Full,
		Hair,
		Hat,
		PressedPrevious,
		PressedNext,
		ConfirmOutfit,
		CancelOutfit,
		FinishedEditingOutfit
	}

	public CustomisationButtonResultType resulttype;

	public SubPieceResult(CustomisationButtonResultType _resulttype)
	{
		resulttype = _resulttype;
	}
}
