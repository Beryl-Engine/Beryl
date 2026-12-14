// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.GUI.Widgets;
using Beryl.Rendering.Resources;

namespace Beryl.Editor.UI;

internal sealed class SceneWindow : DockableWindow
{
	/// <inheritdoc/>
	public override string Title { get; } = "Scene";

	/// <inheritdoc/>
	public override Texture Icon { get; } = Icons.Landscape;

	public SceneWindow()
	{
		TextureDisplay sceneView = new()
		{
			HorizontalSizePolicy = GUI.Layouts.SizePolicy.Expanding,
			VerticalSizePolicy = GUI.Layouts.SizePolicy.Expanding
		};

		Content.Children.Add(sceneView);
	}
}
