// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.GUI.Widgets;
using Beryl.Math;

namespace Beryl.GUI.Layouts;

public class ListLayout : Layout
{
	public enum ListDirection
	{
		Vertical,
		Horizontal
	}

	public enum AxisAlignment
	{
		Start,
		Center,
		End,
		Stretch
	}

	/// <summary> The direction to grow the list in. </summary>
	public ListDirection Direction { get; set; }

	/// <summary> How children are aligned along the horizontal axis. </summary>
	public AxisAlignment HorizontalAlignment { get; set; } = AxisAlignment.Start;

	/// <summary> How children are aligned along the vertical axis. </summary>
	public AxisAlignment VerticalAlignment { get; set; } = AxisAlignment.Start;

	/// <summary> The spacing between children. </summary>
	public float Spacing { get; set; }

	public ListLayout() { }
	public ListLayout(ListDirection direction, float spacing = 0)
	{
		Direction = direction;
		Spacing = spacing;
	}

	/// <inheritdoc/>
	public override SizeRequest Measure(Vector2 availableSize)
	{
		bool vertical = Direction == ListDirection.Vertical;

		float mainMinimum = 0;
		float mainPreferred = 0;
		float crossMinimum = 0;
		float crossPreferred = 0;

		foreach (Widget child in Widgets)
		{
			child.Measure(availableSize);
			SizeRequest size = child.MeasuredSize;

			if (vertical)
			{
				mainMinimum += size.Minimum.Y;
				mainPreferred += size.Preferred.Y;
				crossMinimum = Mathematics.Max(crossMinimum, size.Minimum.X);
				crossPreferred = Mathematics.Max(crossPreferred, size.Preferred.X);
			}
			else
			{
				mainMinimum += size.Minimum.X;
				mainPreferred += size.Preferred.X;
				crossMinimum = Mathematics.Max(crossMinimum, size.Minimum.Y);
				crossPreferred = Mathematics.Max(crossPreferred, size.Preferred.Y);
			}
		}

		if (Widgets.Count > 1)
		{
			float spacing = Spacing * (Widgets.Count - 1);
			mainMinimum += spacing;
			mainPreferred += spacing;
		}

		return vertical ? new SizeRequest(new(crossMinimum, mainMinimum), new(crossPreferred, mainPreferred), SizeRequest.Infinite) : new SizeRequest(new(mainMinimum, crossMinimum), new(mainPreferred, crossPreferred), SizeRequest.Infinite);
	}

	/// <inheritdoc/>
	public override void UpdateGeometry(Rect rect)
	{
		int count = Widgets.Count;
		if (count == 0)
			return;

		bool vertical = Direction == ListDirection.Vertical;

		// This is a mess
		float MainMinimum(Widget child) => vertical ? child.MeasuredSize.Minimum.Y : child.MeasuredSize.Minimum.X;
		float MainPreferred(Widget child) => vertical ? child.MeasuredSize.Preferred.Y : child.MeasuredSize.Preferred.X;
		float MainMaximum(Widget child) => vertical ? child.MeasuredSize.Maximum.Y : child.MeasuredSize.Maximum.X;
		float MainStretch(Widget child) => vertical ? child.Stretch.Y : child.Stretch.X;
		SizePolicy MainPolicy(Widget child) => vertical ? child.VerticalSizePolicy : child.HorizontalSizePolicy;

		float CrossMinimum(Widget child) => vertical ? child.MeasuredSize.Minimum.X : child.MeasuredSize.Minimum.Y;
		float CrossPreferred(Widget child) => vertical ? child.MeasuredSize.Preferred.X : child.MeasuredSize.Preferred.Y;
		float CrossMaximum(Widget child) => vertical ? child.MeasuredSize.Maximum.X : child.MeasuredSize.Maximum.Y;

		float[] sizes = new float[count];
		float total = Spacing * (count - 1);

		for (int i = 0; i < count; i++)
		{
			sizes[i] = MainPreferred(Widgets[i]);
			total += sizes[i];
		}

		float available = vertical ? rect.Size.Y : rect.Size.X;
		float delta = available - total;

		if (delta > 0)
			Grow(delta, sizes, Widgets, MainPolicy, MainMaximum, MainStretch);
		else if (delta < 0)
			Shrink(-delta, sizes, Widgets, MainMinimum, MainStretch);

		float crossAvailable = vertical ? rect.Size.X : rect.Size.Y;
		float mainOffset = 0;

		AxisAlignment mainAlignment = vertical ? VerticalAlignment : HorizontalAlignment;
		AxisAlignment crossAlignment = vertical ? HorizontalAlignment : VerticalAlignment;

		float mainAvailable = vertical ? rect.Size.Y : rect.Size.X;
		float totalMain = sizes.Sum() + Spacing * (count - 1);
		float mainStart = mainAlignment switch
		{
			AxisAlignment.Center => (mainAvailable - totalMain) * 0.5f,
			AxisAlignment.End => mainAvailable - totalMain,
			_ => 0
		};

		for (int i = 0; i < count; i++)
		{
			Widget child = Widgets[i];

			bool expands = SizeRequest.Expands(vertical ? child.HorizontalSizePolicy : child.VerticalSizePolicy);

			float crossSize = crossAlignment == AxisAlignment.Stretch || expands ? Mathematics.Clamp(crossAvailable, CrossMinimum(child), CrossMaximum(child)) : Mathematics.Clamp(CrossPreferred(child), CrossMinimum(child), CrossMaximum(child));

			float crossOffset = crossAlignment switch
			{
				AxisAlignment.Center => (crossAvailable - crossSize) * 0.5f,
				AxisAlignment.End => crossAvailable - crossSize,
				_ => 0
			};

			if (vertical)
			{
				child.Arrange(new Rect(rect.Position.X + crossOffset, rect.Position.Y + mainStart + mainOffset, crossSize, sizes[i]));
				mainOffset += sizes[i] + Spacing;
			}
			else
			{
				child.Arrange(new Rect(rect.Position.X + mainStart + mainOffset, rect.Position.Y + crossOffset, sizes[i], crossSize));
				mainOffset += sizes[i] + Spacing;
			}
		}
	}

