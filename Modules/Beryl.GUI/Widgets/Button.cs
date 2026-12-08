// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.GUI.Layouts;
using Beryl.GUI.Styles;
using Beryl.Math;

namespace Beryl.GUI.Widgets;

public class Button : Widget
{
	/// <summary> The text to draw on this <see cref="Button"/>. </summary>
	public string Text
	{
		get => TextLabel.Text;
		set => TextLabel.Text = value;
	}

	public bool IsHovered { get; private set; }
	public bool IsPressed { get; private set; }

	public event Action? Pressed;
	public event Action? Released;
	public event Action? Hovered;
	public event Action? Unhovered;

	/// <summary> The <see cref="Label"/> that renders <see cref="Text"/>. </summary>
	protected Label TextLabel { get; }

	public Button() : this(string.Empty) { }
	public Button(string text)
	{
		TextLabel = new Label
		{
			HorizontalSizePolicy = SizePolicy.Expanding,
			VerticalSizePolicy = SizePolicy.Expanding
		};

		TextLabel.Style.BackgroundColor = Color.Transparent;
		TextLabel.Style.Padding = new Thickness(0);

		Children.Add(TextLabel);
		Layout = new AnchorLayout(AnchorLayout.AnchorPoint.Center);
		Text = text;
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
