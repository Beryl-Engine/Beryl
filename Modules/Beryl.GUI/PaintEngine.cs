// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using System.Collections.Immutable;

using Beryl.Common;
using Beryl.GUI.Styles;
using Beryl.Math;
using Beryl.Rendering;
using Beryl.Rendering.Resources;
using Beryl.RHI.Resources;

namespace Beryl.GUI;

/// <summary>
/// Handles low-level rendering of GUI elements.
/// </summary>
public class PaintEngine
{
	/// <summary> Framebuffer pixels per logical unit. </summary>
	public Vector2 CoordinateScale { get; set; } = Vector2.One;

	private Shader? rectShader;
	private Shader? textureShader;
	private Shader? textShader;

	/// <summary> Queues the given <see cref="Rect"/> to be drawn with the specified <see cref="Color"/>. </summary>
	public void DrawRect(Rect rect, Color color) => DrawRoundedRect(rect, color, new Corners(0));

	/// <summary> Queues the given <see cref="Rect"/> to be drawn with rounded edges. </summary>
	public void DrawRoundedRect(Rect rect, Color color, float radius) => DrawRoundedRect(rect, color, new Corners(radius));

	/// <summary> Queues the given <see cref="Rect"/> to be drawn with rounded edges. </summary>
	public void DrawRoundedRect(Rect rect, Color color, Corners radius) => DrawRoundedRect(rect, color, radius, Color.Transparent, 0);

	/// <summary> Queues the given <see cref="Rect"/> to be drawn with rounded edges. </summary>
	public void DrawRoundedRect(Rect rect, Color color, Corners radius, Color outlineColor, float outlineWidth) => DrawRoundedRect(rect, color, radius, outlineColor, new Thickness(outlineWidth));

	/// <summary> Queues the given <see cref="Rect"/> to be drawn with rounded edges. </summary>
	public void DrawRoundedRect(Rect rect, Color color, Corners radius, Color outlineColor, Thickness outlineWidth)
	{
		static float Normalize(float value) => float.IsFinite(value) ? Mathematics.Max(0, value) : 0;

		outlineWidth = new Thickness(Normalize(outlineWidth.Left), Normalize(outlineWidth.Top), Normalize(outlineWidth.Right), Normalize(outlineWidth.Bottom));

		rect = Snap(rect);

		bool hasOutline = outlineColor.A > 0 && (outlineWidth.Left > 0 || outlineWidth.Top > 0 || outlineWidth.Right > 0 || outlineWidth.Bottom > 0);
		if (rect.Size.X <= 0 || rect.Size.Y <= 0 || (color.A <= 0 && !hasOutline))
			return;

		float max = Mathematics.Min(rect.Size.X, rect.Size.Y) * 0.5f;
		radius = new(Mathematics.Clamp(radius.TopLeft, 0, max), Mathematics.Clamp(radius.TopRight, 0, max), Mathematics.Clamp(radius.BottomRight, 0, max), Mathematics.Clamp(radius.BottomLeft, 0, max));

		var viewport = Application.Window.InternalWindow.FramebufferSize;
		if (viewport.X <= 0 || viewport.Y <= 0)
			return;

		var rendering = ModuleManager.GetModule<RenderingModule>();
		rectShader ??= Application.ResourceProvider.GetResource<Shader>("Assets/Defaults/Rect.slang");
		if (rectShader == null || rendering == null)
			return;

		Material material = new(rectShader);
		material.SetProperty("Color", new ShaderValue.Vector(color.R, color.G, color.B, color.A));
		material.SetProperty("OutlineColor", new ShaderValue.Vector(outlineColor.R, outlineColor.G, outlineColor.B, outlineColor.A));
		material.SetProperty("OutlineWidth", new ShaderValue.Vector(outlineWidth.Left, outlineWidth.Top, outlineWidth.Right, outlineWidth.Bottom));
		material.SetProperty("RectPosition", new ShaderValue.Vector(rect.Position.X * CoordinateScale.X, rect.Position.Y * CoordinateScale.Y));
		material.SetProperty("RectSize", new ShaderValue.Vector(rect.Size.X * CoordinateScale.X, rect.Size.Y * CoordinateScale.Y));
		material.SetProperty("CornerRadii", new ShaderValue.Vector(radius.TopLeft, radius.TopRight, radius.BottomRight, radius.BottomLeft));
		material.SetProperty("ViewportSize", new ShaderValue.Vector(viewport.X, viewport.Y));
		material.SetProperty("CoordinateScale", new ShaderValue.Vector(CoordinateScale.X, CoordinateScale.Y));

		rendering.QueueObject(new RectRenderable(material), Matrix4x4.Identity);
	}

