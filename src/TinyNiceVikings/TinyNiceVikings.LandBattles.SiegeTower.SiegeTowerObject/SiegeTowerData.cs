using Microsoft.Xna.Framework;

namespace TinyNiceVikings.LandBattles.SiegeTower.SiegeTowerObject;

internal class SiegeTowerData
{
	internal static Rectangle GetWheel(float FrameRateAtStandardMovementSpeed, ref int Frames)
	{
		Frames = 1;
		return Game1.WHitePixelRect;
	}

	internal static Rectangle GetTowerPieceRectangle(SiegeTowerRoomType siegetowerpiece, float FrameRateAtStandardMovementSpeed, ref int Frames)
	{
		Rectangle wHitePixelRect = Game1.WHitePixelRect;
		switch (siegetowerpiece)
		{
		case SiegeTowerRoomType.Base_L1:
			wHitePixelRect = Game1.WHitePixelRect;
			break;
		case SiegeTowerRoomType.Quarters_L2:
			wHitePixelRect = Game1.WHitePixelRect;
			break;
		case SiegeTowerRoomType.Quarters_L3:
			wHitePixelRect = Game1.WHitePixelRect;
			break;
		case SiegeTowerRoomType.Quarters_L4:
			wHitePixelRect = Game1.WHitePixelRect;
			break;
		case SiegeTowerRoomType.Quarters_L5:
			wHitePixelRect = Game1.WHitePixelRect;
			break;
		case SiegeTowerRoomType.Quarters_L6:
			wHitePixelRect = Game1.WHitePixelRect;
			break;
		case SiegeTowerRoomType.Quarters_L7:
			wHitePixelRect = Game1.WHitePixelRect;
			break;
		case SiegeTowerRoomType.ConstructionState0:
			wHitePixelRect = Game1.WHitePixelRect;
			break;
		case SiegeTowerRoomType.ConstructionState1:
			wHitePixelRect = Game1.WHitePixelRect;
			break;
		case SiegeTowerRoomType.ConstructionState2:
			wHitePixelRect = Game1.WHitePixelRect;
			break;
		case SiegeTowerRoomType.ConstructionState3:
			wHitePixelRect = Game1.WHitePixelRect;
			break;
		case SiegeTowerRoomType.ConstructionState4:
			wHitePixelRect = Game1.WHitePixelRect;
			break;
		}
		return wHitePixelRect;
	}
}
