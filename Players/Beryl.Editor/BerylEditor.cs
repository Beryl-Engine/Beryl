// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.Common;
using Beryl.Editor.Menus;
using Beryl.Editor.UI;
using Beryl.GUI;
using Beryl.GUI.Layouts;
using Beryl.GUI.Styles;
using Beryl.GUI.Widgets;
using Beryl.Scenes.Entities;

namespace Beryl.Editor;

public enum PlayState
{
	Stopped,
	Paused,
	Playing,
}

/// <summary>
/// Information about the Beryl Editor instance.
/// </summary>
public static class BerylEditor
{
	// TODO: .NET 11 unions
	public abstract record Selection;
	public sealed record EntitySelection(Entity Entity) : Selection;
	public sealed record AssetSelection(Common.Resources.FileInfo File) : Selection;

	/// <summary> The current editor selection. </summary>
	public static Selection? CurrentSelection
	{
		get => field;
		set
		{
			if (value == field)
				return;

			field = value;
			SelectionChanged?.Invoke(value);
		}
	}

	/// <summary> The editor playing state of the current scene. </summary>
	public static PlayState PlayState
	{
		get => field;
		set
		{
			PlayStateChanged?.Invoke(value);
			field = value;
		}
	}

	public static event Action<Selection?>? SelectionChanged;
	public static event Action<PlayState>? PlayStateChanged;

	internal static void InitGUI()
	{
		var gui = ModuleManager.GetModule<GUIModule>();
		if (gui == null)
			return;

		const int iconSize = 18;

		Button minimizeButton = new() { Children = { new TextureDisplay(Icons.WindowMinimize) { PreferredSize = new(iconSize, iconSize) } } };
		minimizeButton.Pressed += () => { Application.Window.InternalWindow.WindowState = Silk.NET.Windowing.WindowState.Minimized; };

		Button maximizeButton = new() { Children = { new TextureDisplay(Icons.WindowMaximize) { PreferredSize = new(iconSize, iconSize) } } };
		maximizeButton.Pressed += () =>
		{
			if (Application.Window.InternalWindow.WindowState == Silk.NET.Windowing.WindowState.Maximized)
				Application.Window.InternalWindow.WindowState = Silk.NET.Windowing.WindowState.Normal;
			else
				Application.Window.InternalWindow.WindowState = Silk.NET.Windowing.WindowState.Maximized;
		};


		Button exitButton = new() { Children = { new TextureDisplay(Icons.WindowClose) { PreferredSize = new(iconSize, iconSize) } } };
		exitButton.Pressed += Application.Window.Close;

		Widget toolbar = new()
		{
			Name = "toolbar",
			PreferredSize = new(0, 34),
			VerticalSizePolicy = SizePolicy.Fixed,
			HorizontalSizePolicy = SizePolicy.Expanding,
			Layout = new ListLayout(ListLayout.ListDirection.Horizontal) { VerticalAlignment = ListLayout.AxisAlignment.Center },

			Children =
					{
						// Toolbar Buttons
						new Widget()
						{
							Layout = new ListLayout(ListLayout.ListDirection.Horizontal, 5f) { HorizontalAlignment = ListLayout.AxisAlignment.Start, VerticalAlignment = ListLayout.AxisAlignment.Center },
							HorizontalSizePolicy = SizePolicy.Expanding,
							Children =
							{
								new MenuButton("File"),
								new MenuButton("Edit"),
								new MenuButton("View"),
								new MenuButton("Project")
							}
						},

						// Title
						new Label("Test Project - Beryl Editor"),

						// Window Buttons
						new Widget()
						{
							Layout = new ListLayout(ListLayout.ListDirection.Horizontal, 6f) { HorizontalAlignment = ListLayout.AxisAlignment.End, VerticalAlignment = ListLayout.AxisAlignment.Center },
							HorizontalSizePolicy = SizePolicy.Expanding,
							Children =
							{
								minimizeButton,
								maximizeButton,
								exitButton
							}
						}
					}
		};

		Widget bottomAnchor = new()
		{
			VerticalSizePolicy = SizePolicy.Expanding,
			HorizontalSizePolicy = SizePolicy.Expanding,
			Layout = new AnchorLayout(AnchorLayout.AnchorPoint.BottomLeft),
		};

		HierarchyWindow hierarchyWindow = new()
		{
			DockArea = DockLayout.DockArea.Left
		};

		ShowcaseWindow showcaseWindow = new()
		{
			DockArea = DockLayout.DockArea.Left
		};

		SceneWindow sceneWindow = new()
		{
			DockArea = DockLayout.DockArea.Top,
			PreferredSize = new(0, 1300)
		};

		InspectorWindow inspectorWindow = new()
		{
			DockArea = DockLayout.DockArea.Right
		};

		AssetBrowserWindow assetBrowserWindow = new()
		{
			DockArea = DockLayout.DockArea.Bottom
		};

		DockLayout workspaceDock = new();
		workspaceDock.SetCorner(DockLayout.DockCorner.TopLeft, DockLayout.DockArea.Left);
		workspaceDock.SetCorner(DockLayout.DockCorner.TopRight, DockLayout.DockArea.Right);
		workspaceDock.SetCorner(DockLayout.DockCorner.BottomLeft, DockLayout.DockArea.Left);
		workspaceDock.SetCorner(DockLayout.DockCorner.BottomRight, DockLayout.DockArea.Right);

		Widget workspace = new()
		{
			HorizontalSizePolicy = SizePolicy.Expanding,
			VerticalSizePolicy = SizePolicy.Expanding,
			Layout = workspaceDock
		};

		workspace.Children.Add(hierarchyWindow);
		workspace.Children.Add(showcaseWindow);
		workspace.Children.Add(inspectorWindow);
		workspace.Children.Add(sceneWindow);
		workspace.Children.Add(assetBrowserWindow);

		bottomAnchor.Children.Add(new StatusBar());

		DockLayout rootLayout = new();
		rootLayout.Dock(bottomAnchor, DockLayout.DockArea.Bottom);
		rootLayout.Dock(toolbar, DockLayout.DockArea.Top);

		Widget mainContent = new()
		{
			HorizontalSizePolicy = SizePolicy.Ignored,
			VerticalSizePolicy = SizePolicy.Ignored,
			Layout = rootLayout,
			Children =
			{
				workspace,
				toolbar,
				bottomAnchor
			}
		};

		gui.RootWidget.Layout = new AnchorLayout(AnchorLayout.AnchorPoint.TopLeft);
		gui.RootWidget.StyleSheet = Application.ResourceProvider.GetResource<StyleSheet>("Assets/Editor/UI/DarkTheme.bss");
		gui.RootWidget.Children.Add(mainContent);

		Application.Window.InternalWindow.WindowBorder = Silk.NET.Windowing.WindowBorder.Hidden;
	}
}
