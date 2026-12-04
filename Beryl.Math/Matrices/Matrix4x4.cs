// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

namespace Beryl.Math;

using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.Arm;
using System.Runtime.Intrinsics.X86;

/// <summary>
/// Represents a four-dimensional matrix.
/// </summary>
/// <remarks>
/// This type utilizes SIMD.
/// </remarks>
public struct Matrix4x4 : IEquatable<Matrix4x4>
{
	#region Components
	public float M11 { readonly get => row0[0]; set => row0 = Vector128.WithElement(row0, 0, value); }
	public float M12 { readonly get => row0[1]; set => row0 = Vector128.WithElement(row0, 1, value); }
	public float M13 { readonly get => row0[2]; set => row0 = Vector128.WithElement(row0, 2, value); }
	public float M14 { readonly get => row0[3]; set => row0 = Vector128.WithElement(row0, 3, value); }

	public float M21 { readonly get => row1[0]; set => row1 = Vector128.WithElement(row1, 0, value); }
	public float M22 { readonly get => row1[1]; set => row1 = Vector128.WithElement(row1, 1, value); }
	public float M23 { readonly get => row1[2]; set => row1 = Vector128.WithElement(row1, 2, value); }
	public float M24 { readonly get => row1[3]; set => row1 = Vector128.WithElement(row1, 3, value); }

	public float M31 { readonly get => row2[0]; set => row2 = Vector128.WithElement(row2, 0, value); }
	public float M32 { readonly get => row2[1]; set => row2 = Vector128.WithElement(row2, 1, value); }
	public float M33 { readonly get => row2[2]; set => row2 = Vector128.WithElement(row2, 2, value); }
	public float M34 { readonly get => row2[3]; set => row2 = Vector128.WithElement(row2, 3, value); }

	public float M41 { readonly get => row3[0]; set => row3 = Vector128.WithElement(row3, 0, value); }
	public float M42 { readonly get => row3[1]; set => row3 = Vector128.WithElement(row3, 1, value); }
	public float M43 { readonly get => row3[2]; set => row3 = Vector128.WithElement(row3, 2, value); }
	public float M44 { readonly get => row3[3]; set => row3 = Vector128.WithElement(row3, 3, value); }
	#endregion

	/// <summary> Returns whether this matrix is the identity matrix. </summary>
	public readonly bool IsIdentity => row0 == Vector128.Create(1f, 0f, 0f, 0f) && row1 == Vector128.Create(0f, 1f, 0f, 0f) && row2 == Vector128.Create(0f, 0f, 1f, 0f) && row3 == Vector128.Create(0f, 0f, 0f, 1f);

	private Vector128<float> row0;
	private Vector128<float> row1;
	private Vector128<float> row2;
	private Vector128<float> row3;

	/// <summary> Creates a new instance of <see cref="Matrix4x4"/> with the specified components. </summary>
	public Matrix4x4(
		float m11, float m12, float m13, float m14,
		float m21, float m22, float m23, float m24,
		float m31, float m32, float m33, float m34,
		float m41, float m42, float m43, float m44)
	{
		row0 = Vector128.Create(m11, m12, m13, m14);
		row1 = Vector128.Create(m21, m22, m23, m24);
		row2 = Vector128.Create(m31, m32, m33, m34);
		row3 = Vector128.Create(m41, m42, m43, m44);
	}

	/// <summary> Creates a new instance of <see cref="Matrix4x4"/> with the specified rows. </summary>
	private Matrix4x4(Vector128<float> row0, Vector128<float> row1, Vector128<float> row2, Vector128<float> row3)
	{
		this.row0 = row0;
		this.row1 = row1;
		this.row2 = row2;
		this.row3 = row3;
	}

	/// <summary> An identity matrix, this is comparable to <see cref="Vector3.One"/> but for matrices. </summary>
	public static Matrix4x4 Identity => new(1, 0, 0, 0,
											0, 1, 0, 0,
											0, 0, 1, 0,
											0, 0, 0, 1);

	#region Factory Methods

	/// <summary> Creates a transformation matrix from the specified components. </summary>
	public static Matrix4x4 CreateTRS(Vector3 pos, Quaternion rot, Vector3 scale)
	{
		Matrix4x4 r = CreateFromQuaternion(rot);
		return new Matrix4x4(r.row0 * scale.X, r.row1 * scale.Y, r.row2 * scale.Z, Vector128.Create(pos.X, pos.Y, pos.Z, 1f));
	}

	/// <summary> Creates a translation matrix from a <see cref="Vector3"/>. </summary>
	public static Matrix4x4 CreateTranslation(Vector3 pos) => new(
			1, 0, 0, 0,
			0, 1, 0, 0,
			0, 0, 1, 0,
			pos.X, pos.Y, pos.Z, 1
		);

