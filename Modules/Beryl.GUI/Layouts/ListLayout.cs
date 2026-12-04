// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.Math;

namespace Beryl.GUI.Layouts;

public class ListLayout : Layout
{
	public enum ListDirection
	{
		Vertical,
		Horizontal
	}

	/// <summary> The direction to grow the list in. </summary>
	public ListDirection Direction { get; set; }

	/// <summary> The spacing between children. </summary>
	public float Spacing { get; set; }

	public ListLayout() { }
	public ListLayout(ListDirection direction, float spacing)
	{
		Direction = direction;
		Spacing = spacing;
	}

	/// <inheritdoc/>
	public override Vector2 Measure(Vector2 availableSize)
	{
		Vector2 desired = Vector2.Zero;

		foreach (var child in Widgets)
		{
			child.Measure(availableSize);

			if (Direction == ListDirection.Vertical)
			{
				desired.X = Mathematics.Max(desired.X, child.DesiredSize.X);
				desired.Y += child.DesiredSize.Y;
			}
			else
			{
				desired.X += child.DesiredSize.X;
				desired.Y = Mathematics.Max(desired.Y, child.DesiredSize.Y);
			}
		}

		if (Widgets.Count > 1)
			desired += Direction == ListDirection.Vertical ? new Vector2(0, Spacing * (Widgets.Count - 1)) : new Vector2(Spacing * (Widgets.Count - 1), 0);

		return desired;
	}

	/// <inheritdoc/>
	public override void UpdateGeometry(Rect rect)
	{
		float offset = 0;

		foreach (var child in Widgets)
		{
			Vector2 size = child.DesiredSize;

			if (Direction == ListDirection.Vertical)
			{
				child.Arrange(new Rect(rect.Position.X, rect.Position.Y + offset, size.X, size.Y));
				offset += size.Y + Spacing;
			}
			else
			{
				child.Arrange(new Rect(rect.Position.X + offset, rect.Position.Y, size.X, size.Y));
				offset += size.X + Spacing;
			}
		}
	}
}
