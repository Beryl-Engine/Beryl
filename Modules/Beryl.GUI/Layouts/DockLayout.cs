// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.GUI.Widgets;
using Beryl.Math;

namespace Beryl.GUI.Layouts;

/// <summary>
/// Arranges dockable <see cref="Widget"/>s around a central content area.
/// </summary>
public class DockLayout : Layout
{
	/// <summary> The area a <see cref="Widget"/> is docked to. </summary>
	public enum DockArea
	{
		/// <summary> Undocked. </summary>
		None,

		Left,
		Right,
		Top,
		Bottom
	}

	/// <summary> The corner where two dock areas meet. </summary>
	public enum DockCorner
	{
		TopLeft,
		TopRight,
		BottomLeft,
		BottomRight
	}

	/// <summary> The spacing between docked widgets in the same area. </summary>
	public float Spacing { get; set; }

	private readonly Dictionary<Widget, DockArea> dockAreas = [];
	private readonly List<Widget> areaWidgets = [];
	private readonly DockArea[] corners =
	[
		DockArea.Top,
		DockArea.Top,
		DockArea.Bottom,
		DockArea.Bottom
	];

	/// <summary> Docks <paramref name="widget"/> to the given <paramref name="area"/>. </summary>
	public void Dock(Widget widget, DockArea area)
	{
		if (widget is IDockable dockable)
			dockable.DockArea = area;
		else if (area == DockArea.None)
			dockAreas.Remove(widget);
		else
			dockAreas[widget] = area;
	}

	/// <summary> Undocks <paramref name="widget"/> so that it is arranged in the central content area. </summary>
	public void Undock(Widget widget)
	{
		if (widget is IDockable dockable)
			dockable.DockArea = DockArea.None;

		dockAreas.Remove(widget);
	}

	/// <summary> Gets the area <paramref name="widget"/> is docked to. </summary>
	public DockArea GetDockArea(Widget widget)
	{
		if (widget is IDockable dockable)
			return dockable.DockArea;

		return dockAreas.GetValueOrDefault(widget, DockArea.None);
	}

	/// <summary> Assigns <paramref name="area"/> to occupy the given <paramref name="corner"/>. </summary>
	public void SetCorner(DockCorner corner, DockArea area) => corners[(int)corner] = area;

	/// <summary> Gets the area that occupies <paramref name="corner"/>. </summary>
	public DockArea GetCorner(DockCorner corner) => corners[(int)corner];

	/// <inheritdoc/>
	public override void Remove(Widget widget)
	{
		dockAreas.Remove(widget);
		base.Remove(widget);
	}

	/// <inheritdoc/>
	public override SizeRequest Measure(Vector2 availableSize)
	{
		foreach (Widget child in Widgets)
			child.Measure(availableSize);

		AreaMetrics left = MeasureArea(DockArea.Left);
		AreaMetrics right = MeasureArea(DockArea.Right);
		AreaMetrics top = MeasureArea(DockArea.Top);
		AreaMetrics bottom = MeasureArea(DockArea.Bottom);
		SizeRequest content = MeasureContent();

		float minimumWidth = left.MinimumThickness + right.MinimumThickness + content.Minimum.X;
		float minimumHeight = top.MinimumThickness + bottom.MinimumThickness + content.Minimum.Y;

		float preferredWidth = Mathematics.Max(Mathematics.Max(top.PreferredLength, bottom.PreferredLength), left.PreferredThickness + right.PreferredThickness + content.Preferred.X);
		float preferredHeight = top.PreferredThickness + bottom.PreferredThickness + Mathematics.Max(Mathematics.Max(left.PreferredLength, right.PreferredLength), content.Preferred.Y);

		return new SizeRequest(new(minimumWidth, minimumHeight), new(preferredWidth, preferredHeight), SizeRequest.Infinite);
	}