	/// <summary> Creates a translation matrix from the specified components. </summary>
	public static Matrix4x4 CreateTranslation(float x, float y, float z) => new(
			1, 0, 0, 0,
			0, 1, 0, 0,
			0, 0, 1, 0,
			x, y, z, 1
		);

	/// <summary> Creates a scaling matrix from a <see cref="Vector3"/>. </summary>
	public static Matrix4x4 CreateScale(Vector3 scale) => new(
			scale.X, 0, 0, 0,
			0, scale.Y, 0, 0,
			0, 0, scale.Z, 0,
			0, 0, 0, 1
		);

	/// <summary> Creates a scaling matrix from the specified components. </summary>
	public static Matrix4x4 CreateScale(float x, float y, float z) => new(
			x, 0, 0, 0,
			0, y, 0, 0,
			0, 0, z, 0,
			0, 0, 0, 1
		);

	/// <summary> Creates a rotation matrix around the X axis. </summary>
	public static Matrix4x4 CreateRotationX(float r)
	{
		float c = Mathematics.Cos(r);
		float s = Mathematics.Sin(r);

		return new Matrix4x4(
			1, 0, 0, 0,
			0, c, s, 0,
			0, -s, c, 0,
			0, 0, 0, 1
		);
	}

	/// <summary> Creates a rotation matrix around the Y axis. </summary>
	public static Matrix4x4 CreateRotationY(float r)
	{
		float c = Mathematics.Cos(r);
		float s = Mathematics.Sin(r);

		return new Matrix4x4(
			c, 0, -s, 0,
			0, 1, 0, 0,
			s, 0, c, 0,
			0, 0, 0, 1
		);
	}

	/// <summary> Creates a rotation matrix around the Z axis. </summary>
	public static Matrix4x4 CreateRotationZ(float r)
	{
		float c = Mathematics.Cos(r);
		float s = Mathematics.Sin(r);

		return new Matrix4x4(
			c, s, 0, 0,
			-s, c, 0, 0,
			0, 0, 1, 0,
			0, 0, 0, 1
		);
	}

	/// <summary> Creates a rotation matrix from Euler angles (XYZ order). </summary>
	public static Matrix4x4 CreateFromEuler(Vector3 euler)
	{
		Matrix4x4 rx = CreateRotationX(euler.X);
		Matrix4x4 ry = CreateRotationY(euler.Y);
		Matrix4x4 rz = CreateRotationZ(euler.Z);
		return rx * ry * rz;
	}

	/// <summary> Creates a rotation matrix from a <see cref="Quaternion"/>. </summary>
	[MethodImpl(MethodImplOptions.AggressiveInlining)] // Try to keep things in register (SIMD)
	public static Matrix4x4 CreateFromQuaternion(Quaternion q)
	{
		float xx = q.X * q.X;
		float yy = q.Y * q.Y;
		float zz = q.Z * q.Z;
		float xy = q.X * q.Y;
		float xz = q.X * q.Z;
		float yz = q.Y * q.Z;
		float wx = q.W * q.X;
		float wy = q.W * q.Y;
		float wz = q.W * q.Z;

		return new Matrix4x4(
			1 - 2 * (yy + zz), 2 * (xy + wz), 2 * (xz - wy), 0,
			2 * (xy - wz), 1 - 2 * (xx + zz), 2 * (yz + wx), 0,
			2 * (xz + wy), 2 * (yz - wx), 1 - 2 * (xx + yy), 0,
			0, 0, 0, 1
		);
	}

	/// <summary> Creates a right-handed LookAt view matrix. </summary>
	public static Matrix4x4 LookAt(Vector3 eye, Vector3 target, Vector3 up)
	{
		var zAxis = Vector3.Normalize(target - eye); // Forward
		var xAxis = Vector3.Normalize(Vector3.Cross(up, zAxis)); // Right
		var yAxis = Vector3.Cross(zAxis, xAxis); // True up

		return new Matrix4x4(
			xAxis.X, yAxis.X, zAxis.X, 0,
			xAxis.Y, yAxis.Y, zAxis.Y, 0,
			xAxis.Z, yAxis.Z, zAxis.Z, 0,
			-Vector3.Dot(xAxis, eye),
			-Vector3.Dot(yAxis, eye),
			-Vector3.Dot(zAxis, eye),
			1
		);
	}

	#endregion

	#region Operations

