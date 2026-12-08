// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.Math;

namespace Beryl.GUI.Layouts;

/// <summary>
/// The minimum, preferred and maximum size requested by a <see cref="Widgets.Widget"/> during measurement.
/// </summary>
public readonly record struct SizeRequest(Vector2 Minimum, Vector2 Preferred, Vector2 Maximum)
{
	/// <summary> A size that is unbounded. </summary>
	public static Vector2 Infinite => new(float.PositiveInfinity, float.PositiveInfinity);

	/// <summary> A request with no minimum, no preferred size and an unbounded maximum. </summary>
	public static SizeRequest Empty => new(Vector2.Zero, Vector2.Zero, Infinite);

	public static SizeRequest FromPreferred(Vector2 preferred) => new(Vector2.Zero, preferred, Infinite);
	public static SizeRequest FromContent(Vector2 size) => new(size, size, Infinite);
	public static SizeRequest Combine(SizeRequest a, SizeRequest b) => new(Vector2.Max(a.Minimum, b.Minimum), Vector2.Max(a.Preferred, b.Preferred), Vector2.Min(a.Maximum, b.Maximum));
	public static SizeRequest Union(SizeRequest a, SizeRequest b) => new(Vector2.Max(a.Minimum, b.Minimum), Vector2.Max(a.Preferred, b.Preferred), Vector2.Max(a.Maximum, b.Maximum));

	/// <summary> Returns <see langword="true"/> when the policy should receive additional space. </summary>
	public static bool Expands(SizePolicy policy) => policy is SizePolicy.Expanding or SizePolicy.MinimumExpanding or SizePolicy.Ignored;

	/// <summary> Expands this request by the specified amount on every side. </summary>
	public SizeRequest Inflate(Vector2 amount) => new(Minimum + amount, Preferred + amount, Maximum + amount);

	/// <summary> Applies per-axis <see cref="SizePolicy"/> rules to this request. </summary>
	public SizeRequest ApplyPolicy(SizePolicy horizontal, SizePolicy vertical)
	{
		float minimumX = Minimum.X;
		float minimumY = Minimum.Y;
		float preferredX = Preferred.X;
		float preferredY = Preferred.Y;
		float maximumX = Maximum.X;
		float maximumY = Maximum.Y;

		ApplyPolicy(ref minimumX, ref preferredX, ref maximumX, horizontal);
		ApplyPolicy(ref minimumY, ref preferredY, ref maximumY, vertical);

		return new(new(minimumX, minimumY), new(preferredX, preferredY), new(maximumX, maximumY));
	}

	/// <summary> Ensures the request is nonnegative and the sizes are ordered. </summary>
	public SizeRequest Clamp()
	{
		Vector2 minimum = Vector2.Max(Minimum, Vector2.Zero);
		Vector2 maximum = Vector2.Max(Maximum, minimum);
		Vector2 preferred = Vector2.Clamp(Preferred, minimum, maximum);

		return new(minimum, preferred, maximum);
	}

	private static void ApplyPolicy(ref float minimum, ref float preferred, ref float maximum, SizePolicy policy)
	{
		switch (policy)
		{
			case SizePolicy.Fixed:
				minimum = preferred;
				maximum = preferred;
				break;
			case SizePolicy.Minimum:
			case SizePolicy.MinimumExpanding:
				minimum = preferred;
				break;
			case SizePolicy.Maximum:
				maximum = preferred;
				break;
			case SizePolicy.Ignored:
				preferred = minimum;
				break;
		}

		minimum = Mathematics.Max(0, minimum);
		maximum = Mathematics.Max(maximum, minimum);
		preferred = Mathematics.Clamp(preferred, minimum, maximum);
	}
}
