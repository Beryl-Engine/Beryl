// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.Common.Resources;
using Beryl.GUI.Widgets;

namespace Beryl.Editor.ResourceEditors;

public abstract class ResourceEditor<T> where T : Resource
{
	public abstract Widget BuildResourceEditor(T resource);
}
