// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.GUI.Layouts;
using Beryl.GUI.Styles;
using Beryl.Math;

namespace Beryl.GUI.Widgets;

public class Checkbox : Widget
{
	/// <summary> The text displayed next to the check box. </summary>
	public string Text
	{
		get => TextLabel.Text;
		set => TextLabel.Text = value;
	}

	/// <summary> Whether this <see cref="Checkbox"/> is checked. </summary>
	public bool IsChecked
	{
		get => field;
		set
		{
			if (field == value)
				return;

			field = value;

			if (field)
				Checked?.Invoke();
			else
				Unchecked?.Invoke();
		}
	}

	/// <summary> Called when this <see cref="Checkbox"/> becomes checked. </summary>
	public event Action? Checked;

	/// <summary> Called when this <see cref="Checkbox"/> becomes unchecked. </summary>
	public event Action? Unchecked;

	/// <summary> The <see cref="Button"/> that acts as the check box. </summary>
	protected Button ToggleButton { get; }

	/// <summary> The <see cref="Label"/> that displays <see cref="Text"/>. </summary>
	protected Label TextLabel { get; }


	public Checkbox() : this(string.Empty) { }
	public Checkbox(string text)
	{
		Layout = new ListLayout(ListLayout.ListDirection.Horizontal, 6, ListLayout.CrossAxisAlignment.Center);

		ToggleButton = new Button
		{
			PreferredSize = new(18, 18),
			HorizontalSizePolicy = SizePolicy.Fixed,
			VerticalSizePolicy = SizePolicy.Fixed
		};

		ToggleButton.Style.BackgroundColor = Color.Transparent;
		ToggleButton.Style.Padding = new Thickness(0);
		ToggleButton.Pressed += () => IsChecked = !IsChecked;

		TextLabel = new Label(text)
		{
			HorizontalSizePolicy = SizePolicy.Preferred,
			VerticalSizePolicy = SizePolicy.Fixed
		};

		Children.Add(ToggleButton);
		Children.Add(TextLabel);
	}

	/// <inheritdoc/>
	public override void Draw(PaintEngine pEngine)
	{
		// Styling hack
		Rect box = ToggleButton.Bounds;
		pEngine.DrawRoundedRect(box, Style.BackgroundColor, Style.Radius);

		if (!IsChecked || box.Size.X <= 0 || box.Size.Y <= 0)
			return;

		float inset = Mathematics.Min(box.Size.X, box.Size.Y) * 0.15f;
		Rect mark = new(box.Position.X + inset, box.Position.Y + inset, box.Size.X - inset * 2, box.Size.Y - inset * 2);

		float scale = Mathematics.Min(mark.Size.X / box.Size.X, mark.Size.Y / box.Size.Y);
		Corners radius = new(Style.Radius.TopLeft * scale, Style.Radius.TopRight * scale, Style.Radius.BottomRight * scale, Style.Radius.BottomLeft * scale);

		pEngine.DrawRoundedRect(mark, Style.Color, radius);
	}
}
