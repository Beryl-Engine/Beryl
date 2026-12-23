// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using System.Reflection;

using Beryl.Common.Utility;

namespace Beryl.Common.Resources.DefaultProvider;

/// <summary>
/// Base class for handling of resource loading.
/// </summary>
public abstract class ResourceLoader<T> where T : class
{
	/// <summary> Loads a resource from the given byte data. </summary>
	/// <param name="data"> The byte data. </param>
	/// <param name="name"> The name of the resource or<see langword="null"/> if not applicable. </param>
	/// <returns> The loaded resource or <see langword="null"/> if invalid. </returns>
	public abstract T? LoadResource(byte[] data, string? name = null);

	/// <summary> Gets an instance of the resource loader this type. </summary>
	/// <returns> The resource loader for the specified type or <see langword="null"/> if not found. </returns>
	public static ResourceLoader<T>? GetResourceLoader()
	{
		Type? loaderType = GetResourceLoaderType();
		if (loaderType == null)
		{
			BerylConsole.Warning($"No resource loader found for type '{typeof(T).Name}'.");
			return null;
		}

		return (ResourceLoader<T>)Activator.CreateInstance(loaderType)!;
	}

	/// <summary> Gets the <see cref="ResourceLoaderAttribute"/> for this resource type. </summary>
	/// <returns> The <see cref="ResourceLoaderAttribute"/> instance, or <see langword="null"/> if no resource loader is found. </returns>
	public static ResourceLoaderAttribute? GetResourceAttribute() => GetResourceLoaderType()?.GetCustomAttribute<ResourceLoaderAttribute>(inherit: false);

	private static Type? GetResourceLoaderType() => AppDomain.CurrentDomain.GetAssemblies()
		.SelectMany(a => a.GetTypes())
		.FirstOrDefault(t =>
			!t.IsAbstract &&
			typeof(ResourceLoader<T>).IsAssignableFrom(t) &&
			t.GetCustomAttribute<ResourceLoaderAttribute>(inherit: false) != null);
}

/// <summary>
/// Marks a class as a resource loader.
/// </summary>
[AttributeUsage(AttributeTargets.Class)]
public class ResourceLoaderAttribute(params string[] extensions) : Attribute
{
	/// <summary> The file extensions supported by this loader. </summary>
	public string[] Extensions { get; } = extensions;

	/// <summary> The icon filename used for assets loaded by this loader. </summary>
	public string Icon { get; set; } = string.Empty;
}
