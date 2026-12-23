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

	private Button? selectedButton;

	public HierarchyWindow()
	{
		var scene = ModuleManager.GetModule<SceneModule>();
		if (scene == null)
			return;

		Content.Layout = new ListLayout(ListLayout.ListDirection.Vertical, 5);

		Widget topBar = new()
		{
			Layout = new ListLayout(ListLayout.ListDirection.Horizontal, 2f),
			HorizontalSizePolicy = SizePolicy.Expanding,
			Children =
			{
				new LineEdit()
				{
					HorizontalSizePolicy = SizePolicy.Expanding,
					Placeholder = "Search"
				}
			}
		};

		Content.Children.Add(topBar);

		Widget background = new()
		{
			Name = "background",

			HorizontalSizePolicy = SizePolicy.Expanding,
			VerticalSizePolicy = SizePolicy.Expanding,
			Layout = new ListLayout(ListLayout.ListDirection.Vertical, 2f)
		};

		Content.Children.Add(background);

		BerylEditor.SelectionChanged += ApplySelection;

		foreach (var entity in scene.CurrentScene.Entities)
		{
			HierarchyEntryButton nameArea = new(entity.Name, new TextureDisplay(Icons.Cube) { PreferredSize = new(18, 18) })
			{
				HorizontalSizePolicy = SizePolicy.Expanding
			};

			Buttons.Add(entity, nameArea);

			nameArea.Pressed += () => BerylEditor.CurrentSelection = new BerylEditor.EntitySelection(entity);

			background.Children.Add(nameArea);
		}

		ApplySelection(BerylEditor.CurrentSelection);
	}

	private void ApplySelection(BerylEditor.Selection? selection)
	{
		if (selectedButton != null)
			selectedButton.Style.BackgroundColor = Color.Transparent;

		selectedButton = null;

		if (selection is not BerylEditor.EntitySelection entitySelection)
			return;

		if (!Buttons.TryGetValue(entitySelection.Entity, out Button? button))
			return;

		Color selectionColor = Color.FromHex("#2297f3");
		selectionColor.A = 0.75f;

		button.Style.BackgroundColor = selectionColor;
		selectedButton = button;
	}
}


internal sealed class HierarchyEntryButton : Button
{
	public HierarchyEntryButton(string text, Widget icon) : base(text)
	{
		Layout = new ListLayout(ListLayout.ListDirection.Horizontal, 4) { HorizontalAlignment = ListLayout.AxisAlignment.Center };
		Children.Insert(0, icon);
	}
}
