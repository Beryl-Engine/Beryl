// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.GUI.Widgets;
using Beryl.Rendering.Resources;

namespace Beryl.Editor.UI;

internal sealed class ShowcaseWindow : DockableWindow
{
	/// <inheritdoc/>
	public override string TabName { get; } = "Showcase";

	/// <inheritdoc/>
	public override Texture TabIcon { get; } = Icons.Magnify;

	public ShowcaseWindow()
	{
		Label checkboxTitle = new("Checkbox");
		checkboxTitle.Style.FontWeight = GUI.Styles.FontWeight.Bold;

		Checkbox check01 = new("Unchecked");
		Checkbox check02 = new("Checked") { IsChecked = true };

		Content.Children.Add(checkboxTitle);
		Content.Children.Add(check01);
		Content.Children.Add(check02);
	}
}
