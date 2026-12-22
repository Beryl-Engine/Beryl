// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.GUI.Layouts;
using Beryl.GUI.Widgets;
using Beryl.Rendering.Resources;

namespace Beryl.Editor.UI;

public abstract class DockableWindow : Widget, IDockable
{
	/// <summary> The name of the <see cref="DockableWindow"/>. </summary>
	public abstract string Title { get; }

	/// <summary> The icon to display. </summary>
	public abstract Texture Icon { get; }

	/// <inheritdoc/>
	public DockLayout.DockArea DockArea { get; set; } = DockLayout.DockArea.None;

	public Widget Content { get; }

	public DockableWindow()
	{
		Layout = new ListLayout(ListLayout.ListDirection.Vertical, 0)
		{
			HorizontalAlignment = ListLayout.AxisAlignment.Stretch
		};

		PreferredSize = new(300, 500);
		HorizontalSizePolicy = SizePolicy.Maximum;
		VerticalSizePolicy = SizePolicy.Maximum;

		Button tab = new(Title)
		{
			Name = "tab",
			PreferredSize = new(0, 20),
			HorizontalSizePolicy = SizePolicy.Fixed,
			VerticalSizePolicy = SizePolicy.Fixed,
			Layout = new ListLayout(ListLayout.ListDirection.Horizontal, 4)
			{
				VerticalAlignment = ListLayout.AxisAlignment.Center
			}
		};

		TextureDisplay tabIcon = new()
		{
			PreferredSize = new(15, 15),
			HorizontalSizePolicy = SizePolicy.Fixed,
			VerticalSizePolicy = SizePolicy.Fixed,
			Texture = Icon
		};

		tab.Children.Insert(0, tabIcon);

		Content = new()
		{
			Name = "content",
			HorizontalSizePolicy = SizePolicy.Expanding,
			VerticalSizePolicy = SizePolicy.Expanding,
			Layout = new ListLayout(ListLayout.ListDirection.Vertical, 5f)
		};

		Children.Add(tab);
		Children.Add(Content);
	}
}