	/// <inheritdoc/>
	public override void UpdateGeometry(Rect rect)
	{
		SizeRequest content = MeasureContent();

		float left = MeasureArea(DockArea.Left).PreferredThickness;
		float right = MeasureArea(DockArea.Right).PreferredThickness;
		float top = MeasureArea(DockArea.Top).PreferredThickness;
		float bottom = MeasureArea(DockArea.Bottom).PreferredThickness;

		float horizontal = left + right;
		float maximumHorizontal = Mathematics.Max(0, rect.Size.X - content.Minimum.X);
		if (horizontal > maximumHorizontal && horizontal > 0)
		{
			float scale = maximumHorizontal / horizontal;
			left *= scale;
			right *= scale;
		}

		float vertical = top + bottom;
		float maximumVertical = Mathematics.Max(0, rect.Size.Y - content.Minimum.Y);
		if (vertical > maximumVertical && vertical > 0)
		{
			float scale = maximumVertical / vertical;
			top *= scale;
			bottom *= scale;
		}

		float middleX = rect.Position.X + left;
		float middleY = rect.Position.Y + top;
		float middleWidth = Mathematics.Max(0, rect.Size.X - left - right);
		float middleHeight = Mathematics.Max(0, rect.Size.Y - top - bottom);

		bool topOwnsLeftCorner = GetCorner(DockCorner.TopLeft) == DockArea.Top;
		bool topOwnsRightCorner = GetCorner(DockCorner.TopRight) == DockArea.Top;
		bool bottomOwnsLeftCorner = GetCorner(DockCorner.BottomLeft) == DockArea.Bottom;
		bool bottomOwnsRightCorner = GetCorner(DockCorner.BottomRight) == DockArea.Bottom;
		bool leftOwnsTopCorner = GetCorner(DockCorner.TopLeft) == DockArea.Left;
		bool leftOwnsBottomCorner = GetCorner(DockCorner.BottomLeft) == DockArea.Left;
		bool rightOwnsTopCorner = GetCorner(DockCorner.TopRight) == DockArea.Right;
		bool rightOwnsBottomCorner = GetCorner(DockCorner.BottomRight) == DockArea.Right;

		float topLeftInset = topOwnsLeftCorner ? 0 : left;
		float topRightInset = topOwnsRightCorner ? 0 : right;
		float bottomLeftInset = bottomOwnsLeftCorner ? 0 : left;
		float bottomRightInset = bottomOwnsRightCorner ? 0 : right;

		Rect topRect = new(rect.Position.X + topLeftInset, rect.Position.Y, Mathematics.Max(0, rect.Size.X - topLeftInset - topRightInset), top);
		Rect bottomRect = new(rect.Position.X + bottomLeftInset, rect.Position.Y + rect.Size.Y - bottom, Mathematics.Max(0, rect.Size.X - bottomLeftInset - bottomRightInset), bottom);

		float leftStartY = leftOwnsTopCorner ? rect.Position.Y : middleY;
		float leftEndY = leftOwnsBottomCorner ? rect.Position.Y + rect.Size.Y : middleY + middleHeight;
		Rect leftRect = new(rect.Position.X, leftStartY, left, Mathematics.Max(0, leftEndY - leftStartY));

		float rightStartY = rightOwnsTopCorner ? rect.Position.Y : middleY;
		float rightEndY = rightOwnsBottomCorner ? rect.Position.Y + rect.Size.Y : middleY + middleHeight;
		Rect rightRect = new(rect.Position.X + rect.Size.X - right, rightStartY, right, Mathematics.Max(0, rightEndY - rightStartY));

		ArrangeArea(DockArea.Top, topRect);
		ArrangeArea(DockArea.Bottom, bottomRect);
		ArrangeArea(DockArea.Left, leftRect);
		ArrangeArea(DockArea.Right, rightRect);
		ArrangeContent(new Rect(middleX, middleY, middleWidth, middleHeight));
	}

	private AreaMetrics MeasureArea(DockArea area)
	{
		bool vertical = area is DockArea.Left or DockArea.Right;

		float minimumThickness = 0;
		float preferredThickness = 0;
		float minimumLength = 0;
		float preferredLength = 0;
		int count = 0;

		foreach (Widget child in Widgets)
		{
			if (!child.IsVisible || GetDockArea(child) != area)
				continue;

			SizeRequest size = child.MeasuredSize;

			if (vertical)
			{
				minimumThickness = Mathematics.Max(minimumThickness, size.Minimum.X);
				preferredThickness = Mathematics.Max(preferredThickness, size.Preferred.X);
				minimumLength += size.Minimum.Y;
				preferredLength += size.Preferred.Y;
			}
			else
			{
				minimumThickness = Mathematics.Max(minimumThickness, size.Minimum.Y);
				preferredThickness = Mathematics.Max(preferredThickness, size.Preferred.Y);
				minimumLength += size.Minimum.X;
				preferredLength += size.Preferred.X;
			}

			count++;
		}

		if (count > 1)
		{
			float spacing = Mathematics.Max(0, Spacing) * (count - 1);
			minimumLength += spacing;
			preferredLength += spacing;
		}

		return new AreaMetrics(minimumThickness, preferredThickness, minimumLength, preferredLength);
	}

	private SizeRequest MeasureContent()
	{
		SizeRequest request = SizeRequest.Empty;

		foreach (Widget child in Widgets)
		{
			if (!child.IsVisible || GetDockArea(child) != DockArea.None)
				continue;

			Vector2 offset = Vector2.Max(child.Position, Vector2.Zero);
			request = SizeRequest.Union(request, new SizeRequest(offset + child.MeasuredSize.Minimum, offset + child.MeasuredSize.Preferred, SizeRequest.Infinite));
		}

		return request;
	}

