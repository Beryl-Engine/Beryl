// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.GUI.Layouts;
using Beryl.GUI.Styles;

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
			Name = "indicator",
			PreferredSize = new(18, 18),
			HorizontalSizePolicy = SizePolicy.Fixed,
			VerticalSizePolicy = SizePolicy.Fixed
		};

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
}
