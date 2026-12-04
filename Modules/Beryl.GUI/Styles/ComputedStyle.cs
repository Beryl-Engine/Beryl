// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.GUI.Layouts;
using Beryl.Math;

namespace Beryl.GUI.Styles;

/// <summary>
/// The result of <see cref="StyleDeclarations"/> cascading.
/// </summary>
public sealed record ComputedStyle(Color BackgroundColor, Color Color, Corners Radius, Thickness Padding, TextAlign TextAlign)
{
	public static ComputedStyle Default { get; } = new(Color.Transparent, Color.Black, default, default, default);

	public static ComputedStyle From(StyleDeclarations d) => new(
		d.BackgroundColor ?? Default.BackgroundColor,
		d.Color ?? Default.Color,
		d.Radius ?? Default.Radius,
		d.Padding ?? Default.Padding,
		d.TextAlign ?? Default.TextAlign);
}
