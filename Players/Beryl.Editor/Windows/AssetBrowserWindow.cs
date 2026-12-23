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
	public Common.Resources.FileInfo? Selected
	{
		get => field;
		set
		{
			if (value == field)
				return;

			if (field is { } previous)
				SetSelectedVisual(previous, false);

			field = value;

			if (value is { } current)
				SetSelectedVisual(current, true);

			SelectionChanged?.Invoke(value);
		}
	}

	/// <summary> Called when <see cref="Selected"/> changes. </summary>
	public event Action<Common.Resources.FileInfo?>? SelectionChanged;

	private readonly InputModule? input = ModuleManager.GetModule<InputModule>();
	private readonly Dictionary<(string Path, string Name), Button> buttons = new();

	private Menu? assetsMenu;
	private bool wasSecondaryDown;

	public AssetBrowserWindow()
	{
		Content.Layout = new ListLayout(ListLayout.ListDirection.Horizontal, 5f);
		foreach (var file in Application.ResourceProvider.GetFilesInDirectory("Assets"))
			Content.Children.Add(BuildAssetEntry(file));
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
		assetEntry.Pressed += () => Selected = file;

		buttons[(file.Path, file.Name)] = assetEntry;

		if (Selected == file)
			SetSelectedVisual(file, true);

		return assetEntry;
	}

	private void SetSelectedVisual(Common.Resources.FileInfo file, bool selected)
	{
		if (!buttons.TryGetValue((file.Path, file.Name), out Button? button))
			return;

		if (!selected)
		{
			button.Style.BackgroundColor = Color.Transparent;
			return;
		}

		Color selectionColor = Color.FromHex("#2297f3");
		selectionColor.A = 0.75f;
		button.Style.BackgroundColor = selectionColor;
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
