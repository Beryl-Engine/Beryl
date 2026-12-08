// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

namespace Beryl.GUI.Layouts;

/// <summary>
/// Describes how a <see cref="Widgets.Widget"/> may deviate from its preferred size.
/// </summary>
/// <remarks> A policy is applied by the widget's parent layout. It does not constrain the widget's own children. </remarks>
public enum SizePolicy
{
	/// <summary> The widget keeps its preferred size. </summary>
	Fixed,

	/// <summary> The preferred size is the minimum, the widget may grow. </summary>
	Minimum,

	/// <summary> The preferred size is the maximum, the widget may shrink. </summary>
	Maximum,

	/// <summary> The widget may grow or shrink between its minimum and maximum sizes. </summary>
	Preferred,

	/// <summary> The widget may grow or shrink and receives any additional space. </summary>
	Expanding,

	/// <summary> The preferred size is the minimum, and the widget receives any additional space. </summary>
	MinimumExpanding,

	/// <summary> The preferred size is ignored, and the widget receives any additional space. </summary>
	Ignored
}
