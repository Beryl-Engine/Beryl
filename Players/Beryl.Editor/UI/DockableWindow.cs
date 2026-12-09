// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.GUI.Layouts;
using Beryl.GUI.Widgets;
using Beryl.GUI.Styles;
using Beryl.Math;
using Beryl.Rendering.Resources;

namespace Beryl.Editor.UI;

public abstract class DockableWindow : Widget
{
	/// <summary> The name of the <see cref="DockableWindow"/>. </summary>
	public abstract string TabName { get; }

	/// <summary> The icon to display. </summary>
	public abstract Texture TabIcon { get; }

	public Widget Content { get; }

	public DockableWindow()
	{
		Layout = new ListLayout(ListLayout.ListDirection.Vertical, 0)
		{
			HorizontalAlignment = ListLayout.AxisAlignment.Stretch
		};

		PreferredSize = new(300, 500);
		HorizontalSizePolicy = SizePolicy.Fixed;
		VerticalSizePolicy = SizePolicy.Fixed;

		Button tab = new(TabName)
		{
			PreferredSize = new(0, 20),
			HorizontalSizePolicy = SizePolicy.Fixed,
			VerticalSizePolicy = SizePolicy.Fixed,
			Layout = new ListLayout(ListLayout.ListDirection.Horizontal, 4)
			{
				VerticalAlignment = ListLayout.AxisAlignment.Center
			}
		};

		tab.Style.Padding = new Thickness(12, 5);
		tab.Style.Radius = new Corners(4, 4, 0, 0);

		TextureDisplay tabIcon = new()
		{
			PreferredSize = new(15, 15),
			HorizontalSizePolicy = SizePolicy.Fixed,
			VerticalSizePolicy = SizePolicy.Fixed,
			Texture = TabIcon
		};

		tab.Children.Insert(0, tabIcon);

		Content = new()
		{
			HorizontalSizePolicy = SizePolicy.Expanding,
			VerticalSizePolicy = SizePolicy.Expanding,
			Layout = new ListLayout(ListLayout.ListDirection.Vertical, 5f)
		};

		Content.Style.Padding = new Thickness(7);
		Content.Style.Radius = new Corners(0, 4, 4, 4);
		Content.Style.BackgroundColor = Color.FromHex("#2b2c2f");

		Children.Add(tab);
		Children.Add(Content);
	}
}
