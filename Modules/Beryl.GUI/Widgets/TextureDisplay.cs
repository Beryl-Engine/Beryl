// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.Rendering.Resources;

namespace Beryl.GUI.Widgets;

/// <summary>
/// A <see cref="Widget"/> that displays a <see cref="Texture"/>.
/// </summary>
public class TextureDisplay : Widget
{
	/// <summary> The <see cref="Texture"/> to display. </summary>
	public Texture? Texture { get; set; }

	public TextureDisplay() { }
	public TextureDisplay(Texture? texture)
	{
		Texture = texture;
		if (Texture == null)
			return;

		PreferredSize = new(Texture.Width, Texture.Height);
	}

	/// <inheritdoc/>
	public override void Draw(PaintEngine pEngine)
	{
		base.Draw(pEngine);
		if (Texture == null)
			return;

		pEngine.DrawTexture(Bounds, Texture);
	}
}
