// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

namespace Beryl.Common.Resources;

/// <summary>
/// Information about a file provided by an <see cref="IResourceProvider"/>.
/// </summary>
public readonly record struct FileInfo
{
	private readonly Func<CancellationToken, Task<Stream>> openRead;

	public FileInfo(string name, string path, Func<CancellationToken, Task<Stream>> openRead)
	{
		Name = name;
		Path = path;
		this.openRead = openRead;
	}

	/// <summary> Name of this <see cref="FileInfo"/> including any extensions. </summary>
	public string Name { get; }

	/// <summary> Path of this <see cref="FileInfo"/> excluding <see cref="Name"/>. </summary>
	/// <remarks> As this may be a virtual file, this should not be treated as a disk path. </remarks>
	public string Path { get; }

	/// <summary> Opens a readable stream for this file. </summary>
	/// <param name="cancellationToken"> A token to cancel the operation. </param>
	/// <returns> A stream containing the file contents. </returns>
	public Task<Stream> OpenReadAsync(CancellationToken cancellationToken = default) => (openRead ?? throw new InvalidOperationException("This FileInfo was not initialized with a file source."))(cancellationToken);
}

/// <summary>
/// A Provider for game resources/assets.
/// </summary>
public interface IResourceProvider
{
	/// <summary> Gets a file from its path. </summary>
	/// <returns> The file or null if it does not exist. </returns>
	FileInfo? GetFile(string path);

	/// <summary> Gets all files directly within a directory. </summary>
	/// <param name="path"> The path of the directory. </param>
	/// <returns> The files in the directory, or an empty collection if it does not exist. </returns>
	IEnumerable<FileInfo> GetFilesInDirectory(string path);

	/// <summary> Gets a resource from its path. </summary>
	/// <returns> The resource or null if invalid. </returns>
	T? GetResource<T>(string path) where T : Resource;
}
