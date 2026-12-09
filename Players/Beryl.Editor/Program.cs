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
			Skybox sky = new();

			FlyController flyController = new();

			Prop cube = new() { PhysicsMode = PropPhysicsMode.Static };
			cube.Transform.Position = new Vector3(0, 1f, 0);
			cube.Renderer.Mesh = Mesh.Cube;

			cube.RigidBody.Colliders.Add(new BoxCollider(1, 1, 1));

			var gui = ModuleManager.GetModule<GUIModule>();
			if (gui != null)
			{
				ShowcaseWindow window = new();
				window.Position = new(300, 300);

				Button minimizeButton = new("-");
				minimizeButton.Pressed += () => { Application.Window.InternalWindow.WindowState = Silk.NET.Windowing.WindowState.Minimized; };

				Button fullScreenButton = new("[]");
				fullScreenButton.Pressed += () =>
				{
					if (Application.Window.InternalWindow.WindowState == Silk.NET.Windowing.WindowState.Fullscreen)
						Application.Window.InternalWindow.WindowState = Silk.NET.Windowing.WindowState.Normal;
					else
						Application.Window.InternalWindow.WindowState = Silk.NET.Windowing.WindowState.Fullscreen;
				};


				Button exitButton = new("X");
				exitButton.Pressed += Application.Window.Close;

				Widget toolbar = new()
				{
					Name = "toolbar",
					PreferredSize = new(0, 30),
					HorizontalSizePolicy = SizePolicy.Expanding,
					Layout = new ListLayout(ListLayout.ListDirection.Horizontal),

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
								new Button("Project")
							}
						},

						// Window Buttons
						new Widget()
						{
							Layout = new ListLayout(ListLayout.ListDirection.Horizontal, 2f) { HorizontalAlignment = ListLayout.AxisAlignment.End, VerticalAlignment = ListLayout.AxisAlignment.Center },
							HorizontalSizePolicy = SizePolicy.Expanding,
							Children =
							{
								minimizeButton,
								fullScreenButton,
								exitButton
							}
						}
					}
				};

				gui.RootWidget.StyleSheet = Application.ResourceProvider.GetResource<StyleSheet>("Assets/Editor/UI/DarkTheme.bss");
				gui.RootWidget.Children.Add(window);
				gui.RootWidget.Children.Add(toolbar);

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
