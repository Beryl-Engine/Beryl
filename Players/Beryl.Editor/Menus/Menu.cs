// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using System.Reflection;

using Beryl.Assemblies;
using Beryl.Common;
using Beryl.GUI.Layouts;
using Beryl.GUI.Widgets;
using Beryl.Input;
using Beryl.Input.Devices;
using Beryl.Math;

namespace Beryl.Editor.Menus;

internal sealed class Menu : Widget
{
	/// <summary> The name of this <see cref="Menu"/>. </summary>
	public string MenuName { get; }

	/// <summary> Whether this <see cref="Menu"/> is currently open. </summary>
	public bool IsOpen => IsVisible && Parent != null;

	/// <summary> Called when any button in this <see cref="Menu"/> is pressed. </summary>
	public event Action<Button>? ItemPressed;

	private static Menu? activeMenu;

	private readonly InputModule? input = ModuleManager.GetModule<InputModule>();
	private readonly Dictionary<string, Menu> submenus = new(StringComparer.Ordinal);

	private Widget? overlayRoot;
	private Menu? parentMenu;
	private Menu? openSubmenu;
	private bool wasPrimaryDown;

	public Menu(string menuName)
	{
		MenuName = menuName;
		Name = "menu";
		Layout = new ListLayout(ListLayout.ListDirection.Vertical, 2f) { HorizontalAlignment = ListLayout.AxisAlignment.Stretch };

		string normalizedMenuPath = MenuName.TrimEnd('/');
		List<MenuEntry> entries = new();
		Dictionary<string, MenuEntry> entryLookup = new(StringComparer.Ordinal);

		foreach (var assembly in Reflection.GameAssemblies)
		{
			foreach (Type type in assembly.Types)
			{
				foreach (MethodInfo method in type.GetMethods(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic))
				{
					var attribute = method.GetCustomAttribute<MenuButtonAttribute>();
					if (attribute == null)
						continue;

					if (method.GetParameters().Length != 0 || method.ReturnType != typeof(void))
						continue;

					if (!TryGetRelativePath(normalizedMenuPath, attribute.MenuPath, out string relativePath))
						continue;

					string[] segments = relativePath.Split('/', StringSplitOptions.RemoveEmptyEntries);
					if (segments.Length == 0)
						continue;

					string label = segments[0];
					bool hasSubmenu = segments.Length > 1;
					string entryPath = $"{normalizedMenuPath}/{label}";
					Action? action = hasSubmenu ? null : (Action)method.CreateDelegate(typeof(Action));

					if (!entryLookup.TryGetValue(label, out MenuEntry? entry))
					{
						entry = new MenuEntry(label, entryPath, hasSubmenu);
						entryLookup[label] = entry;
						entries.Add(entry);
					}

					if (action != null)
						entry.Action = action;

					entry.HasSubmenu |= hasSubmenu;
				}
			}
		}

		foreach (MenuEntry entry in entries)
		{
			Button button = new(entry.Label)
			{
				HorizontalSizePolicy = SizePolicy.Expanding
			};

			if (entry.HasSubmenu)
			{
				button.Hovered += () => ShowSubmenu(entry.Path, button);
				button.Pressed += () => ShowSubmenu(entry.Path, button);
			}
			else if (entry.Action != null)
			{
				Action action = entry.Action;
				button.Hovered += CloseSubmenu;
				button.Pressed += () =>
				{
					ItemPressed?.Invoke(button);
					CloseChain();
					action();
				};
			}
			else
			{
				continue;
			}

			Children.Add(button);
		}
	}

	/// <summary> Opens this <see cref="Menu"/> at an absolute position, hosted on the root of <paramref name="source"/>. </summary>
	public void Open(Widget source, Vector2 position)
	{
		if (activeMenu != null && activeMenu != this)
			activeMenu.Close();

		OpenCore(source, position);
		activeMenu = this;
	}

	/// <summary> Moves this <see cref="Menu"/> so its top-left is at the given absolute position. </summary>
	public void MoveTo(Vector2 position)
	{
		if (overlayRoot == null)
			return;

		Position = new Vector2(position.X - overlayRoot.Bounds.Position.X, position.Y - overlayRoot.Bounds.Position.Y);
	}

