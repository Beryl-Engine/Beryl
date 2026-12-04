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

	public enum CrossAxisAlignment
	{
		Start,
		Center,
		End,
		Stretch
	}

	/// <summary> The direction to grow the list in. </summary>
	public ListDirection Direction { get; set; }

	/// <summary> How children are aligned along the cross axis. </summary>
	public CrossAxisAlignment Alignment { get; set; }

	/// <summary> The spacing between children. </summary>
	public float Spacing { get; set; }

	public ListLayout() { }
	public ListLayout(ListDirection direction, float spacing, CrossAxisAlignment aligment = CrossAxisAlignment.Start)
	{
		Direction = direction;
		Spacing = spacing;
		Alignment = aligment;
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
			Vector2 position = rect.Position;

			if (Direction == ListDirection.Vertical)
			{
				float width = Alignment == CrossAxisAlignment.Stretch ? rect.Size.X : size.X;

				position.X += Alignment switch
				{
					CrossAxisAlignment.Center => (rect.Size.X - width) * 0.5f,
					CrossAxisAlignment.End => rect.Size.X - width,
					_ => 0
				};

				position.Y += offset;

				child.Arrange(new Rect(position.X, position.Y, width, size.Y));

				offset += size.Y + Spacing;
			}
			else
			{
				float height = Alignment == CrossAxisAlignment.Stretch ? rect.Size.Y : size.Y;

				position.X += offset;
				position.Y += Alignment switch
				{
					CrossAxisAlignment.Center => (rect.Size.Y - height) * 0.5f,
					CrossAxisAlignment.End => rect.Size.Y - height,
					_ => 0
				};

				child.Arrange(new Rect(position.X, position.Y, size.X, height));

				offset += size.X + Spacing;
			}
		}
	}
}
