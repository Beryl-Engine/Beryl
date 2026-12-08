// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.GUI.Widgets;
using Beryl.Rendering.Resources;

namespace Beryl.Editor.UI;

internal sealed class ShowcaseWindow : DockableWindow
{
	/// <inheritdoc/>
	public override string Name { get; } = "Showcase";

	/// <inheritdoc/>
	public override Texture Icon { get; } = Icons.Magnify;

	public ShowcaseWindow()
	{
		Label test = new("Hello, World!")
		{
			PreferredSize = new(100, 14)
		};

		Content.Children.Add(test);
	}
}
