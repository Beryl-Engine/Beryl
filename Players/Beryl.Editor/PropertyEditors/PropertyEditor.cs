// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.GUI.Widgets;

namespace Beryl.Editor.PropertyEditors;

public abstract class PropertyEditor<T>
{
	public abstract Widget BuildPropertyEditor(T value, Action<T> setter);
}