	/// <summary> Closes this <see cref="Menu"/> and any of its open submenus. </summary>
	public void Close()
	{
		if (openSubmenu != null)
		{
			Menu submenu = openSubmenu;
			openSubmenu = null;
			submenu.Close();
		}

		IsVisible = false;

		if (parentMenu?.openSubmenu == this)
			parentMenu.openSubmenu = null;

		if (activeMenu == this)
			activeMenu = null;
	}

	/// <inheritdoc/>
	public override void Update()
	{
		base.Update();

		bool isPrimaryDown = CursorProvider.IsPrimaryDown;
		bool wasDown = wasPrimaryDown;
		wasPrimaryDown = isPrimaryDown;

		if (input?.PrimaryKeyboard?.IsKeyPressed(Keyboard.Key.Escape) == true)
		{
			if (openSubmenu != null)
				CloseSubmenu();
			else
				Close();

			return;
		}

		if (parentMenu == null && isPrimaryDown && !wasDown)
		{
			Vector2 cursor = CursorProvider.Position;
			if (!ContainsCursor(cursor))
				Close();
		}
	}

	private void OpenCore(Widget source, Vector2 position)
	{
		overlayRoot = source;
		while (overlayRoot.Parent != null)
			overlayRoot = overlayRoot.Parent;

		if (Parent != overlayRoot)
			overlayRoot.Children.Add(this);

		MoveTo(position);
		wasPrimaryDown = CursorProvider.IsPrimaryDown;
		IsVisible = true;
	}

	private void OpenSubmenu(Menu parent, Widget source, Vector2 position)
	{
		if (parent.openSubmenu != null && parent.openSubmenu != this)
			parent.openSubmenu.Close();

		parentMenu = parent;
		parent.openSubmenu = this;
		OpenCore(source, position);
	}

	private void ShowSubmenu(string submenuPath, Button button)
	{
		if (openSubmenu != null && openSubmenu.MenuName == submenuPath)
		{
			if (!openSubmenu.IsOpen)
				openSubmenu.OpenSubmenu(this, button, GetSubmenuPosition(button));

			return;
		}

		CloseSubmenu();

		if (!submenus.TryGetValue(submenuPath, out Menu? submenu))
		{
			submenu = new Menu(submenuPath);
			if (submenu.Children.Count == 0)
				return;

			submenu.IsVisible = false;
			submenus[submenuPath] = submenu;
		}

		openSubmenu = submenu;
		submenu.OpenSubmenu(this, button, GetSubmenuPosition(button));
	}

	private void CloseSubmenu()
	{
		if (openSubmenu == null)
			return;

		Menu submenu = openSubmenu;
		openSubmenu = null;
		submenu.Close();
	}

	private void CloseChain()
	{
		Menu root = this;
		while (root.parentMenu != null)
			root = root.parentMenu;

		root.Close();
	}

	private bool ContainsCursor(Vector2 cursor)
	{
		if (Bounds.Contains(cursor.X, cursor.Y))
			return true;

		return openSubmenu != null && openSubmenu.IsOpen && openSubmenu.ContainsCursor(cursor);
	}

	private static Vector2 GetSubmenuPosition(Button button) => new(button.Bounds.Position.X + button.Bounds.Size.X, button.Bounds.Position.Y);

	private static bool TryGetRelativePath(string menuName, string buttonPath, out string relativePath)
	{
		string normalizedButtonPath = buttonPath.TrimEnd('/');

		if (normalizedButtonPath == menuName)
		{
			int lastSlash = normalizedButtonPath.LastIndexOf('/');
			relativePath = normalizedButtonPath[(lastSlash + 1)..];
			return relativePath.Length > 0;
		}

		string prefix = menuName.Length == 0 ? string.Empty : menuName + "/";
		if (normalizedButtonPath.StartsWith(prefix, StringComparison.Ordinal) && normalizedButtonPath.Length > prefix.Length)
		{
			relativePath = normalizedButtonPath[prefix.Length..];
			return true;
		}

		relativePath = string.Empty;
		return false;
	}

	private sealed class MenuEntry(string label, string path, bool hasSubmenu)
	{
		public string Label { get; } = label;
		public string Path { get; } = path;
		public bool HasSubmenu { get; set; } = hasSubmenu;
		public Action? Action { get; set; }
	}
}
