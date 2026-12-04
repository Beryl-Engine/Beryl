// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.GUI.Layouts;
using Beryl.Math;

namespace Beryl.GUI.Styles;

/// <summary>
/// The result of <see cref="StyleDeclarations"/> cascading.
/// </summary>
public sealed record ComputedStyle(Color Background, float Radius, Thickness Padding)
{
	public static ComputedStyle Default { get; } = new(Color.Transparent, 0, default);

	public static ComputedStyle From(StyleDeclarations d) => new(
		d.Background ?? Default.Background,
		d.Radius ?? Default.Radius,
		d.Padding ?? Default.Padding);
}
