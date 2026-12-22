// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.Common.Utility;
using Beryl.GUI.Input;
using Beryl.GUI.Layouts;
using Beryl.GUI.Styles;
using Beryl.Math;

namespace Beryl.GUI.Widgets;

/// <summary>
/// Base class for all GUI widgets.
/// </summary>
public class Widget
{
	/// <summary> The parent <see cref="Widget"/>. </summary>
	public Widget? Parent { get; internal set; }

	/// <summary> The name of this <see cref="Widget"/>. </summary>
	public string? Name { get; set; }

	/// <summary> Whether this <see cref="Widget"/> is visible. </summary>
	public bool IsVisible { get; set; } = true;

	/// <summary> Local offset applied when arranging this <see cref="Widget"/>. </summary>
	public Vector2 Position { get; set; }

	/// <summary> The final bounds produced by the <see cref="Layout"/>. </summary>
	public Rect Bounds { get; private set; }

	/// <summary> The <see cref="ICursorProvider"/> that drives GUI cursor events for this <see cref="Widget"/>. </summary>
	public ICursorProvider CursorProvider
	{
		get
		{
			Widget? current = this;
			while (current != null)
			{
				if (current.cursorProvider != null)
					return current.cursorProvider;

				current = current.Parent;
			}

			BerylConsole.Warning("Could not resolve CursorProvider for Widget.");
			return new ScreenspaceCursorProvider();
		}
		set => cursorProvider = value;
	}

	/// <summary> The <see cref="Styles.StyleSheet"/> override for this <see cref="Widget"/> and it's children. </summary>
	public StyleSheet? StyleSheet { get; set; }

	/// <summary> The styling for this specific <see cref="Widget"/>. </summary>
	public Style Style { get; } = new();

	public Vector2 MinimumSize { get; set; }
	public Vector2 PreferredSize { get; set; }
	public Vector2 MaximumSize { get; set; } = SizeRequest.Infinite;

	public SizePolicy HorizontalSizePolicy { get; set; } = SizePolicy.Preferred;
	public SizePolicy VerticalSizePolicy { get; set; } = SizePolicy.Preferred;

	public Vector2 Stretch { get; set; } = Vector2.One;

	/// <summary> The measured minimum, preferred and maximum size of this <see cref="Widget"/>. </summary>
	public SizeRequest MeasuredSize { get; private set; }

	/// <summary> The measured preferred size of this <see cref="Widget"/>. </summary>
	public Vector2 DesiredSize => MeasuredSize.Preferred;

	/// <summary> The <see cref="Layouts.Layout"/> that drives <see cref="Widget"/> positioning and sizing. </summary>
	public Layout? Layout
	{
		get => field;
		set
		{
			value?.Attach(this);
			field?.Detach();
			field = value;
		}
	}

	/// <summary> All child <see cref="Widget"/>s. </summary>
	public WidgetCollection Children { get; }

	private ICursorProvider? cursorProvider;

	public Widget() => Children = new(this);

	/// <summary> Called when the <see cref="Widget"/> is updated. </summary>
	public virtual void Update() { }

	/// <summary> Called when the <see cref="Widget"/> requests a draw. </summary>
	public virtual void Draw(PaintEngine pEngine) => pEngine.DrawRoundedRect(Bounds, Style.BackgroundColor, Style.Radius, Style.OutlineColor, Style.OutlineWidth);

	/// <summary> Computes the size requested by this <see cref="Widget"/>. </summary>
	public void Measure(Vector2 availableSize)
	{
		if (!IsVisible)
		{
			MeasuredSize = SizeRequest.Empty;
			return;
		}

		ValidateSizeLimits();

		Vector2 padding = Style.Padding.Size;
		Vector2 inner = Vector2.Max(Vector2.Zero, availableSize - padding);

		SizeRequest request = MeasureContent(inner);

		if (Layout != null)
		{
			request = SizeRequest.Combine(request, Layout.Measure(inner));
		}
		else
		{
			foreach (Widget child in Children)
			{
				child.Measure(inner);
				if (!child.IsVisible)
					continue;

				Vector2 offset = Vector2.Max(child.Position, Vector2.Zero);
				request = SizeRequest.Combine(request, new SizeRequest(offset + child.MeasuredSize.Minimum, offset + child.MeasuredSize.Preferred, SizeRequest.Infinite));
			}
		}

		request = request.Inflate(padding);
		request = new SizeRequest(Vector2.Max(request.Minimum, MinimumSize), Vector2.Max(request.Preferred, PreferredSize), Vector2.Min(request.Maximum, MaximumSize));
		request = request.Clamp().ApplyPolicy(HorizontalSizePolicy, VerticalSizePolicy);

		MeasuredSize = request.Clamp();
	}

	/// <summary> Measures the content of this <see cref="Widget"/>, excluding padding. </summary>
	protected virtual SizeRequest MeasureContent(Vector2 availableSize) => SizeRequest.Empty;

	/// <summary> Assigns bounds and recursively arranges children. </summary>
	public void Arrange(Rect bounds)
	{
		Bounds = bounds;
		Rect content = Style.Padding.Deflate(bounds);

		if (Layout != null)
		{
			Layout.UpdateGeometry(content);
		}
		else
		{
			foreach (Widget child in Children)
			{
				if (!child.IsVisible)
				{
					child.Arrange(default);
					continue;
				}

				child.Arrange(new Rect(content.Position.X + child.Position.X, content.Position.Y + child.Position.Y, child.MeasuredSize.Preferred.X, child.MeasuredSize.Preferred.Y));
			}
		}
	}

	private void ValidateSizeLimits()
	{
		if (!float.IsFinite(MinimumSize.X) || !float.IsFinite(MinimumSize.Y) || MinimumSize.X < 0 || MinimumSize.Y < 0 || float.IsNaN(MaximumSize.X) || float.IsNaN(MaximumSize.Y) || MaximumSize.X < MinimumSize.X || MaximumSize.Y < MinimumSize.Y)
			throw new InvalidOperationException("Widget size limits must be nonnegative and maximum must be at least minimum.");
	}

	internal void UpdateTree()
	{
		if (!IsVisible)
			return;

		Update();
		for (int i = 0; i < Children.Count; i++) // Prevent enumeration issues
			Children[i].UpdateTree();
	}

	internal void DrawTree(PaintEngine engine)
	{
		if (!IsVisible)
			return;

		Draw(engine);
		foreach (var child in Children)
			child.DrawTree(engine);
	}

	internal void ResolveStyleTree(List<StyleSheet> sheets)
	{
		if (StyleSheet != null)
			sheets.Add(StyleSheet);

		var matches = new List<(Style declarations, int specificity, int order)>();
		int order = 0;
		foreach (var sheet in sheets)
		{
			foreach (var rule in sheet.Rules)
			{
				if (rule.Selector.Matches(this))
					matches.Add((rule.Declarations, rule.Selector.Specificity, order));

				order++;
			}
		}

		matches.Sort((a, b) =>
		{
			int cmp = a.specificity.CompareTo(b.specificity);
			return cmp != 0 ? cmp : a.order.CompareTo(b.order);
		});

		var computed = new Style();
		foreach (var match in matches)
			computed = match.declarations.Over(computed);

		Style.SetComputed(computed);

		foreach (var child in Children)
			child.ResolveStyleTree(sheets);

		if (StyleSheet != null)
			sheets.RemoveAt(sheets.Count - 1);
	}
}
