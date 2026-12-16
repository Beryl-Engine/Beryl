// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.Common;
using Beryl.GUI.Layouts;
using Beryl.GUI.Widgets;
using Beryl.Math;
using Beryl.Rendering.Resources;
using Beryl.Scenes;
using Beryl.Scenes.Entities;

namespace Beryl.Editor.UI;

internal sealed class HierarchyWindow : DockableWindow
{
	/// <inheritdoc/>
	public override string Title { get; } = "Hierarchy";

	/// <inheritdoc/>
	public override Texture Icon { get; } = Icons.Flowchart;

	public Dictionary<Entity, Button> Buttons { get; } = new();

	public HierarchyWindow()
	{
		var scene = ModuleManager.GetModule<SceneModule>();
		if (scene == null)
			return;

		Content.Layout = new AnchorLayout();

		Widget background = new()
		{
			Name = "background",

			HorizontalSizePolicy = SizePolicy.Expanding,
			VerticalSizePolicy = SizePolicy.Expanding,
			Layout = new ListLayout(ListLayout.ListDirection.Vertical, 5f)
		};

		Content.Children.Add(background);

		BerylEditor.SelectionChanged += (selection) =>
		{
			if (BerylEditor.Selection != null)
				Buttons[BerylEditor.Selection].Style.BackgroundColor = Color.Transparent;

			if (selection == null)
				return;

			if (Buttons.TryGetValue(selection, out Button? button))
				button.Style.BackgroundColor = Color.FromHex("#2297f3");
		};

		foreach (var entity in scene.CurrentScene.Entities)
		{
			Button nameArea = new(entity.Name)
			{
				Name = "hierarchyButton",
				HorizontalSizePolicy = SizePolicy.Expanding,
				Layout = new ListLayout(ListLayout.ListDirection.Horizontal, 6) { HorizontalAlignment = ListLayout.AxisAlignment.Center },
			};

			// Hack whilst styling is broken
			nameArea.Style.Padding = new(2);
			nameArea.Style.Radius = new(0);
			nameArea.Style.BackgroundColor = Color.Transparent;

			nameArea.Children.Insert(0, new TextureDisplay(Icons.Stacks) { PreferredSize = new(16, 16) });

			Buttons.Add(entity, nameArea);

			nameArea.Pressed += () => BerylEditor.Selection = entity;

			background.Children.Add(nameArea);
		}
	}
}
