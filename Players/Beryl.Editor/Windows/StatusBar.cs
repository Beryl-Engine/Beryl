// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.Common.Utility;
using Beryl.GUI.Layouts;
using Beryl.GUI.Widgets;
using Beryl.Math;

namespace Beryl.Editor.UI;

internal sealed class StatusBar : Widget
{
	public Label Label { get; }

	public StatusBar()
	{
		Name = "statusbar";
		PreferredSize = new(0, 15);
		VerticalSizePolicy = SizePolicy.Fixed;
		HorizontalSizePolicy = SizePolicy.Expanding;
		Layout = new ListLayout(ListLayout.ListDirection.Horizontal);

		Label = new Label("Ready");
		Label.Style.FontWeight = GUI.Styles.FontWeight.Bold;
		Children.Add(Label);

		BerylConsole.Logged += (message, color) =>
		{
			Label.Text = message.ToString();
			Label.Style.Color = FromConsoleColor(color);
		};
	}

	private Color FromConsoleColor(ConsoleColor color) => color switch
	{
		ConsoleColor.White => Color.White,
		ConsoleColor.Red => Color.Red,
		ConsoleColor.Yellow => Color.From255(245, 194, 66, 255),
		_ => Color.White
	};
}