	/// <summary> Queues the given <see cref="Rect"/> to be drawn with rounded edges and a solid outline. </summary>
	public void DrawRoundedRectOutline(Rect rect, Color color, Corners radius, float width) => DrawRoundedRect(rect, Color.Transparent, radius, color, width);

	/// <summary> Queues the given <see cref="Rect"/> to be drawn with rounded edges and a solid outline. </summary>
	public void DrawRoundedRectOutline(Rect rect, Color color, float radius, float width) => DrawRoundedRectOutline(rect, color, new Corners(radius), width);

	/// <summary> Queues the given <see cref="Rect"/> to be drawn with a solid outline. </summary>
	public void DrawRectOutline(Rect rect, Color color, float width) => DrawRoundedRectOutline(rect, color, new Corners(0), width);

	/// <summary> Queues the given <see cref="Texture"/> to be drawn within the specified <see cref="Rect"/>. </summary>
	public void DrawTexture(Rect rect, Texture texture)
	{
		rect = Snap(rect);

		if (rect.Size.X <= 0 || rect.Size.Y <= 0)
			return;

		var viewport = Application.Window.InternalWindow.FramebufferSize;
		if (viewport.X <= 0 || viewport.Y <= 0)
			return;

		var rendering = ModuleManager.GetModule<RenderingModule>();
		textureShader ??= Application.ResourceProvider.GetResource<Shader>("Assets/Defaults/Texture.slang");
		if (textureShader == null || rendering == null)
			return;

		Material material = new(textureShader);
		material.SetProperty("Image", texture);
		material.SetProperty("RectPosition", new ShaderValue.Vector(rect.Position.X * CoordinateScale.X, rect.Position.Y * CoordinateScale.Y));
		material.SetProperty("RectSize", new ShaderValue.Vector(rect.Size.X * CoordinateScale.X, rect.Size.Y * CoordinateScale.Y));
		material.SetProperty("ViewportSize", new ShaderValue.Vector(viewport.X, viewport.Y));
		material.SetProperty("CoordinateScale", new ShaderValue.Vector(CoordinateScale.X, CoordinateScale.Y));

		rendering.QueueObject(new RectRenderable(material), Matrix4x4.Identity);
	}

