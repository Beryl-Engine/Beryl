// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

namespace Beryl.Editor.Menus;

[AttributeUsage(AttributeTargets.Method)]
public class MenuButtonAttribute : Attribute
{
	public string MenuPath { get; }

	public MenuButtonAttribute(string menuPath) => MenuPath = menuPath;
}