	private static void Grow(float amount, float[] sizes, IReadOnlyList<Widget> widgets, Func<Widget, SizePolicy> policy, Func<Widget, float> maximum, Func<Widget, float> stretch)
	{
		float[] weights = new float[sizes.Length];
		float[] limits = new float[sizes.Length];
		bool[] eligible = new bool[sizes.Length];

		for (int i = 0; i < sizes.Length; i++)
		{
			Widget child = widgets[i];
			weights[i] = Mathematics.Max(0, stretch(child));
			limits[i] = maximum(child);
			eligible[i] = SizeRequest.Expands(policy(child)) && limits[i] > sizes[i];
		}

		Distribute(amount, sizes, eligible, weights, limits, true);
	}

	private static void Shrink(float amount, float[] sizes, IReadOnlyList<Widget> widgets, Func<Widget, float> minimum, Func<Widget, float> stretch)
	{
		float[] weights = new float[sizes.Length];
		float[] limits = new float[sizes.Length];
		bool[] eligible = new bool[sizes.Length];

		for (int i = 0; i < sizes.Length; i++)
		{
			Widget child = widgets[i];
			weights[i] = Mathematics.Max(0, stretch(child));
			limits[i] = minimum(child);
			eligible[i] = limits[i] < sizes[i];
		}

		Distribute(amount, sizes, eligible, weights, limits, false);
	}

	private static void Distribute(float amount, float[] sizes, bool[] eligible, float[] weights, float[] limits, bool grow)
	{
		const float epsilon = 1e-4f;

		while (amount > epsilon)
		{
			float totalWeight = 0;
			for (int i = 0; i < eligible.Length; i++)
			{
				if (eligible[i] && weights[i] > 0)
					totalWeight += weights[i];
			}

			if (totalWeight <= 0)
			{
				for (int i = 0; i < eligible.Length; i++)
				{
					if (eligible[i])
						weights[i] = 1;
				}

				for (int i = 0; i < eligible.Length; i++)
				{
					if (eligible[i])
						totalWeight += weights[i];
				}
			}

			if (totalWeight <= 0)
				return;

			float used = 0;
			for (int i = 0; i < eligible.Length; i++)
			{
				if (!eligible[i])
					continue;

				float share = amount * weights[i] / totalWeight;
				float room = grow ? limits[i] - sizes[i] : sizes[i] - limits[i];
				float change = Mathematics.Min(share, Mathematics.Max(0, room));

				sizes[i] += grow ? change : -change;
				used += change;

				if (room <= change + epsilon)
					eligible[i] = false;
			}

			if (used <= epsilon)
				return;

			amount -= used;
		}
	}
}
