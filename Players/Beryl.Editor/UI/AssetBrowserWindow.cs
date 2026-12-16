// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.GUI.Widgets;
using Beryl.Rendering.Resources;

namespace Beryl.Editor.UI;

internal sealed class AssetBrowserWindow : DockableWindow
{
	/// <inheritdoc/>
	public override string Title { get; } = "Asset Browser";

	/// <inheritdoc/>
	public override Texture Icon { get; } = Icons.FolderData;

	public AssetBrowserWindow()
	{
		Label entityName = new("My Awesome Project Assets");
		entityName.Style.FontWeight = GUI.Styles.FontWeight.Bold;

		Content.Children.Add(entityName);
	}
}
