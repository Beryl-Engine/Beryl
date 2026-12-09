// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.GUI.Widgets;
using Beryl.Math;

namespace Beryl.GUI.Layouts;

public class AnchorLayout : Layout
{
	public enum AnchorPoint
	{
		TopLeft,
		TopRight,
		BottomLeft,
		BottomRight,
		Center
	}

	/// <summary> The point used to align children. </summary>
	public AnchorPoint Point { get; set; }

	public AnchorLayout() { }
	public AnchorLayout(AnchorPoint point) => Point = point;

	/// <inheritdoc/>
	public override SizeRequest Measure(Vector2 availableSize)
	{
		SizeRequest desired = SizeRequest.Empty;

		foreach (Widget child in Widgets)
		{
			child.Measure(availableSize);
			if (!child.IsVisible)
				continue;

			Vector2 offset = Vector2.Max(child.Position, Vector2.Zero);
			desired = SizeRequest.Union(desired, new SizeRequest(offset + child.MeasuredSize.Minimum, offset + child.MeasuredSize.Preferred, SizeRequest.Infinite));
		}

		return desired;
	}

	/// <inheritdoc/>
	public override void UpdateGeometry(Rect rect)
	{
		foreach (Widget child in Widgets)
		{
			SizeRequest request = child.MeasuredSize;
			Vector2 size = request.Preferred;

			if (SizeRequest.Expands(child.HorizontalSizePolicy))
				size.X = Mathematics.Clamp(rect.Size.X, request.Minimum.X, request.Maximum.X);

			if (SizeRequest.Expands(child.VerticalSizePolicy))
				size.Y = Mathematics.Clamp(rect.Size.Y, request.Minimum.Y, request.Maximum.Y);

			Vector2 offset = Point switch
			{
				AnchorPoint.TopRight => new(rect.Size.X - size.X, 0),
				AnchorPoint.BottomLeft => new(0, rect.Size.Y - size.Y),
				AnchorPoint.BottomRight => rect.Size - size,
				AnchorPoint.Center => (rect.Size - size) / 2,
				_ => Vector2.Zero
			};

			child.Arrange(new(rect.Position.X + offset.X + child.Position.X, rect.Position.Y + offset.Y + child.Position.Y, size.X, size.Y));
		}
	}
}
