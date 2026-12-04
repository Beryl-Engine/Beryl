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

			Widget toolbar = new()
			{
				Layout = new ListLayout(ListLayout.ListDirection.Horizontal, 5f),
			};

			toolbar.StyleOverrides.BackgroundColor = Color.Transparent;

			Button fileButton = new()
			{
				Rect = new(0, 0, 40, 20),
				Text = "File"
			};

			Button editButton = new()
			{
				Rect = new(0, 0, 40, 20),
				Text = "Edit"
			};

			toolbar.Children.Add(fileButton);
			toolbar.Children.Add(editButton);

			var gui = ModuleManager.GetModule<GUIModule>();
			if (gui != null)
			{
				gui.RootWidget.StyleSheet = Application.ResourceProvider.GetResource<StyleSheet>("Assets/Editor/UI/DarkTheme.bss");
				// hack
				gui.RootWidget.Layout = new AnchorLayout(AnchorLayout.AnchorPoint.TopLeft);
				gui.RootWidget.Children.Add(toolbar);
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
