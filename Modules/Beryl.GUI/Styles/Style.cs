// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.Math;

namespace Beryl.GUI.Styles;

public enum TextAlign
{
	Left,
	Right,
	Center
}

public enum FontWeight
{
	Normal = 400,
	Bold = 700
}

/// <summary>
/// The styling for a <see cref="Widgets.Widget"/>.
/// </summary>
/// <remarks>
/// Values assigned through the public properties are explicit overrides for that <see cref="Widgets.Widget"/>. Any value that is not explicitly assigned is resolved from the active <see cref="StyleSheet"/>s.
/// </remarks>
public sealed class Style
{
	private static readonly Color DefaultBackgroundColor = Color.Transparent;
	private static readonly Color DefaultColor = Color.Black;
	private static readonly Color DefaultOutlineColor = Color.Transparent;

	/// <summary> The <see cref="Color"/> to draw the background with. </summary>
	public Color BackgroundColor
	{
		get => backgroundColor ?? computed?.backgroundColor ?? DefaultBackgroundColor;
		set => backgroundColor = value;
	}

	/// <summary> The <see cref="Color"/> to draw the outline with. </summary>
	public Color OutlineColor
	{
		get => outlineColor ?? computed?.outlineColor ?? DefaultOutlineColor;
		set => outlineColor = value;
	}

	/// <summary> The width of the solid outline. A width of zero disables the outline. </summary>
	public float OutlineWidth
	{
		get => outlineWidth ?? computed?.outlineWidth ?? 0;
		set => outlineWidth = value;
	}

	/// <summary> The <see cref="Color"/> to draw text with. </summary>
	public Color Color
	{
		get => color ?? computed?.color ?? DefaultColor;
		set => color = value;
	}

	/// <summary> Background corner radii. </summary>
	public Corners Radius
	{
		get => radius ?? computed?.radius ?? default;
		set => radius = value;
	}

	/// <summary> The padding between the <see cref="Widgets.Widget"/> bounds and its content. </summary>
	public Thickness Padding
	{
		get => padding ?? computed?.padding ?? default;
		set => padding = value;
	}

	/// <summary> The alignment of text inside the <see cref="Widgets.Widget"/>. </summary>
	public TextAlign TextAlign
	{
		get => textAlign ?? computed?.textAlign ?? default;
		set => textAlign = value;
	}

	/// <summary> The font weight used when drawing text. </summary>
	public FontWeight FontWeight
	{
		get => fontWeight ?? computed?.fontWeight ?? FontWeight.Normal;
		set => fontWeight = value;
	}

	private Color? backgroundColor;
	private Color? outlineColor;
	private float? outlineWidth;
	private Color? color;
	private Corners? radius;
	private Thickness? padding;
	private TextAlign? textAlign;
	private FontWeight? fontWeight;
	private Style? computed;

	/// <summary> Replaces the stylesheet-resolved values for this <see cref="Style"/>. </summary>
	internal void SetComputed(Style style) => computed = style;

	/// <summary> Returns a new <see cref="Style"/> where this <see cref="Style"/> takes precedence over <paramref name="weaker"/>. </summary>
	internal Style Over(Style weaker) => new()
	{
		backgroundColor = backgroundColor ?? weaker.backgroundColor,
		outlineColor = outlineColor ?? weaker.outlineColor,
		outlineWidth = outlineWidth ?? weaker.outlineWidth,
		color = color ?? weaker.color,
		radius = radius ?? weaker.radius,
		padding = padding ?? weaker.padding,
		textAlign = textAlign ?? weaker.textAlign,
		fontWeight = fontWeight ?? weaker.fontWeight
	};
}
