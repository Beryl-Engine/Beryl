// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.Common;
using Beryl.GUI.Layouts;
using Beryl.GUI.Widgets;
using Beryl.Rendering.Resources;
using Beryl.Scenes;

namespace Beryl.Editor.UI;

internal sealed class HierarchyWindow : DockableWindow
{
	/// <inheritdoc/>
	public override string Title { get; } = "Hierarchy";

	/// <inheritdoc/>
	public override Texture Icon { get; } = Icons.Flowchart;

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

		foreach (var entity in scene.CurrentScene.Entities)
		{
			Widget nameArea = new()
			{
				HorizontalSizePolicy = SizePolicy.Expanding,
				Layout = new ListLayout(ListLayout.ListDirection.Horizontal, 6) { HorizontalAlignment = ListLayout.AxisAlignment.Center },

				Children =
				{
					new TextureDisplay(Icons.Stacks) { PreferredSize = new(16, 16) },
					new Label(entity.Name),
				}
			};

			background.Children.Add(nameArea);
		}
	}
}
