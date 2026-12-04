// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.GUI.Widgets;

namespace Beryl.Editor.UI;

internal sealed class ShowcaseWindow : DockableWindow
{
	/// <inheritdoc/>
	public override string Name { get; } = "Showcase";

	/// <inheritdoc/>
	public override string IconPath { get; } = "Assets/Editor/Icons/magnify.png";

	/// <inheritdoc/>
	public override void Initialize(Widget dockArea)
	{

	}
}
