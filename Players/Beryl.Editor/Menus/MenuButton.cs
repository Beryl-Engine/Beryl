// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.GUI.Widgets;
using Beryl.Math;

namespace Beryl.Editor.Menus;

internal sealed class MenuButton : Button
{
	/// <summary> The name of the <see cref="Menu"/> this <see cref="MenuButton"/> opens. </summary>
	public string MenuName { get; }

	/// <summary> Whether the <see cref="Menu"/> is currently open. </summary>
	public bool IsMenuOpen => menu?.IsOpen == true;

	private Menu? menu;

	public MenuButton(string menuName)
	{
		MenuName = menuName;
		Text = GetDisplayText(menuName);
		Pressed += ToggleMenu;
	}

	/// <inheritdoc/>
	public override void Update()
	{
		base.Update();

		if (!IsMenuOpen || menu == null)
			return;

		menu.MoveTo(new Vector2(Bounds.Position.X, Bounds.Position.Y + Bounds.Size.Y));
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
		menu ??= CreateMenu();
		if (menu == null)
			return;

		menu.Open(this, new Vector2(Bounds.Position.X, Bounds.Position.Y + Bounds.Size.Y));
	}

	private Menu? CreateMenu()
	{
		Menu createdMenu = new(MenuName);
		if (createdMenu.Children.Count == 0)
			return null;

		createdMenu.IsVisible = false;
		return createdMenu;
	}

	private void CloseMenu() => menu?.Close();

	private static string GetDisplayText(string menuName)
	{
		string normalizedName = menuName.TrimEnd('/');
		int lastSlash = normalizedName.LastIndexOf('/');
		return lastSlash >= 0 ? normalizedName[(lastSlash + 1)..] : normalizedName;
	}
}
