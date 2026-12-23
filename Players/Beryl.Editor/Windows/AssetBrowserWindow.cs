// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.Common;
using Beryl.Editor.Menus;
using Beryl.GUI.Layouts;
using Beryl.GUI.Styles;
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

	/// <summary> The currently selected asset as <see cref="Common.Resources.FileInfo"/>. </summary>
	public Common.Resources.FileInfo? Selected => BerylEditor.CurrentSelection is BerylEditor.AssetSelection selection ? selection.File : null;

	private readonly InputModule? input = ModuleManager.GetModule<InputModule>();
	private readonly Dictionary<(string Path, string Name), Button> buttons = new();

	private Menu? assetsMenu;
	private Button? selectedButton;
	private bool wasSecondaryDown;

	public AssetBrowserWindow()
	{
		Content.Layout = new ListLayout(ListLayout.ListDirection.Horizontal, 5f);
		foreach (var file in Application.ResourceProvider.GetFilesInDirectory("Assets"))
			Content.Children.Add(BuildAssetEntry(file));

		BerylEditor.SelectionChanged += ApplySelection;
		ApplySelection(BerylEditor.CurrentSelection);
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

	public Widget BuildAssetEntry(Common.Resources.FileInfo file)
	{
		Widget icon = new()
		{
			Name = "icon",
			PreferredSize = new Math.Vector2(64, 64)
		};

		AssetEntryButton assetEntry = new(file.Name, icon);

		assetEntry.Style.BackgroundColor = Color.Transparent;
		assetEntry.Pressed += () => BerylEditor.CurrentSelection = new BerylEditor.AssetSelection(file);

		buttons[(file.Path, file.Name)] = assetEntry;

		return assetEntry;
	}

	private void ApplySelection(BerylEditor.Selection? selection)
	{
		if (selectedButton != null)
			selectedButton.Style.BackgroundColor = Color.Transparent;

		selectedButton = null;

		if (selection is not BerylEditor.AssetSelection assetSelection)
			return;

		if (!buttons.TryGetValue((assetSelection.File.Path, assetSelection.File.Name), out Button? button))
			return;

		Color selectionColor = Color.FromHex("#2297f3");
		selectionColor.A = 0.75f;

		button.Style.BackgroundColor = selectionColor;
		selectedButton = button;
	}
}


internal sealed class AssetEntryButton : Button
{
	public AssetEntryButton(string text, Widget icon) : base(text)
	{
		Layout = new ListLayout(ListLayout.ListDirection.Vertical, 5f) { HorizontalAlignment = ListLayout.AxisAlignment.Center };

		TextLabel.HorizontalSizePolicy = SizePolicy.Preferred;
		TextLabel.VerticalSizePolicy = SizePolicy.Preferred;
		TextLabel.Style.TextAlign = TextAlign.Center;

		Children.Insert(0, icon);
	}
}
