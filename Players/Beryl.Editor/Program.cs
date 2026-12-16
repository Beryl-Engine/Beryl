// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.Audio;
using Beryl.Common;
using Beryl.Editor.UI;
using Beryl.GUI;
using Beryl.GUI.Layouts;
using Beryl.GUI.Styles;
using Beryl.GUI.Widgets;
using Beryl.Input;
using Beryl.Math;
using Beryl.Physics;
using Beryl.Physics.Components.Colliders;
using Beryl.Rendering;
using Beryl.Rendering.Entities;
using Beryl.Rendering.Resources;
using Beryl.Scenes;

namespace Beryl.Desktop;

internal sealed class Program
{
	static void Main(string[] args)
	{
		// Register all Modules our game wants to use
		ModuleManager.RegisterModule<InputModule>();
		ModuleManager.RegisterModule<PhysicsModule>();
		ModuleManager.RegisterModule<SceneModule>();
		ModuleManager.RegisterModule<AudioModule>();
		ModuleManager.RegisterModule<GUIModule>();
		ModuleManager.RegisterModule<RenderingModule>();

		Application.OnStart += () =>
		{
			// Setup a Scene!
			Skybox sky = new() { Name = "Sky" };

			Prop cube = new()
			{
				Name = "Cube",
				PhysicsMode = PropPhysicsMode.Static
			};

			cube.Transform.Position = new Vector3(0, 1f, 0);
			cube.Renderer.Mesh = Mesh.Cube;

			cube.RigidBody.Colliders.Add(new BoxCollider(1, 1, 1));

			var gui = ModuleManager.GetModule<GUIModule>();
			if (gui != null)
			{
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
								new Button("File"),
								new Button("Edit"),
								new Button("View"),
								new Button("Project")
							}
						},

						// Title
						new Label("Test Project - Beryl Editor"),

						// Window Buttons
						new Widget()
						{
							Layout = new ListLayout(ListLayout.ListDirection.Horizontal, 2f) { HorizontalAlignment = ListLayout.AxisAlignment.End, VerticalAlignment = ListLayout.AxisAlignment.Center },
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

				gui.RootWidget.Layout = rootLayout;
				gui.RootWidget.StyleSheet = Application.ResourceProvider.GetResource<StyleSheet>("Assets/Editor/UI/DarkTheme.bss");
				gui.RootWidget.Children.Add(workspace);
				gui.RootWidget.Children.Add(toolbar);
				gui.RootWidget.Children.Add(bottomAnchor);

				Application.Window.InternalWindow.WindowBorder = Silk.NET.Windowing.WindowBorder.Hidden;
			}

			ModuleManager.GetModule<SceneModule>()?.CurrentScene.StartAll();
		};

		Application.OnExit += () =>
		{

		};

		Application.OnUpdate += () =>
		{

		};

		Application.OnRender += () =>
		{

		};

		Application.Initialize();
	}
}
