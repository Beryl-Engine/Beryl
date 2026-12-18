// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.GUI.Widgets;

namespace Beryl.Editor.Inspectors;

public abstract class Inspector<T>
{
	public abstract Widget BuildInspector(T value, Action<T> setter);
}
