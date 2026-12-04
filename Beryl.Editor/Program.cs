// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.Audio;
using Beryl.Common;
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

			Widget dockableArea = new()
			{
				Rect = new(-100, -100, 300, 400),
				Layout = new ListLayout(ListLayout.ListDirection.Vertical, 0)
			};

			Button showcaseTab = new()
			{
				Rect = new(0, 0, 80, 20),
				Layout = new ListLayout(ListLayout.ListDirection.Horizontal, 5, ListLayout.CrossAxisAlignment.Center)
			};

			showcaseTab.StyleOverrides.Radius = new Corners(4, 4, 0, 0);

			TextureDisplay tabIcon = new()
			{
				Rect = new(0, 0, 14, 14),
				Texture = Application.ResourceProvider.GetResource<Texture>("Assets/Editor/Icons/slideshow.png")
			};

			Label tabText = new()
			{
				Rect = new(0, 0, 70, 10),
				Text = "Showcase"
			};

			showcaseTab.Children.Add(tabIcon);
			showcaseTab.Children.Add(tabText);

			Widget showcaseDock = new()
			{
				Rect = new(0, 0, dockableArea.Rect.Size.X, dockableArea.Rect.Size.Y),
			};


			showcaseDock.StyleOverrides.Radius = new Corners(0, 4, 4, 4);

			showcaseDock.StyleOverrides.BackgroundColor = Color.FromHex("#2b2c2f");

			dockableArea.Children.Add(showcaseTab);
			dockableArea.Children.Add(showcaseDock);

			var gui = ModuleManager.GetModule<GUIModule>();
			if (gui != null)
			{
				gui.RootWidget.StyleSheet = Application.ResourceProvider.GetResource<StyleSheet>("Assets/Editor/UI/DarkTheme.bss");
				gui.RootWidget.Children.Add(dockableArea);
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
