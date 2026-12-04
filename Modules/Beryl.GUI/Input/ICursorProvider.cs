// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.Math;

namespace Beryl.GUI.Input;

public interface ICursorProvider
{
	/// <summary> Current position of the cursor. </summary>
	Vector2 Position { get; }

	/// <summary> Is this cursor's primary button currently down? </summary>
	bool IsPrimaryDown { get; }
}
