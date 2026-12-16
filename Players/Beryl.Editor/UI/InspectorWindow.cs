// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.GUI.Widgets;
using Beryl.Rendering.Resources;

namespace Beryl.Editor.UI;

internal sealed class InspectorWindow : DockableWindow
{
	/// <inheritdoc/>
	public override string Title { get; } = "Inspector";

	/// <inheritdoc/>
	public override Texture Icon { get; } = Icons.Magnify;

	public InspectorWindow()
	{
		Label entityName = new("Entity");
		entityName.Style.FontWeight = GUI.Styles.FontWeight.Bold;

		BerylEditor.SelectionChanged += (selection) => entityName.Text = selection?.Name ?? "Entity";

		Content.Children.Add(entityName);
	}
}
