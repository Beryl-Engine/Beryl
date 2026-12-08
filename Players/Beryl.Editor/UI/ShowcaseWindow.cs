// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.Common.Utility;
using Beryl.GUI.Widgets;
using Beryl.Math;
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
		Label test = new("Checkbox");

		Checkbox check = new("Check")
		{
			PreferredSize = new Vector2(24, 24)
		};

		check.Checked += () =>
		{
			BerylConsole.Log("Hello, World!");
		};

		Content.Children.Add(test);
		Content.Children.Add(check);
	}
}
