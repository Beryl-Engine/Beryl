// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.GUI.Layouts;
using Beryl.GUI.Styles;
using Beryl.Math;

namespace Beryl.GUI.Widgets;

public class Label : Widget
{
	public string Text { get; set; } = string.Empty;

	public Label(string text) => Text = text;
	public Label() { }

	/// <inheritdoc/>
	protected override SizeRequest MeasureContent(Vector2 availableSize)
	{
		if (string.IsNullOrEmpty(Text))
			return SizeRequest.Empty;

		Rect measured = Font.Default.MeasureLayoutBounds(Text);
		return SizeRequest.FromContent(measured.Size);
	}

	/// <inheritdoc/>
	public override void Draw(PaintEngine pEngine)
	{
		base.Draw(pEngine);

		if (string.IsNullOrEmpty(Text))
			return;

		Rect content = Style.Padding.Deflate(Bounds);

		Font font = Font.Default;
		Rect layout = font.MeasureLayoutBounds(Text);
		Rect ink = font.MeasureBounds(Text);

		float x = Style.TextAlign switch
		{
			TextAlign.Left => content.Position.X - ink.Position.X,
			TextAlign.Right => content.Position.X + content.Size.X - ink.Size.X - ink.Position.X,
			TextAlign.Center => content.Position.X + (content.Size.X - ink.Size.X) * 0.5f - ink.Position.X,
			_ => content.Position.X
		};

		float y = content.Position.Y + (content.Size.Y - layout.Size.Y) * 0.5f - layout.Position.Y;

		pEngine.DrawText(Text, new Vector2(x, y), Style.Color, font, font.Size, Style.FontWeight);
	}
}
