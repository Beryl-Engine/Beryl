// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

namespace Beryl.GUI.Widgets;

public class Button : Widget
{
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
		pEngine.DrawText(Text, Bounds.Position + new Math.Vector2(0, Bounds.Size.Y), Math.Color.Black, Font.Default, 16f);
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