	/// <summary> Queues the given text to be drawn with the specified <see cref="Font"/>. </summary>
	public void DrawText(string text, Vector2 position, Color color, Font font, float? size = null, FontWeight weight = FontWeight.Normal)
	{
		ArgumentNullException.ThrowIfNull(font);

		float actualSize = size ?? font.Size;

		if (string.IsNullOrEmpty(text) || color.A <= 0 || !float.IsFinite(actualSize) || actualSize <= 0)
			return;

		position = Snap(position);

		Texture atlas = font.FontAtlas;
		if (atlas.Width <= 0 || atlas.Height <= 0 || font.Glyphs.Count == 0 || font.Size <= 0)
			return;

		var viewport = Application.Window.InternalWindow.FramebufferSize;
		if (viewport.X <= 0 || viewport.Y <= 0)
			return;

		var rendering = ModuleManager.GetModule<RenderingModule>();
		textShader ??= Application.ResourceProvider.GetResource<Shader>("Assets/Defaults/Text.slang");
		if (textShader == null || rendering == null)
			return;

		var vertices = new List<Vector3>();
		var uvs = new List<Vector2>();
		var indices = new List<uint>();

		float atlasWidth = atlas.Width;
		float atlasHeight = atlas.Height;
		float scale = actualSize / font.Size;
		Vector2 cursor = position;

		foreach (char character in text)
		{
			if (!font.Glyphs.TryGetValue(character, out FontGlyph glyph))
				continue;

			if (glyph.Width > 0 && glyph.Height > 0)
			{
				float left = SnapX(cursor.X + glyph.BearingX * scale);
				float top = SnapY(cursor.Y - glyph.BearingY * scale);
				float right = SnapX(cursor.X + glyph.BearingX * scale + glyph.Width * scale);
				float bottom = SnapY(cursor.Y - glyph.BearingY * scale + glyph.Height * scale);

				float u0 = glyph.X / atlasWidth;
				float v0 = glyph.Y / atlasHeight;
				float u1 = (glyph.X + glyph.Width) / atlasWidth;
				float v1 = (glyph.Y + glyph.Height) / atlasHeight;

				uint start = (uint)vertices.Count;

				vertices.Add(new(left, top, 0));
				vertices.Add(new(right, top, 0));
				vertices.Add(new(right, bottom, 0));
				vertices.Add(new(left, bottom, 0));

				uvs.Add(new(u0, v0));
				uvs.Add(new(u1, v0));
				uvs.Add(new(u1, v1));
				uvs.Add(new(u0, v1));

				indices.Add(start);
				indices.Add(start + 1);
				indices.Add(start + 2);
				indices.Add(start);
				indices.Add(start + 2);
				indices.Add(start + 3);
			}

			cursor.X += glyph.Advance * scale;
		}

		if (vertices.Count == 0)
			return;

		Material material = new(textShader);
		material.SetProperty("Image", atlas);
		material.SetProperty("Color", new ShaderValue.Vector(color.R, color.G, color.B, color.A));
		material.SetProperty("ViewportSize", new ShaderValue.Vector(viewport.X, viewport.Y));
		material.SetProperty("CoordinateScale", new ShaderValue.Vector(CoordinateScale.X, CoordinateScale.Y));

		if (font.DistanceFieldScale > 0)
		{
			float coordinateScale = (CoordinateScale.X + CoordinateScale.Y) * 0.5f;
			float textScale = actualSize / font.Size * coordinateScale;
			float sdfScale = 255f * textScale / font.DistanceFieldScale;
			float sdfBias = 0.5f - 128f * textScale / font.DistanceFieldScale;

			if (weight == FontWeight.Bold)
				sdfBias += 0.2f * textScale;

			material.SetProperty("SdfScale", new ShaderValue.Float(sdfScale));
			material.SetProperty("SdfBias", new ShaderValue.Float(sdfBias));
		}

		rendering.QueueObject(new TextRenderable(material, vertices.ToImmutableArray(), uvs.ToImmutableArray(), indices.ToImmutableArray()), Matrix4x4.Identity);
	}

	private float SnapX(float value) => CoordinateScale.X <= 0 ? value : MathF.Round(value * CoordinateScale.X) / CoordinateScale.X;
	private float SnapY(float value) => CoordinateScale.Y <= 0 ? value : MathF.Round(value * CoordinateScale.Y) / CoordinateScale.Y;
	private Vector2 Snap(Vector2 value) => new(SnapX(value.X), SnapY(value.Y));

	private Rect Snap(Rect rect)
	{
		float left = SnapX(rect.Position.X);
		float top = SnapY(rect.Position.Y);
		float right = SnapX(rect.Position.X + rect.Size.X);
		float bottom = SnapY(rect.Position.Y + rect.Size.Y);
		return new(left, top, right - left, bottom - top);
	}

	private sealed class RectRenderable(Material material) : IClientRenderable
	{
		private static readonly ImmutableArray<Vector3> vertices = [new(0, 0, 0), new(1, 0, 0), new(1, 1, 0), new(0, 1, 0)];
		private static readonly ImmutableArray<uint> indices = [0, 1, 2, 0, 2, 3];
		private static readonly ImmutableArray<Vector2> uvs = [new(0, 0), new(1, 0), new(1, 1), new(0, 1)];

		/// <inheritdoc/>
		public Material Material { get; } = material;

		/// <inheritdoc/>
		public ImmutableArray<Vector3> Vertices => vertices;

		/// <inheritdoc/>
		public ImmutableArray<Vector3> Normals => [];

		/// <inheritdoc/>
		public ImmutableArray<Vector2> UVs => uvs;

		/// <inheritdoc/>
		public ImmutableArray<uint> Indices => indices;
	}

	private sealed class TextRenderable(Material material, ImmutableArray<Vector3> vertices, ImmutableArray<Vector2> uvs, ImmutableArray<uint> indices) : IClientRenderable
	{
		/// <inheritdoc/>
		public Material Material { get; } = material;

		/// <inheritdoc/>
		public ImmutableArray<Vector3> Vertices => vertices;

		/// <inheritdoc/>
		public ImmutableArray<Vector3> Normals => [];

		/// <inheritdoc/>
		public ImmutableArray<Vector2> UVs => uvs;

		/// <inheritdoc/>
		public ImmutableArray<uint> Indices => indices;
	}
}
