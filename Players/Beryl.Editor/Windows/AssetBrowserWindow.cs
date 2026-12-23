// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using System.Reflection;

using Beryl.Assemblies;
using Beryl.Common;
using Beryl.Common.Resources.DefaultProvider;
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

	// Should we auto cache resources?
	private static readonly Dictionary<string, Texture> iconCache = new(StringComparer.OrdinalIgnoreCase);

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
		Widget icon = new TextureDisplay(GetAssetIcon(file.Name))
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

	private static Texture GetAssetIcon(string fileName)
	{
		string extension = Path.GetExtension(fileName);

		foreach (var assembly in Reflection.GameAssemblies)
		{
			foreach (Type type in assembly.Types)
			{
				if (!type.IsClass || type.IsAbstract || type.GetCustomAttribute<ResourceLoaderAttribute>(inherit: false) is not { } attribute)
					continue;

				if (!attribute.Extensions.Any(e => string.Equals(e, extension, StringComparison.OrdinalIgnoreCase)))
					continue;

				if (string.IsNullOrEmpty(attribute.Icon))
					return Icons.FileLarge;

				if (!iconCache.TryGetValue(attribute.Icon, out Texture? icon))
				{
					icon = Icons.Get(attribute.Icon);
					iconCache[attribute.Icon] = icon;
				}

				return icon;
			}
		}

		return Icons.FileLarge;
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
