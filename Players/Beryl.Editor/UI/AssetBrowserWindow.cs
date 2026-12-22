// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.Common;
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
		foreach (var file in Application.ResourceProvider.GetFilesInDirectory("Assets/"))
			Content.Children.Add(BuildAssetDisplay(file));
	}

	public Widget BuildAssetDisplay(Common.Resources.FileInfo file) => new Label(file.Name);
}
