// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.GUI.Layouts;
using Beryl.GUI.Widgets;
using Beryl.Rendering.Resources;

namespace Beryl.Editor.UI;

internal sealed class ShowcaseWindow : DockableWindow
{
	/// <inheritdoc/>
	public override string Title { get; } = "Showcase";

	/// <inheritdoc/>
	public override Texture Icon { get; } = Icons.Magnify;

	public ShowcaseWindow()
	{
		Label checkboxTitle = new("Checkboxes");
		checkboxTitle.Style.FontWeight = GUI.Styles.FontWeight.Bold;

		Label lineEditTitle = new("Text Boxes");
		lineEditTitle.Style.FontWeight = GUI.Styles.FontWeight.Bold;

		Label buttonTitle = new("Buttons");
		buttonTitle.Style.FontWeight = GUI.Styles.FontWeight.Bold;

		Widget showcase = new()
		{
			HorizontalSizePolicy = SizePolicy.Expanding,
			Layout = new ListLayout(ListLayout.ListDirection.Vertical, 5f),
			Children =
			{
				checkboxTitle,
				new Checkbox() { Text = "Unchecked" },
				new Checkbox() { Text = "Checked", IsChecked = true },

				lineEditTitle,
				new LineEdit() { Placeholder = "Text Here", HorizontalSizePolicy = SizePolicy.Expanding, IsFocused = true },
				new LineEdit() { Placeholder = "Text Here", HorizontalSizePolicy = SizePolicy.Expanding },
				new LineEdit("Hello, World!") { HorizontalSizePolicy = SizePolicy.Expanding },

				buttonTitle,
				new Button("Awesome Button"),
			}
		};

		Content.Children.Add(showcase);
	}
}
