// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.Common;
using Beryl.GUI.Layouts;
using Beryl.GUI.Widgets;
using Beryl.Math;
using Beryl.Rendering.Resources;

namespace Beryl.Editor.UI;

public abstract class DockableWindow : Widget
{
	/// <summary> The name of the <see cref="DockableWindow"/>. </summary>
	public abstract string Name { get; }

	/// <summary> Path to the icon to display. </summary>
	public abstract string IconPath { get; }

	public DockableWindow()
	{
		Layout = new ListLayout(ListLayout.ListDirection.Vertical, 0);
		Rect = new(0, 0, 300, 500);

		Button tab = new()
		{
			Rect = new(0, 0, 80, 20),
			Layout = new ListLayout(ListLayout.ListDirection.Horizontal, 4, ListLayout.CrossAxisAlignment.Center)
		};

		tab.StyleOverrides.Radius = new Corners(4, 4, 0, 0);

		TextureDisplay tabIcon = new()
		{
			Rect = new(0, 0, 16, 16),
			Texture = Application.ResourceProvider.GetResource<Texture>(IconPath)
		};

		Label tabText = new()
		{
			Rect = new(0, 0, 70, 10),
			Text = Name
		};

		tab.Children.Add(tabIcon);
		tab.Children.Add(tabText);

		Widget dockArea = new()
		{
			Rect = new(0, 0, Rect.Size.X, Rect.Size.Y)
		};

		dockArea.StyleOverrides.Radius = new Corners(0, 4, 4, 4);
		dockArea.StyleOverrides.BackgroundColor = Color.FromHex("#2b2c2f");

		Children.Add(tab);
		Children.Add(dockArea);

		Initialize(dockArea);
	}

	public abstract void Initialize(Widget dockArea);
}
