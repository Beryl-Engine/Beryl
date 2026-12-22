// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.Common;
using Beryl.GUI.Widgets;
using Beryl.Input;
using Beryl.Input.Devices;
using Beryl.Math;

namespace Beryl.Editor.Menus;

internal sealed class MenuButton : Button
{
	/// <summary> The name of the <see cref="Menu"/> this <see cref="MenuButton"/> opens. </summary>
	public string MenuName { get; }

	/// <summary> Whether the <see cref="Menu"/> is currently open. </summary>
	public bool IsMenuOpen => menu != null && menu.IsVisible;

	private static MenuButton? activeMenuButton;
	private readonly InputModule? input = ModuleManager.GetModule<InputModule>();

	private Menu? menu;
	private Widget? overlayRoot;
	private bool wasPrimaryDown;

	public MenuButton(string menuName)
	{
		MenuName = menuName;
		Text = GetDisplayText(menuName);
		Pressed += ToggleMenu;
	}

	/// <inheritdoc/>
	public override void Update()
	{
		bool isPrimaryDown = CursorProvider.IsPrimaryDown;
		bool wasDown = wasPrimaryDown;
		wasPrimaryDown = isPrimaryDown;

		bool wasMenuOpen = IsMenuOpen;
		base.Update();

		if (!IsMenuOpen || menu == null)
			return;

		UpdateMenuPosition();

		if (input?.PrimaryKeyboard?.IsKeyPressed(Keyboard.Key.Escape) == true)
		{
			CloseMenu();
			return;
		}

		if (!wasMenuOpen && isPrimaryDown)
			return;

		if (isPrimaryDown && !wasDown)
		{
			Vector2 cursor = CursorProvider.Position;
			if (!Bounds.Contains(cursor.X, cursor.Y) && !menu.Bounds.Contains(cursor.X, cursor.Y))
				CloseMenu();
		}
	}

	private void ToggleMenu()
	{
		if (IsMenuOpen)
			CloseMenu();
		else
			OpenMenu();
	}

	private void OpenMenu()
	{
		if (activeMenuButton != null && activeMenuButton != this)
			activeMenuButton.CloseMenu();

		menu ??= CreateMenu();
		if (menu == null)
			return;

		overlayRoot ??= GetOverlayRoot();
		if (menu.Parent != overlayRoot)
			overlayRoot.Children.Add(menu);

		UpdateMenuPosition();
		menu.IsVisible = true;
		activeMenuButton = this;
	}

	private Menu? CreateMenu()
	{
		Menu createdMenu = new(MenuName);
		if (createdMenu.Children.Count == 0)
			return null;

		createdMenu.IsVisible = false;
		createdMenu.ItemPressed += (_) => CloseMenu();
		return createdMenu;
	}

	private void CloseMenu()
	{
		if (menu != null)
			menu.IsVisible = false;

		if (activeMenuButton == this)
			activeMenuButton = null;
	}

	private Widget GetOverlayRoot()
	{
		Widget root = this;
		while (root.Parent != null)
			root = root.Parent;

		return root;
	}

	private void UpdateMenuPosition()
	{
		if (menu == null || overlayRoot == null)
			return;

		menu.Position = new Vector2(
			Bounds.Position.X - overlayRoot.Bounds.Position.X,
			Bounds.Position.Y + Bounds.Size.Y - overlayRoot.Bounds.Position.Y);
	}

	private static string GetDisplayText(string menuName)
	{
		string normalizedName = menuName.TrimEnd('/');
		int lastSlash = normalizedName.LastIndexOf('/');
		return lastSlash >= 0 ? normalizedName[(lastSlash + 1)..] : normalizedName;
	}
}
