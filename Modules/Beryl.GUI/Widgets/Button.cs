// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.GUI.Styles;
using Beryl.Math;

namespace Beryl.GUI.Widgets;

public class Button : Widget
{
	/// <summary> The text to draw on this <see cref="Button"/>. </summary>
	public string Text { get; set; } = string.Empty;

	public bool IsHovered { get; private set; }
	public bool IsPressed { get; private set; }

	public event Action? Pressed;
	public event Action? Released;
	public event Action? Hovered;
	public event Action? Unhovered;

	/// <inheritdoc/>
	public override void Draw(PaintEngine pEngine)
	{
		base.Draw(pEngine);

		if (string.IsNullOrEmpty(Text))
			return;

		Rect content = Style.Padding.Deflate(Bounds);

		Font font = Font.Default;
		Rect measured = font.MeasureBounds(Text);

		float scale = Mathematics.Min(content.Size.X / measured.Size.X, content.Size.Y / measured.Size.Y);

		float x = Style.TextAlign switch
		{
			TextAlign.Left => content.Position.X - measured.Position.X * scale,
			TextAlign.Right => content.Position.X + content.Size.X - measured.Size.X * scale - measured.Position.X * scale,
			TextAlign.Center => content.Position.X + (content.Size.X - measured.Size.X * scale) * 0.5f - measured.Position.X * scale,
			_ => content.Position.X
		};

		float y = content.Position.Y + (content.Size.Y - measured.Size.Y * scale) * 0.5f - measured.Position.Y * scale;

		pEngine.DrawText(Text, new Vector2(x, y), Style.Color, font, font.Size * scale);
	}

	/// <inheritdoc/>
	public override void Update()
	{
		base.Update();

		bool hovered = Bounds.Contains(CursorProvider.Position.X, CursorProvider.Position.Y);

		if (hovered != IsHovered)
		{
			IsHovered = hovered;

			if (IsHovered)
				Hovered?.Invoke();
			else
				Unhovered?.Invoke();
		}

		bool pressed = IsHovered && CursorProvider.IsPrimaryDown;

		if (pressed != IsPressed)
		{
			IsPressed = pressed;

			if (IsPressed)
				Pressed?.Invoke();
			else
				Released?.Invoke();
		}
	}
}
