namespace PixelCharacter.Component;

public static class ComponentSelector
{
	public static IComponent GetComponent(char selector)
	{
		IComponent component = null;
		if (selector == '#')
		{
			return new SkinColourComponent();
		}
		return null;
	}
}
