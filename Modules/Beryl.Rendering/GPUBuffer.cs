// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.Common;
using Beryl.Common.Utility;
using Beryl.Math;
using Beryl.RHI.Resources;
using Beryl.Rendering.Resources;
using Beryl.RHI;
using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace Beryl.Rendering;

/// <summary>
/// Buffer that assembles data in a format readable by an <see cref="IGraphicsDevice"/>.
/// </summary>
public sealed class GPUBuffer
{
	public enum AlignmentFormat : byte
	{
		/// <summary> Rigid layout with strict 16-byte alignment and padding. </summary>
		std140,

		/// <summary> Tightly packed layout using natural data type sizes. </summary>
		std430,
	}

	/// <summary> The initial size of the internal buffer. </summary>
	public const int DEFAULT_SIZE = 256;

	/// <summary> Padded data of the buffer. </summary>
	public ReadOnlySpan<byte> Data
	{
		get
		{
			int globalAlignment = Alignment == AlignmentFormat.std140 ? 16 : 4;
			int paddedSize = Align(offset, globalAlignment);

			if (paddedSize > offset)
			{
				EnsureCapacity(paddedSize);
				data.AsSpan(offset, paddedSize - offset).Clear();
			}

			return data.AsSpan(0, paddedSize);
		}
	}

	/// <summary> The <see cref="AlignmentFormat"/> used to construct <see cref="Data"/>. </summary>
	/// <remarks> This should be set before adding data to the buffer. </remarks>
	public AlignmentFormat Alignment { get; set; }

	private byte[] data = new byte[DEFAULT_SIZE];
	private int offset = 0;

	// Keep each defaults resource ID stable whilst its shader parameter is active
	private static readonly ConditionalWeakTable<ShaderParameter, Texture> defaultTextures = new();

	/// <summary> Adds the parameters of a <see cref="Material"/> to the buffer. </summary>
	public void AddMaterialParameters(Material mat)
	{
		ReadOnlySpan<ShaderParameter> paramSpan = mat.Shader.MaterialParameters.AsSpan();

		foreach (ref readonly var param in paramSpan)
		{
			object? value = mat.TryGetProperty(param.Name, out object? property) ? property : param.DefaultValue;
			switch (param.Type, value)
			{
				case (ShaderParameter.ParamType.Float, ShaderValue.Float f):
					AddFloat(f.Value);
					break;

				case (ShaderParameter.ParamType.Int, ShaderValue.Int i):
					AddInt(i.Value);
					break;

				case (ShaderParameter.ParamType.Vector, ShaderValue.Vector v):
					AddSpan(v.Value, v.Value.Length > 2 ? 16 : 8); // Dumb
					break;

				case (ShaderParameter.ParamType.SampledTexture2D, _):
					// Textures and samplers are descriptors
					break;

				case (_, null):
					BerylConsole.Warning($"Parameter has no default value: {param.Name} ({param.Type})");
					break;

				default:
					BerylConsole.Warning($"Unsupported GPUBuffer solver for parameter: {param.Name} ({param.Type})");
					break;
			}
		}
	}

	internal static Texture GetTexture(Material? material, ShaderParameter parameter)
	{
		if (material != null && material.TryGetProperty(parameter.Name, out object? value))
			return value as Texture ?? throw new InvalidCastException($"Parameter '{parameter.Name}' must be a Texture.");

		return GetDefaultTexture(parameter);
	}

	internal static Texture GetDefaultTexture(ShaderParameter parameter) => defaultTextures.GetValue(parameter, static parameter =>
	{
		if (parameter.DefaultValue is ShaderValue.SampledTexture2D { Path: { } path })
			return Application.ResourceProvider.GetResource<Texture>(path) ?? Texture.White;

		return Texture.White;
	});

	public void AddInt(int value) => AddPrimitive(value, 4);

	public void AddFloat(float value) => AddPrimitive(value, 4);


	public void AddFloat2(float x, float y) => AddSpan(stackalloc float[] { x, y }, 8);
	public void AddFloat3(float x, float y, float z) => AddSpan(stackalloc float[] { x, y, z }, 12);
	public void AddFloat4(float x, float y, float z, float w) => AddSpan(stackalloc float[] { x, y, z, w }, 16);

	public void AddMatrix4x4(Matrix4x4 m)
	{
		AddFloat4(m.M11, m.M12, m.M13, m.M14);
		AddFloat4(m.M21, m.M22, m.M23, m.M24);
		AddFloat4(m.M31, m.M32, m.M33, m.M34);
		AddFloat4(m.M41, m.M42, m.M43, m.M44);
	}

	/// <summary> Writes an <see langword="unmanaged"/> value to the buffer with the given size and alignment. </summary>
	public void AddPrimitive<T>(T value, int baseAlign) where T : unmanaged
	{
		int size = Unsafe.SizeOf<T>(); // Much faster than Marshal.SizeOf

		EnsurePacking(size, baseAlign);
		EnsureCapacity(offset + size);
		MemoryMarshal.Write(data.AsSpan(offset, size), in value);
		offset += size;
	}

	/// <summary> Writes a <see cref="ReadOnlySpan{T}"/> of <see langword="unmanaged"/> values to the buffer with the given size and alignment. </summary>
	public void AddSpan<T>(ReadOnlySpan<T> values, int baseAlign = 0) where T : unmanaged
	{
		int typeSize = Unsafe.SizeOf<T>();// Much faster than Marshal.SizeOf
		int size = values.Length * typeSize;

		if (baseAlign <= 0)
			baseAlign = typeSize;

		EnsurePacking(size, baseAlign);
		EnsureCapacity(offset + size);
		MemoryMarshal.Cast<T, byte>(values).CopyTo(data.AsSpan(offset));
		offset += size;
	}

	/// <summary> Resets the buffer to it's default state. </summary>
	public void Reset()
	{
		offset = 0;
		Alignment = default;
	}

	private void EnsurePacking(int size, int baseAlign)
	{
		int aligned = Align(offset, baseAlign);

		if (Alignment == AlignmentFormat.std140 && (aligned % 16) + size > 16)
			aligned = Align(aligned, 16);

		EnsureCapacity(aligned);
		data.AsSpan(offset, aligned - offset).Clear();
		offset = aligned;
	}

	private void EnsureCapacity(int required)
	{
		if (required <= data.Length)
			return;

		int newSize = data.Length;
		while (newSize < required)
			newSize *= 2;

		Array.Resize(ref data, newSize);
	}

	private static int Align(int offset, int alignment) => (offset + alignment - 1) / alignment * alignment;
}
