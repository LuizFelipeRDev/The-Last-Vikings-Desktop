using Microsoft.Xna.Framework;
using PixelCharacter.Speech;

namespace TinyNiceVikings.GenericUI;

internal class VikingSpeechBubbleGenerator
{
	internal static SpeechBubbleParams GetVikingsSpeechBubbleParams()
	{
		SpeechBubbleParams speechBubbleParams = null;
		return new SpeechBubbleParams(new Rectangle(0, 111, 3, 3), new Rectangle(35, 111, 3, 3), new Rectangle(0, 122, 3, 3), new Rectangle(35, 122, 3, 3), new Rectangle(3, 111, 1, 3), new Rectangle(3, 122, 1, 3), new Rectangle(0, 114, 3, 1), new Rectangle(35, 114, 3, 1), new Rectangle(3, 114, 1, 1), new Rectangle(5, 124, 11, 7), new Rectangle(20, 124, 11, 7), 2f, new Vector2(3f, 3f));
	}
}
