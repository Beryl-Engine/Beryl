// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.Math;
using Beryl.Rendering.Resources;
using Beryl.RHI.Resources;
using StbTrueTypeNext;

namespace Beryl.GUI;

internal static class FontEngine
{
	private const int AtlasWidth = 512;
	private const int AtlasHeight = 512;
	internal const int FontSize = 15;

	internal const int SdfPadding = 4;
	internal const float SdfPixelDistanceScale = 128;

	private const int Padding = 1;

	private const int FirstCharacter = 32;
	private const int LastCharacter = 126;

	private sealed record GlyphBitmap(uint Codepoint, int Width, int Height, int XOffset, int YOffset, float Advance, byte[] Bitmap);

	/// <summary> Loads a <see cref="Font"/> from it's byte data. </summary>
	public static Font FromBytes(ReadOnlySpan<byte> data)
	{
		var font = new STBFont(data.ToArray()); // Any way to not allocate array here?
		float scale = font.ScaleForPixelHeight(FontSize);
		font.GetFontVMetrics(out int ascent, out int descent, out int lineGap);

		float pixelDistanceScale = SdfPixelDistanceScale / SdfPadding;
		byte onEdgeValue = 128;

		var glyphBitmaps = new List<GlyphBitmap>();

		for (uint codepoint = FirstCharacter; codepoint <= LastCharacter; codepoint++)
		{
			int glyphIndex = font.FindGlyphIndex((int)codepoint);
			if (glyphIndex == 0 && codepoint != FirstCharacter)
				continue;

			byte[]? bitmap = font.GetGlyphSDF(
				scale,
				glyphIndex,
				SdfPadding,
				onEdgeValue,
				pixelDistanceScale,
				out int width,
				out int height,
				out int xOffset,
				out int yOffset
			);

			font.GetGlyphHMetrics(glyphIndex, out int advanceWidth, out _);

			glyphBitmaps.Add(new(
				codepoint,
				bitmap == null ? 0 : width,
				bitmap == null ? 0 : height,
				xOffset,
				yOffset,
				advanceWidth * scale,
				bitmap ?? []
			));
		}

		byte[] pixels = new byte[AtlasWidth * AtlasHeight];

		int cursorX = Padding;
		int cursorY = Padding;
		int rowHeight = 0;

		var glyphs = new Dictionary<uint, FontGlyph>();
		foreach (var glyph in glyphBitmaps)
		{
			int width = glyph.Width;
			int height = glyph.Height;

			if (cursorX + width + Padding > AtlasWidth)
			{
				cursorX = Padding;
				cursorY += rowHeight + Padding;
				rowHeight = 0;
			}

			if (cursorY + height + Padding > AtlasHeight)
				throw new InvalidDataException("Font glyphs exceeded the atlas dimensions.");

			if (width > 0 && height > 0)
			{
				for (int y = 0; y < height; y++)
					Array.Copy(glyph.Bitmap, y * width, pixels, (cursorY + y) * AtlasWidth + cursorX, width);
			}

			glyphs.Add(glyph.Codepoint, new(
				cursorX,
				cursorY,
				width,
				height,
				glyph.XOffset,
				-glyph.YOffset,
				glyph.Advance
			));

			cursorX += width + Padding;
			rowHeight = Mathematics.Max(rowHeight, height);
		}

		var sampler = new Sampler
		{
			Filter = SamplerFilter.Bilinear,
			WrapU = TextureWrapMode.Clamp,
			WrapV = TextureWrapMode.Clamp
		};

		Texture atlas = new(AtlasWidth, AtlasHeight, TextureFormat.R8, pixels, sampler);

		var result = new Font(atlas, FontSize, SdfPadding, pixelDistanceScale, ascent * scale, descent * scale, lineGap * scale);
		foreach (var glyph in glyphs)
			result.Glyphs.Add(glyph.Key, glyph.Value);

		return result;
	}
}
