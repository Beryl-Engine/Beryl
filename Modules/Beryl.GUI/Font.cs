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

	/// <summary> Distance from the baseline to the highest glyph top. </summary>
	public float Ascent { get; }

	/// <summary> Distance from the baseline to the lowest glyph bottom. </summary>
	public float Descent { get; }

	/// <summary> Extra line spacing. </summary>
	public float LineGap { get; }

	/// <summary> The consistent line height for this font. </summary>
	public float LineHeight => Ascent - Descent + LineGap;

	/// <summary> Pixels of distance field padding stored around each glyph in <see cref="FontAtlas"/>. </summary>
	public int Padding { get; }

	/// <summary> Multiplier that maps signed distance in pixels to the stored byte range. </summary>
	public float DistanceFieldScale { get; }

	/// <summary> Default engine <see cref="Font"/>. </summary>
	public static Font Default { get; } = Application.ResourceProvider.GetResource<Font>("Assets/Defaults/Inter-Variable.ttf") ?? new Font(new Texture(0, 0, TextureFormat.R8), 32, 0, 0, 0, 0);

	internal Font(Texture atlas, int size, int padding, float distanceFieldScale, float ascent = 0, float descent = 0, float lineGap = 0)
	{
		FontAtlas = atlas;
		Size = size;
		Padding = padding;
		DistanceFieldScale = distanceFieldScale;
		Ascent = ascent;
		Descent = descent;
		LineGap = lineGap;
	}

	/// <summary> Measures the ink bounds of text written using this <see cref="Font"/>. </summary>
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

			float inkWidth = glyph.Width - Padding * 2;
			float inkHeight = glyph.Height - Padding * 2;

			if (inkWidth > 0 && inkHeight > 0)
			{
				float left = penX + glyph.BearingX + Padding;
				float top = -glyph.BearingY + Padding;
				float right = left + inkWidth;
				float bottom = top + inkHeight;

				minX = Mathematics.Min(minX, left);
				minY = Mathematics.Min(minY, top);
				maxX = Mathematics.Max(maxX, right);
				maxY = Mathematics.Max(maxY, bottom);
			}

			penX += glyph.Advance;
		}

		if (minX > maxX || minY > maxY)
			return default;

		float scale = actualSize / Size;
		return new(minX * scale, minY * scale, (maxX - minX) * scale, (maxY - minY) * scale);
	}

	// Hacky
	/// <summary> Measures text using ink width and a consistent font line height. </summary>
	public Rect MeasureLayoutBounds(string text, float? size = null)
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

			float inkWidth = glyph.Width - Padding * 2;
			float inkHeight = glyph.Height - Padding * 2;

			if (inkWidth > 0 && inkHeight > 0)
			{
				float left = penX + glyph.BearingX + Padding;
				float top = -glyph.BearingY + Padding;
				float right = left + inkWidth;
				float bottom = top + inkHeight;

				minX = Mathematics.Min(minX, left);
				minY = Mathematics.Min(minY, top);
				maxX = Mathematics.Max(maxX, right);
				maxY = Mathematics.Max(maxY, bottom);
			}

			penX += glyph.Advance;
		}

		float scale = actualSize / Size;
		float lineHeight = LineHeight > 0 ? LineHeight : (maxY >= minY ? (maxY - minY) : 0);
		float topBound = LineHeight > 0 ? -Ascent : (minY <= maxY ? minY : 0);

		if (minX > maxX)
			return lineHeight > 0 ? new(0, topBound * scale, penX * scale, lineHeight * scale) : default;

		return new(minX * scale, topBound * scale, (maxX - minX) * scale, lineHeight * scale);
	}
}

[ResourceLoader(".ttf", ".otf", Icon = "file_large.png")]
internal sealed class FontLoader : ResourceLoader<Font>
{
	/// <inheritdoc/>
	public override Font? LoadResource(byte[] data, string? name = null) => FontEngine.FromBytes(data);
}
