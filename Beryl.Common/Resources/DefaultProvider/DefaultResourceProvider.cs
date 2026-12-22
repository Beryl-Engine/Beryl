// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.Common.Utility;

namespace Beryl.Common.Resources.DefaultProvider;

internal sealed class DefaultResourceProvider : IResourceProvider
{
	/// <inheritdoc/>
	public FileInfo? GetFile(string path)
	{
		if (!File.Exists(path))
		{
			BerylConsole.Warning($"Requested file '{path}' does not exist.");
			return null;
		}

		string name = Path.GetFileName(path);
		string localPath = path[..^name.Length];

		return new FileInfo(name, localPath, cancellationToken =>
		{
			cancellationToken.ThrowIfCancellationRequested();
			return Task.FromResult<Stream>(new FileStream(path, new FileStreamOptions
			{
				Mode = FileMode.Open,
				Access = FileAccess.Read,
				Share = FileShare.Read,
				Options = FileOptions.Asynchronous
			}));
		});
	}

	/// <inheritdoc/>
	public IEnumerable<FileInfo> GetFilesInDirectory(string path)
	{
		if (!Directory.Exists(path))
		{
			BerylConsole.Warning($"Requested directory '{path}' does not exist.");
			return [];
		}

		return Directory.EnumerateFiles(path).Select(GetFile).OfType<FileInfo>();
	}

	/// <inheritdoc/>
	public T? GetResource<T>(string path) where T : Resource
	{
		if (!File.Exists(path))
		{
			BerylConsole.Warning($"Requested resource '{path}' does not exist.");
			return null;
		}

		byte[] data = File.ReadAllBytes(path);
		return ResourceLoader<T>.GetResourceLoader()?.LoadResource(data, Path.GetFileNameWithoutExtension(path));
	}
}
