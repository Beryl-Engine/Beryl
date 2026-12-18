// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.Common;
using Beryl.Math;
using Beryl.Rendering;
using Beryl.Rendering.Resources;

namespace Beryl.Editor.Rendering;

// This is obviously gross, but we can move it to a render pass or something later
internal sealed class EditorGrid
{
	private const float Extent = 500f;

	private readonly Mesh? mesh;

	public EditorGrid()
	{
		Shader? shader = Application.ResourceProvider.GetResource<Shader>("Assets/Editor/Shaders/Grid.slang");
		if (shader == null)
			return;

		mesh = new Mesh
		{
			Material = new Material(shader),
			Vertices =
			[
				new(-Extent, 0, -Extent),
				new(Extent, 0, -Extent),
				new(Extent, 0, Extent),
				new(-Extent, 0, Extent)
			],
			Normals =
			[
				Vector3.Up, Vector3.Up, Vector3.Up, Vector3.Up
			],
			UVs =
			[
				new(0, 0), new(1, 0), new(1, 1), new(0, 1)
			],
			Indices =
			[
				0, 2, 1,
				0, 3, 2
			]
		};
	}

	public void Queue()
	{
		if (mesh != null)
			ModuleManager.GetModule<RenderingModule>()?.QueueObject(mesh, Matrix4x4.Identity);
	}
}
