// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.GUI.Layouts;
using Beryl.Math;

namespace Beryl.GUI.Styles;

public enum TextAlign
{
	Left,
	Right,
	Center
}

public class StyleDeclarations
{
	/// <summary> The <see cref="Color"/> to draw the background with. </summary>
	public Color? BackgroundColor { get; set; }

	/// <summary> The <see cref="Color"/> to draw text with. </summary>
	public Color? Color { get; set; }

	/// <summary> Background corner radii. </summary>
	public Corners? Radius { get; set; }

	public Thickness? Padding { get; set; }

	public TextAlign? TextAlign { get; set; }

	public StyleDeclarations Over(StyleDeclarations weaker) => new()
	{
		BackgroundColor = BackgroundColor ?? weaker.BackgroundColor,
		Color = Color ?? weaker.Color,
		Radius = Radius ?? weaker.Radius,
		Padding = Padding ?? weaker.Padding,
		TextAlign = TextAlign ?? weaker.TextAlign
	};
}
