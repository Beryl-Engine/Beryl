// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using System.Runtime.InteropServices;

namespace Beryl.Rendering.Resources;

/// <summary>
/// The result of a GPU buffer readback.
/// </summary>
/// <typeparam name="T"> The type the buffer data is viewed as. </typeparam>
public class BufferReadback<T> where T : unmanaged
{
	/// <summary> Whether the readback has finished. </summary>
	public bool IsComplete => readTask.IsCompletedSuccessfully;

	/// <summary> Whether the readback failed. </summary>
	public bool Failed => readTask.IsFaulted;

	/// <summary> The buffer data, or an empty span if the readback is not complete. </summary>
	public ReadOnlySpan<T> Data => IsComplete ? MemoryMarshal.Cast<byte, T>(readTask.Result) : default;

	/// <summary> Called when the readback is completed. </summary>
	public event Action? Completed;

	private readonly Task<byte[]> readTask;

	internal BufferReadback(Task<byte[]> readTask)
	{
		this.readTask = readTask;
		readTask.ContinueWith(task => Completed?.Invoke());
	}
}
