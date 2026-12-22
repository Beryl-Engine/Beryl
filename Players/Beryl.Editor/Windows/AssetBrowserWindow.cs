// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.Common;
using Beryl.Editor.Menus;
using Beryl.GUI.Layouts;
using Beryl.GUI.Widgets;
using Beryl.Input;
using Beryl.Input.Devices;
using Beryl.Math;
using Beryl.Rendering.Resources;

namespace Beryl.Editor.UI;

internal sealed class AssetBrowserWindow : DockableWindow
{
	/// <inheritdoc/>
	public override string Title { get; } = "Asset Browser";

	/// <inheritdoc/>
	public override Texture Icon { get; } = Icons.FolderData;

	private readonly InputModule? input = ModuleManager.GetModule<InputModule>();

	private Menu? assetsMenu;
	private bool wasSecondaryDown;

	public AssetBrowserWindow()
	{
		Content.Layout = new ListLayout(ListLayout.ListDirection.Horizontal, 5f);
		foreach (var file in Application.ResourceProvider.GetFilesInDirectory("Assets"))
			Content.Children.Add(BuildAssetDisplay(file));
	}

	/// <inheritdoc/>
	public override void Update()
	{
		base.Update();

		bool isSecondaryDown = input?.PrimaryMouse?.IsButtonDown(Mouse.Button.Right) ?? false;
		bool wasDown = wasSecondaryDown;
		wasSecondaryDown = isSecondaryDown;

		if (!isSecondaryDown || wasDown)
			return;

		Vector2 cursor = CursorProvider.Position;
		if (!Bounds.Contains(cursor.X, cursor.Y))
			return;

		assetsMenu ??= CreateAssetsMenu();
		assetsMenu?.Open(this, cursor);
	}

	private Menu? CreateAssetsMenu()
	{
		Menu menu = new("Assets");
		if (menu.Children.Count == 0)
			return null;

		menu.IsVisible = false;
		return menu;
	}

	public Widget BuildAssetDisplay(Common.Resources.FileInfo file)
	{
		Widget icon = new()
		{
			Name = "icon",
			PreferredSize = new Math.Vector2(64, 64)
		};

		Label name = new(file.Name);

		Widget assetDisplay = new()
		{
			Name = "assetDisplay",
			Layout = new ListLayout(ListLayout.ListDirection.Vertical, 5f) { HorizontalAlignment = ListLayout.AxisAlignment.Center },
			Children =
			{
				icon,
				name
			}
		};

		return assetDisplay;
	}
}
