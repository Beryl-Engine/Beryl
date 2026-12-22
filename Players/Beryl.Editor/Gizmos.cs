// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using System.Collections.Immutable;

using Beryl.Common;
using Beryl.Math;
using Beryl.Rendering;
using Beryl.Rendering.Components;
using Beryl.Rendering.Resources;
using Beryl.RHI.Resources;

namespace Beryl.Editor;

public static class Gizmos
{
	private static readonly ImmutableArray<Vector3> vertices;
	private static readonly ImmutableArray<uint> indices;
	private static readonly Dictionary<Color, Mesh> meshes = new();

	static Gizmos()
	{
		List<Vector3> vertexList = new();
		List<uint> indexList = new();

		void AddQuad(Vector3 a, Vector3 b, Vector3 c, Vector3 d)
		{
			uint start = (uint)vertexList.Count;
			vertexList.AddRange([a, b, c, d]);

			indexList.AddRange([start, start + 1, start + 2, start, start + 2, start + 3]);
			indexList.AddRange([start, start + 2, start + 1, start, start + 3, start + 2]);
		}

		void AddTriangle(Vector3 a, Vector3 b, Vector3 c)
		{
			uint start = (uint)vertexList.Count;
			vertexList.AddRange([a, b, c]);

			indexList.AddRange([start, start + 1, start + 2]);
			indexList.AddRange([start, start + 2, start + 1]);
		}

		float shaftWidth = 0.007f;
		float headStart = 0.78f;
		float headRadius = 0.05f;

		// Shaft
		AddQuad(new(-shaftWidth, 0, -shaftWidth), new(shaftWidth, 0, -shaftWidth), new(shaftWidth, headStart, -shaftWidth), new(-shaftWidth, headStart, -shaftWidth));
		AddQuad(new(shaftWidth, 0, shaftWidth), new(-shaftWidth, 0, shaftWidth), new(-shaftWidth, headStart, shaftWidth), new(shaftWidth, headStart, shaftWidth));
		AddQuad(new(shaftWidth, 0, shaftWidth), new(shaftWidth, 0, -shaftWidth), new(shaftWidth, headStart, -shaftWidth), new(shaftWidth, headStart, shaftWidth));
		AddQuad(new(-shaftWidth, 0, -shaftWidth), new(-shaftWidth, 0, shaftWidth), new(-shaftWidth, headStart, shaftWidth), new(-shaftWidth, headStart, -shaftWidth));
		AddQuad(new(-shaftWidth, 0, shaftWidth), new(shaftWidth, 0, shaftWidth), new(shaftWidth, 0, -shaftWidth), new(-shaftWidth, 0, -shaftWidth));
		AddQuad(new(-shaftWidth, headStart, -shaftWidth), new(shaftWidth, headStart, -shaftWidth), new(shaftWidth, headStart, shaftWidth), new(-shaftWidth, headStart, shaftWidth));

		// Arrowhead
		// Should make this cirucular
		Vector3 apex = new(0, 1, 0);
		AddQuad(new(-headRadius, headStart, -headRadius), new(headRadius, headStart, -headRadius), new(headRadius, headStart, headRadius), new(-headRadius, headStart, headRadius));
		AddTriangle(new(-headRadius, headStart, -headRadius), new(headRadius, headStart, -headRadius), apex);
		AddTriangle(new(headRadius, headStart, -headRadius), new(headRadius, headStart, headRadius), apex);
		AddTriangle(new(headRadius, headStart, headRadius), new(-headRadius, headStart, headRadius), apex);
		AddTriangle(new(-headRadius, headStart, headRadius), new(-headRadius, headStart, -headRadius), apex);

		vertices = vertexList.ToImmutableArray();
		indices = indexList.ToImmutableArray();
	}

	public static void DrawHandles(Vector3 position, float length)
	{
		if (Camera.Main == null)
			return;

		float distance = (position - Camera.Main.Entity.Transform.Position).Length;
		if (distance <= 0f)
			return;

		float camLength = 0.5f * distance * Mathematics.Tan(Camera.Main.FOV * 0.5f);

		DrawHandle(position, Vector3.Right, new(0.949f, 0.4275f, 0.3882f, 1f), length * camLength);
		DrawHandle(position, Vector3.Forward, new(0.3882f, 0.4353f, 0.9490f, 1), length * camLength);
		DrawHandle(position, Vector3.Up, new(0.3765f, 0.9412f, 0.4510f, 1), length * camLength);
	}

	public static void DrawHandle(Vector3 position, Vector3 direction, Color color, float length)
	{
		if (length <= 0f || direction.Length <= 0f)
			return;

		RenderingModule? rendering = ModuleManager.GetModule<RenderingModule>();
		if (rendering == null)
			return;

		Mesh? mesh = GetMesh(color);
		if (mesh == null)
			return;

		Quaternion rotation = AlignUp(direction);
		Matrix4x4 transform = Matrix4x4.CreateTRS(position, rotation, new Vector3(length, length, length));
		rendering.QueueObject(mesh, transform);
	}

	private static Mesh? GetMesh(Color color)
	{
		if (meshes.TryGetValue(color, out Mesh? mesh))
			return mesh;

		Shader? shader = Application.ResourceProvider.GetResource<Shader>("Assets/Editor/Shaders/Gizmo.slang");
		if (shader == null)
			return null;

		Material material = new(shader);
		material.SetProperty("Color", new ShaderValue.Vector(color.R, color.G, color.B, color.A));

		mesh = new Mesh
		{
			Material = material,
			Vertices = vertices,
			Indices = indices
		};

		meshes.Add(color, mesh);
		return mesh;
	}

	private static Quaternion AlignUp(Vector3 direction)
	{
		Vector3 target = Vector3.Normalize(direction);
		float dot = Vector3.Dot(Vector3.Up, target);

		if (dot > 0.9999f)
			return Quaternion.Identity;

		if (dot < -0.9999f)
			return Quaternion.CreateFromAxisAngle(Vector3.Right, Mathematics.PI);

		Vector3 axis = Vector3.Cross(Vector3.Up, target);
		return Quaternion.CreateFromAxisAngle(axis, Mathematics.ATan2(axis.Length, dot));
	}
}
