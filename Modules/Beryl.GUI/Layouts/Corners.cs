// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

namespace Beryl.GUI.Layouts;

/// <summary>
/// A radius for each corner of a rectangle.
/// </summary>
public readonly record struct Corners(float TopLeft, float TopRight, float BottomRight, float BottomLeft)
{
	public float Left => TopLeft;
	public float Top => TopRight;
	public float Right => BottomRight;
	public float Bottom => BottomLeft;

	public Corners(float uniform) : this(uniform, uniform, uniform, uniform) { }
	public Corners(float horizontal, float vertical) : this(horizontal, vertical, horizontal, vertical) { }

	public static implicit operator Corners(float uniform) => new(uniform);
	public static implicit operator Corners(Thickness thickness) => new(thickness.Left, thickness.Top, thickness.Right, thickness.Bottom);
	public static implicit operator Thickness(Corners corners) => new(corners.TopLeft, corners.TopRight, corners.BottomRight, corners.BottomLeft);
}
