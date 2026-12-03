using SEngine.Objects;

namespace PixelCharacter.CustomisationScreen;

internal class NinePieceFrameGenerator
{
	internal static NinePieceFrame GetNinePieceFrameForCharacterCreationScreen()
	{
		NinePieceFrame ninePieceFrame = new NinePieceFrame(CustomisationDrawRectData.customisationScreenFrameDefault);
		ninePieceFrame.middlePiece.SetAlpha(AlphaTargetOnly: false, 1f, 1f, 1f);
		ninePieceFrame.rightPiece.SetAllColours(CustomisationScreenMasterManager.frameColour.X, CustomisationScreenMasterManager.frameColour.Y, CustomisationScreenMasterManager.frameColour.Z);
		ninePieceFrame.middlePiece.SetAllColours(CustomisationScreenMasterManager.frameColour.X, CustomisationScreenMasterManager.frameColour.Y, CustomisationScreenMasterManager.frameColour.Z);
		return ninePieceFrame;
	}

	internal static NinePieceFrame GetNinePieceFrameForSubPieceButton(float borderScale)
	{
		return new NinePieceFrame(CustomisationDrawRectData.customisationScreenButtonDefault);
	}
}
