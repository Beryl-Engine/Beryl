// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.Common;
using Beryl.Rendering.Resources;

namespace Beryl.Editor;

/// <summary>
/// <see cref="Texture"/> icons built into the Editor.
/// </summary>
public static class Icons
{
	public static Texture Get(string name) => Application.ResourceProvider.GetResource<Texture>($"Assets/Editor/Icons/{name}") ?? Texture.White;

	public static Texture Magnify { get; } = Get("magnify.png");
	public static Texture Landscape { get; } = Get("landscape.png");
	public static Texture Flowchart { get; } = Get("flowchart.png");
	public static Texture Stacks { get; } = Get("stacks.png");
	public static Texture FolderData { get; } = Get("folderdata.png");
	public static Texture Cube { get; } = Get("cube.png");

	#region Large
	public static Texture FileLarge { get; } = Get("file_large.png");
	#endregion

	public static Texture WindowMinimize { get; } = Get("minimize.png");
	public static Texture WindowMaximize { get; } = Get("maximize.png");
	public static Texture WindowClose { get; } = Get("close.png");
}
