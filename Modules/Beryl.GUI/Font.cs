// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.Common;
using Beryl.Common.Resources;
using Beryl.Common.Resources.DefaultProvider;
using Beryl.Math;
using Beryl.Rendering.Resources;
using Beryl.RHI.Resources;

namespace Beryl.GUI;

public record struct FontGlyph(int X, int Y, int Width, int Height, float BearingX, float BearingY, float Advance);

public class Font : Resource
{
	/// <summary> <see cref="Texture"/> that contains all packed <see cref="Font"/> glyphs. </summary>
	public Texture FontAtlas { get; }

	/// <summary> All individual <see cref="FontGlyph"/>s contained in this <see cref="Font"/>. </summary>
	public Dictionary<uint, FontGlyph> Glyphs { get; } = new();

	/// <summary> The size that this <see cref="Font"/>'s glyphs were rasterized at. </summary>
	public int Size { get; }

	/// <summary> Default engine <see cref="Font"/>. </summary>
	public static Font Default { get; } = Application.ResourceProvider.GetResource<Font>("Assets/Defaults/Poppins-Regular.ttf") ?? new Font(new Texture(0, 0, TextureFormat.R8), 32);

	internal Font(Texture atlas, int size)
	{
		FontAtlas = atlas;
		Size = size;
	}

	/// <summary> Measures the bounds of text written using this <see cref="Font"/>. </summary>
	public Rect MeasureBounds(string text, float? size = null)
	{
		float actualSize = size ?? Size;
		if (string.IsNullOrEmpty(text) || !float.IsFinite(actualSize) || actualSize <= 0 || Size <= 0 || Glyphs.Count == 0)
			return default;

		float penX = 0;
		float minX = float.PositiveInfinity;
		float minY = float.PositiveInfinity;
		float maxX = float.NegativeInfinity;
		float maxY = float.NegativeInfinity;

		foreach (char character in text)
		{
			if (!Glyphs.TryGetValue(character, out FontGlyph glyph))
				continue;

			if (glyph.Width > 0 && glyph.Height > 0)
			{
				float left = penX + glyph.BearingX;
				float top = -glyph.BearingY;
				float right = left + glyph.Width;
				float bottom = top + glyph.Height;

				minX = System.MathF.Min(minX, left);
				minY = System.MathF.Min(minY, top);
				maxX = System.MathF.Max(maxX, right);
				maxY = System.MathF.Max(maxY, bottom);
			}

			penX += glyph.Advance;
		}

		if (minX > maxX || minY > maxY)
			return default;

		float scale = actualSize / Size;
		return new(minX * scale, minY * scale, (maxX - minX) * scale, (maxY - minY) * scale);
	}
}

[ResourceLoader]
internal sealed class FontLoader : ResourceLoader<Font>
{
	/// <inheritdoc/>
	public override Font? LoadResource(byte[] data, string? name = null) => FontEngine.FromBytes(data);
}
