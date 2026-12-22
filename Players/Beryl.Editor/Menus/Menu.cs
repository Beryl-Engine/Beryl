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

	private Widget? overlayRoot;
	private bool wasPrimaryDown;

	public Menu(string menuName)
	{
		MenuName = menuName;
		Name = "menu";
		Layout = new ListLayout(ListLayout.ListDirection.Vertical, 2f) { HorizontalAlignment = ListLayout.AxisAlignment.Stretch };

		string normalizedMenuPath = MenuName.TrimEnd('/');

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

					if (!TryGetButtonLabel(normalizedMenuPath, attribute.MenuPath, out string label))
						continue;

					Button button = new(label)
					{
						HorizontalSizePolicy = SizePolicy.Expanding
					};

					Action action = (Action)method.CreateDelegate(typeof(Action));
					button.Pressed += () =>
					{
						ItemPressed?.Invoke(button);
						Close();
						action();
					};

					Children.Add(button);
				}
			}
		}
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
			Close();
			return;
		}

		if (isPrimaryDown && !wasDown)
		{
			Vector2 cursor = CursorProvider.Position;
			if (!Bounds.Contains(cursor.X, cursor.Y))
				Close();
		}
	}

	/// <summary> Opens this <see cref="Menu"/> at an absolute position. </summary>
	public void Open(Widget source, Vector2 position)
	{
		if (activeMenu != null && activeMenu != this)
			activeMenu.Close();

		overlayRoot = source;
		while (overlayRoot.Parent != null)
			overlayRoot = overlayRoot.Parent;

		if (Parent != overlayRoot)
			overlayRoot.Children.Add(this);

		MoveTo(position);
		wasPrimaryDown = CursorProvider.IsPrimaryDown;
		IsVisible = true;
		activeMenu = this;
	}

	/// <summary> Moves this <see cref="Menu"/> so its top-left is at the given absolute position. </summary>
	public void MoveTo(Vector2 position)
	{
		if (overlayRoot == null)
			return;

		Position = new Vector2(position.X - overlayRoot.Bounds.Position.X, position.Y - overlayRoot.Bounds.Position.Y);
	}

	/// <summary> Closes this <see cref="Menu"/>. </summary>
	public void Close()
	{
		IsVisible = false;

		if (activeMenu == this)
			activeMenu = null;
	}

	private static bool TryGetButtonLabel(string menuName, string buttonPath, out string label)
	{
		string normalizedButtonPath = buttonPath.TrimEnd('/');

		if (normalizedButtonPath == menuName)
		{
			int lastSlash = normalizedButtonPath.LastIndexOf('/');
			label = normalizedButtonPath[(lastSlash + 1)..];
			return true;
		}

		string prefix = menuName + "/";
		if (normalizedButtonPath.StartsWith(prefix, StringComparison.Ordinal))
		{
			label = normalizedButtonPath[prefix.Length..];
			return true;
		}

		label = string.Empty;
		return false;
	}
}
