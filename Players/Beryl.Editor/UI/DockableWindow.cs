// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.Common;
using Beryl.GUI.Layouts;
using Beryl.GUI.Widgets;
using Beryl.GUI.Styles;
using Beryl.Math;
using Beryl.Rendering.Resources;

namespace Beryl.Editor.UI;

public abstract class DockableWindow : Widget
{
	/// <summary> The name of the <see cref="DockableWindow"/>. </summary>
	public abstract string Name { get; }

	/// <summary> Path to the icon to display. </summary>
	public abstract string IconPath { get; }

	public Widget Content { get; }

	public DockableWindow()
	{
		Layout = new ListLayout(ListLayout.ListDirection.Vertical, 0, ListLayout.CrossAxisAlignment.Stretch);
		PreferredSize = new(300, 500);
		HorizontalSizePolicy = SizePolicy.Fixed;
		VerticalSizePolicy = SizePolicy.Fixed;

		Button tab = new()
		{
			PreferredSize = new(0, 20),
			HorizontalSizePolicy = SizePolicy.Fixed,
			VerticalSizePolicy = SizePolicy.Fixed,
			Layout = new ListLayout(ListLayout.ListDirection.Horizontal, 4, ListLayout.CrossAxisAlignment.Center)
		};

		tab.Style.Radius = new Corners(4, 4, 0, 0);

		TextureDisplay tabIcon = new()
		{
			PreferredSize = new(15, 15),
			HorizontalSizePolicy = SizePolicy.Fixed,
			VerticalSizePolicy = SizePolicy.Fixed,
			Texture = Application.ResourceProvider.GetResource<Texture>(IconPath)
		};

		Label tabText = new(Name)
		{
			HorizontalSizePolicy = SizePolicy.Preferred,
			VerticalSizePolicy = SizePolicy.Fixed,
		};

		tab.Children.Add(tabIcon);
		tab.Children.Add(tabText);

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
