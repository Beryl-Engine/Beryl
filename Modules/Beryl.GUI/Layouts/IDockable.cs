// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

namespace Beryl.GUI.Layouts;

/// <summary>
/// A <see cref="Widgets.Widget"/> that can be placed in a <see cref="DockLayout"/> dock area.
/// </summary>
public interface IDockable
{
	/// <summary> The <see cref="DockLayout.DockArea"/> this widget is assigned to. </summary>
	DockLayout.DockArea DockArea { get; set; }
}
