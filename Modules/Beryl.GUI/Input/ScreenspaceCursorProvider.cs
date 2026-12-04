// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.Common;
using Beryl.Input;
using Beryl.Math;

namespace Beryl.GUI.Input;

internal sealed class ScreenspaceCursorProvider : ICursorProvider
{
	private readonly InputModule? input;

	public ScreenspaceCursorProvider()
	{
		input = ModuleManager.GetModule<InputModule>();
	}

	/// <inheritdoc/>
	public Vector2 Position => input?.PrimaryMouse?.MousePosition ?? Vector2.Zero;

	/// <inheritdoc/>
	public bool IsPrimaryDown => input?.PrimaryMouse?.IsButtonDown(Beryl.Input.Devices.Mouse.Button.Left) ?? false;
}