	private void ArrangeArea(DockArea area, Rect rect)
	{
		areaWidgets.Clear();

		foreach (Widget child in Widgets)
		{
			if (GetDockArea(child) != area)
				continue;

			if (!child.IsVisible)
			{
				child.Arrange(default);
				continue;
			}

			areaWidgets.Add(child);
		}

		int count = areaWidgets.Count;
		if (count == 0)
			return;

		bool vertical = area is DockArea.Left or DockArea.Right;
		float main = vertical ? rect.Size.Y : rect.Size.X;
		float[] sizes = Distribute(main, vertical);

		float offset = 0;
		for (int i = 0; i < count; i++)
		{
			if (vertical)
				areaWidgets[i].Arrange(new Rect(rect.Position.X, rect.Position.Y + offset, rect.Size.X, sizes[i]));
			else
				areaWidgets[i].Arrange(new Rect(rect.Position.X + offset, rect.Position.Y, sizes[i], rect.Size.Y));

			offset += sizes[i] + Mathematics.Max(0, Spacing);
		}
	}

	private float[] Distribute(float available, bool vertical)
	{
		int count = areaWidgets.Count;
		float[] sizes = new float[count];
		float[] minima = new float[count];
		float[] stretch = new float[count];
		float total = 0;

		for (int i = 0; i < count; i++)
		{
			Widget child = areaWidgets[i];
			SizeRequest request = child.MeasuredSize;

			sizes[i] = vertical ? request.Preferred.Y : request.Preferred.X;
			minima[i] = vertical ? request.Minimum.Y : request.Minimum.X;
			stretch[i] = Mathematics.Max(0, vertical ? child.Stretch.Y : child.Stretch.X);
			total += sizes[i];
		}

		float target = Mathematics.Max(0, available - Mathematics.Max(0, Spacing) * (count - 1));
		if (target <= 0)
		{
			Array.Clear(sizes);
			return sizes;
		}

		if (total <= 0)
		{
			Array.Fill(sizes, target / count);
			return sizes;
		}

		if (total < target)
		{
			float extra = target - total;
			float totalStretch = 0;

			foreach (float value in stretch)
				totalStretch += value;

			if (totalStretch <= 0)
			{
				for (int i = 0; i < count; i++)
					sizes[i] += extra / count;
			}
			else
			{
				for (int i = 0; i < count; i++)
					sizes[i] += extra * stretch[i] / totalStretch;
			}
		}
		else if (total > target)
		{
			float deficit = total - target;
			float room = 0;

			for (int i = 0; i < count; i++)
				room += Mathematics.Max(0, sizes[i] - minima[i]);

			if (room > 0)
			{
				float shrink = Mathematics.Min(deficit, room);
				for (int i = 0; i < count; i++)
					sizes[i] -= shrink * Mathematics.Max(0, sizes[i] - minima[i]) / room;

				deficit -= shrink;
			}

			if (deficit > 0)
			{
				float current = 0;
				foreach (float value in sizes)
					current += value;

				if (current > 0)
				{
					for (int i = 0; i < count; i++)
						sizes[i] = Mathematics.Max(0, sizes[i] - deficit * sizes[i] / current);
				}
				else
				{
					Array.Fill(sizes, target / count);
				}
			}
		}

		float used = 0;
		foreach (float value in sizes)
			used += value;

		sizes[count - 1] = Mathematics.Max(0, sizes[count - 1] + target - used);
		return sizes;
	}

	private void ArrangeContent(Rect rect)
	{
		foreach (Widget child in Widgets)
		{
			if (GetDockArea(child) != DockArea.None)
				continue;

			if (!child.IsVisible)
			{
				child.Arrange(default);
				continue;
			}

			SizeRequest request = child.MeasuredSize;
			Vector2 size = request.Preferred;

			if (SizeRequest.Expands(child.HorizontalSizePolicy))
				size.X = Mathematics.Clamp(rect.Size.X, request.Minimum.X, request.Maximum.X);

			if (SizeRequest.Expands(child.VerticalSizePolicy))
				size.Y = Mathematics.Clamp(rect.Size.Y, request.Minimum.Y, request.Maximum.Y);

			child.Arrange(new Rect(rect.Position.X + child.Position.X, rect.Position.Y + child.Position.Y, size.X, size.Y));
		}
	}

	private readonly record struct AreaMetrics(float MinimumThickness, float PreferredThickness, float MinimumLength, float PreferredLength);
}
