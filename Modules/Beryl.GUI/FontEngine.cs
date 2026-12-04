// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.Math;
using Beryl.Rendering.Resources;
using StbTrueTypeNext;

namespace Beryl.GUI;

internal static class FontEngine
{
	public static IEnumerable<string> SystemFontPaths
	{
		get
		{
			foreach (string directory in SystemFontDirectories)
			{
				foreach (string file in Directory.EnumerateFiles(directory, "*.*", SearchOption.AllDirectories))
				{
					string extension = Path.GetExtension(file);
					if (extension.Equals(".ttf", StringComparison.OrdinalIgnoreCase) || extension.Equals(".otf", StringComparison.OrdinalIgnoreCase))
						yield return file;
				}
			}
		}
	}

	internal static IEnumerable<string> SystemFontDirectories
	{
		get
		{
			string home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

			// TODO: Verify these are accurate
			if (OperatingSystem.IsWindows())
			{
				yield return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "Fonts");
				yield return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Microsoft", "Windows", "Fonts");
			}
			else if (OperatingSystem.IsMacOS())
			{
				yield return "/System/Library/Fonts";
				yield return "/Library/Fonts";
				yield return Path.Combine(home, "Library", "Fonts");
			}
			else if (OperatingSystem.IsLinux())
			{
				yield return "/usr/share/fonts";
				yield return "/usr/local/share/fonts";
				yield return Path.Combine(home, ".fonts");
				yield return Path.Combine(home, ".local", "share", "fonts");
			}
		}
	}

	private const int AtlasWidth = 512;
	private const int AtlasHeight = 512;
	internal const int FontSize = 32;
	private const int Padding = 1;

	private const int FirstCharacter = 32;
	private const int LastCharacter = 126;

	private sealed record GlyphBitmap(
		uint Codepoint,
		int Width,
		int Height,
		int XOffset,
		int YOffset,
		float Advance,
		float BearingX,
		byte[]? Bitmap,
		int BitmapOffset
	);

	/// <summary> Loads a <see cref="Font"/> provided by the operating system. </summary>
	public static Font? GetSystemFont(string name)
	{
		string? fontPath = SystemFontPaths.FirstOrDefault(path => Path.GetFileName(path).Contains("Arial", StringComparison.OrdinalIgnoreCase));
		if (fontPath != null)
			return FromBytes(File.ReadAllBytes(fontPath));

		return null;
	}

	/// <summary> Loads a <see cref="Font"/> from it's byte data. </summary>
	public static Font FromBytes(ReadOnlySpan<byte> data)
	{
		var font = new STBFont(data.ToArray()); // Anyway to not allocate array here?
		float scale = font.ScaleForPixelHeight(FontSize);

		var glyphBitmaps = new List<GlyphBitmap>();

		for (uint codepoint = FirstCharacter; codepoint <= LastCharacter; codepoint++)
		{
			int glyphIndex = font.FindGlyphIndex((int)codepoint);
			if (glyphIndex == 0 && codepoint != FirstCharacter)
				continue;

			var bitmap = font.CreateGlyphBitmap(glyphIndex, scale, scale);

			font.GetGlyphHMetrics(glyphIndex, out int advanceWidth, out int leftSideBearing);

			glyphBitmaps.Add(new(
				codepoint,
				bitmap?.Width ?? 0,
				bitmap?.Height ?? 0,
				bitmap?.XOffset ?? 0,
				bitmap?.YOffset ?? 0,
				advanceWidth * scale,
				leftSideBearing * scale,
				bitmap?.Bitmap,
				bitmap?.BitmapOffset ?? 0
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

			if (glyph.Bitmap != null && width > 0 && height > 0)
			{
				for (int y = 0; y < height; y++)
				{
					Array.Copy(
						glyph.Bitmap,
						glyph.BitmapOffset + y * width,
						pixels,
						(cursorY + y) * AtlasWidth + cursorX,
						width
					);
				}
			}

			glyphs.Add(glyph.Codepoint, new(
				cursorX,
				cursorY,
				width,
				height,
				glyph.BearingX + glyph.XOffset,
				-glyph.YOffset,
				glyph.Advance
			));

			cursorX += width + Padding;
			rowHeight = Mathematics.Max(rowHeight, height);
		}

		Texture atlas = new(AtlasWidth, AtlasHeight, RHI.Resources.TextureFormat.R8, pixels);

		var result = new Font(atlas, FontSize);
		foreach (var glyph in glyphs)
			result.Glyphs.Add(glyph.Key, glyph.Value);

		return result;
	}
}