	/// <summary> Returns the transposed version of this matrix. </summary>
	public readonly Matrix4x4 Transpose()
	{
		if (Sse.IsSupported)
		{
			var t0 = Sse.UnpackLow(row0, row1);
			var t1 = Sse.UnpackLow(row2, row3);
			var t2 = Sse.UnpackHigh(row0, row1);
			var t3 = Sse.UnpackHigh(row2, row3);

			return new Matrix4x4(Sse.MoveLowToHigh(t0, t1), Sse.MoveHighToLow(t1, t0), Sse.MoveLowToHigh(t2, t3), Sse.MoveHighToLow(t3, t2));
		}

		return new Matrix4x4(Vector128.Create(row0[0], row1[0], row2[0], row3[0]), Vector128.Create(row0[1], row1[1], row2[1], row3[1]), Vector128.Create(row0[2], row1[2], row2[2], row3[2]), Vector128.Create(row0[3], row1[3], row2[3], row3[3]));
	}

	/// <summary> Returns the determinant of this matrix. </summary>
	public readonly float Determinant()
	{
		float m11 = row0[0], m12 = row0[1], m13 = row0[2], m14 = row0[3];
		float m21 = row1[0], m22 = row1[1], m23 = row1[2], m24 = row1[3];
		float m31 = row2[0], m32 = row2[1], m33 = row2[2], m34 = row2[3];
		float m41 = row3[0], m42 = row3[1], m43 = row3[2], m44 = row3[3];

		float a = m11 * (m22 * (m33 * m44 - m34 * m43) - m23 * (m32 * m44 - m34 * m42) + m24 * (m32 * m43 - m33 * m42));
		float b = m12 * (m21 * (m33 * m44 - m34 * m43) - m23 * (m31 * m44 - m34 * m41) + m24 * (m31 * m43 - m33 * m41));
		float c = m13 * (m21 * (m32 * m44 - m34 * m42) - m22 * (m31 * m44 - m34 * m41) + m24 * (m31 * m42 - m32 * m41));
		float d = m14 * (m21 * (m32 * m43 - m33 * m42) - m22 * (m31 * m43 - m33 * m41) + m23 * (m31 * m42 - m32 * m41));
		return a - b + c - d;
	}

	/// <summary> Returns the inverse of this matrix if invertible, otherwise the identity matrix. </summary>
	public readonly Matrix4x4 Invert()
	{
		if (!System.Numerics.Matrix4x4.Invert((System.Numerics.Matrix4x4)this, out var inv))
			return Identity;

		return (Matrix4x4)inv;
	}

	/// <summary> Transforms a <see cref="Vector3"/> by this matrix. </summary>
	public readonly Vector3 Transform(Vector3 v)
	{
		var r = TransformRow(Vector128.Create(v.X, v.Y, v.Z, 1f), this);
		return new Vector3(r[0], r[1], r[2]);
	}

	/// <inheritdoc/>
	public override readonly bool Equals([NotNullWhen(true)] object? obj) => obj is Matrix4x4 other && Equals(other);

	/// <inheritdoc/>
	public readonly bool Equals(Matrix4x4 other) => row0 == other.row0 && row1 == other.row1 && row2 == other.row2 && row3 == other.row3;

	/// <inheritdoc/>
	public override readonly int GetHashCode() => HashCode.Combine(row0, row1, row2, row3);

	#endregion

	#region Operators

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static Vector128<float> MulAdd(Vector128<float> a, Vector128<float> b, Vector128<float> c)
	{
		if (Fma.IsSupported)
			return Fma.MultiplyAdd(a, b, c);

		if (AdvSimd.IsSupported)
			return AdvSimd.FusedMultiplyAdd(c, a, b);

		return a * b + c;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static Vector128<float> TransformRow(Vector128<float> r, in Matrix4x4 m)
	{
		var x = Vector128.Shuffle(r, Vector128.Create(0, 0, 0, 0));
		var y = Vector128.Shuffle(r, Vector128.Create(1, 1, 1, 1));
		var z = Vector128.Shuffle(r, Vector128.Create(2, 2, 2, 2));
		var w = Vector128.Shuffle(r, Vector128.Create(3, 3, 3, 3));

		var acc = x * m.row0;
		acc = MulAdd(y, m.row1, acc);
		acc = MulAdd(z, m.row2, acc);
		return MulAdd(w, m.row3, acc);
	}

	public static Matrix4x4 operator *(in Matrix4x4 a, in Matrix4x4 b) => new(TransformRow(a.row0, b), TransformRow(a.row1, b), TransformRow(a.row2, b), TransformRow(a.row3, b));

	#endregion

	#region Casts

	public static explicit operator System.Numerics.Matrix4x4(in Matrix4x4 m) => Unsafe.As<Matrix4x4, System.Numerics.Matrix4x4>(ref Unsafe.AsRef(in m));
	public static explicit operator Matrix4x4(in System.Numerics.Matrix4x4 m) => Unsafe.As<System.Numerics.Matrix4x4, Matrix4x4>(ref Unsafe.AsRef(in m));

	#endregion
}
