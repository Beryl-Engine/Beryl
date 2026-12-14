// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.Audio;
using Beryl.Common;
using Beryl.Common.Utility;
using Beryl.GUI;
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

			Mesh? sponza = Application.ResourceProvider.GetResource<Mesh>("Assets/Sponza.glb");
			if (sponza != null)
			{
				Prop sponzaProp = new() { PhysicsMode = PropPhysicsMode.Static };
				sponzaProp.Renderer.Mesh = sponza;
			}

			Shader? testCompute = Application.ResourceProvider.GetResource<Shader>("Assets/TestCompute.slang");
			if (testCompute != null)
			{
				Span<float> buffer = stackalloc float[8];
				buffer[0] = 10;

				testCompute.SetBuffer("Results", buffer);
				testCompute.EnqueueDispatch(10, 1, 1);

				BufferReadback<float> readback = testCompute.ReadBuffer<float>("Results");
				readback.Completed += () => BerylConsole.Log(readback.Data[0].ToString());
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
