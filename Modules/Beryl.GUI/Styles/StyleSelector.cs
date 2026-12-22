// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.GUI.Widgets;

namespace Beryl.GUI.Styles;

/// <summary>
/// A single compound selector in a <see cref="StyleSelector"/>.
/// </summary>
public readonly record struct StyleSelectorPart(string? Type, string? Name)
{
	internal int Specificity
	{
		get
		{
			int specificity = Name != null ? 100 : 0;

			if (!string.IsNullOrEmpty(Type))
				specificity += Type == "*" ? 1 : 10;

			return specificity;
		}
	}

	internal bool Matches(Widget widget)
	{
		if (Name != null && !string.Equals(widget.Name, Name, StringComparison.Ordinal))
			return false;

		if (string.IsNullOrEmpty(Type))
			return true;

		if (Type == "*")
			return true;

		Type widgetType = widget.GetType();
		Type? selectorType = widgetType.Assembly.GetType($"{widgetType.Namespace}.{Type}");
		if (selectorType == null)
			selectorType = System.Type.GetType(Type);

		if (selectorType != null)
			return selectorType.IsAssignableFrom(widgetType);

		Type? current = widgetType;
		while (current != null && current != typeof(object))
		{
			if (string.Equals(current.Name, Type, StringComparison.OrdinalIgnoreCase))
				return true;

			current = current.BaseType;
		}

		return false;
	}
}

public readonly record struct StyleSelector
{
	/// <summary> The compound selector parts. </summary>
	internal StyleSelectorPart[] Parts { get; }

	/// <summary> The specificity of this selector. </summary>
	public int Specificity { get; }

	private StyleSelector(StyleSelectorPart[] parts)
	{
		Parts = parts;
		Specificity = parts.Sum(part => part.Specificity);
	}

	internal static StyleSelector Parse(string source)
	{
		string[] tokens = source.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
		if (tokens.Length == 0)
			throw new FormatException("Missing selector.");

		var parts = new StyleSelectorPart[tokens.Length];
		for (int i = 0; i < tokens.Length; i++)
		{
			string token = tokens[i];
			int hash = token.IndexOf('#');

			if (hash < 0)
			{
				parts[i] = new StyleSelectorPart(token, null);
				continue;
			}

			string? type = hash > 0 ? token[..hash].Trim() : null;
			string name = token[(hash + 1)..].Trim();
			if (name.Length == 0)
				throw new FormatException($"Selector '{token}' is missing a widget name after '#'.");

			if (name.Contains('#'))
				throw new FormatException($"Selector '{token}' contains more than one '#'.");

			parts[i] = new StyleSelectorPart(type, name);
		}

		return new StyleSelector(parts);
	}

	internal bool Matches(Widget widget)
	{
		if (Parts.Length == 0 || !Parts[^1].Matches(widget))
			return false;

		int partIndex = Parts.Length - 2;
		Widget? ancestor = widget.Parent;
		while (ancestor != null && partIndex >= 0)
		{
			if (Parts[partIndex].Matches(ancestor))
				partIndex--;

			ancestor = ancestor.Parent;
		}

		return partIndex < 0;
	}
}
