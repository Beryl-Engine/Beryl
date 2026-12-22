// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.Common.Utility;

namespace Beryl.Editor.Menus;

internal static class FileToolbar
{
	[MenuButton("File/Test")]
	public static void Test() => BerylConsole.Log("Hello, World!");
}
