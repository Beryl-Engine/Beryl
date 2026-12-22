// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using System.Reflection;
using Beryl.Assemblies;
using Beryl.GUI.Layouts;
using Beryl.GUI.Widgets;

namespace Beryl.Editor.Menus;

internal sealed class Menu : Widget
{
	public string MenuName { get; }
	public event Action<Button>? ItemPressed;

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
						action();
					};

					Children.Add(button);
				}
			}
		}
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
