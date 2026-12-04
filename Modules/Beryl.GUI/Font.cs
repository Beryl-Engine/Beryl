// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.Common.Resources;
using Beryl.Common.Resources.DefaultProvider;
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

	/// <summary> Default system <see cref="Font"/>. </summary>
	public static Font Default { get; } = FontEngine.GetSystemFont("Arial") ?? new Font(new Texture(0, 0, TextureFormat.R8), FontEngine.FontSize);

	internal Font(Texture atlas, int size)
	{
		FontAtlas = atlas;
		Size = size;
	}
}

[ResourceLoader]
internal sealed class FontLoader : ResourceLoader<Font>
{
	/// <inheritdoc/>
	public override Font? LoadResource(byte[] data, string? name = null) => FontEngine.FromBytes(data);
}
