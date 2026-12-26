// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.Math;
using System.Globalization;

namespace Beryl.GUI.Styles;

internal static partial class StyleSheetParser
{
	private static void Apply(Style d, string prop, string value, string text, int pos)
	{
		try
		{
			switch (prop)
			{
				case "background-color":
					d.BackgroundColor = ParseColor(value);
					break;
				case "outline-color":
					d.OutlineColor = ParseColor(value);
					break;
				case "outline-width":
					d.OutlineWidth = ParseThickness(value);
					break;
				case "outline":
					ParseOutline(d, value);
					break;
				case "color":
					d.Color = ParseColor(value);
					break;
				case "radius":
					d.Radius = ParseCorners(value);
					break;
				case "padding":
					d.Padding = ParseThickness(value);
					break;
				case "text-align":
					d.TextAlign = ParseEnum<TextAlign>(value);
					break;
				case "font-weight":
					d.FontWeight = ParseFontWeight(value);
					break;
				default:
					throw new FormatException($"Unknown property '{prop}'.");
			}
		}
		catch (FormatException e)
		{
			throw Error(text, pos, e.Message);
		}
	}

	private static void ParseOutline(Style d, string value)
	{
		string[] parts = value.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
		if (parts.Length == 0)
			throw new FormatException("Outline requires a width or color.");

		List<float> widths = [];

		foreach (string part in parts)
		{
			if (string.Equals(part, "solid", StringComparison.OrdinalIgnoreCase))
				continue;

			if (string.Equals(part, "none", StringComparison.OrdinalIgnoreCase))
			{
				d.OutlineWidth = new Thickness(0);
				continue;
			}

			if (part.StartsWith('#'))
			{
				d.OutlineColor = ParseColor(part);
				continue;
			}

			widths.Add(ParseFloat(part));
		}

		if (widths.Count > 0)
			d.OutlineWidth = ParseThickness(widths.ToArray());
	}

	private static float ParseFloat(string value)
	{
		if (value.EndsWith("px", StringComparison.OrdinalIgnoreCase))
			value = value[..^2];

		if (!float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out float f))
			throw new FormatException($"Invalid number '{value}'.");

		return f;
	}

	private static Color ParseColor(string value) => Color.FromHex(value);

	private static T ParseEnum<T>(string value) where T : Enum => (T)Enum.Parse(typeof(T), value, true);

	private static FontWeight ParseFontWeight(string value)
	{
		string v = value.Trim().ToLowerInvariant();
		return v switch
		{
			"normal" => FontWeight.Normal,
			"bold" => FontWeight.Bold,
			_ => int.TryParse(v, NumberStyles.Integer, CultureInfo.InvariantCulture, out int numeric) ? numeric switch
			{
				<= 500 => FontWeight.Normal,
				_ => FontWeight.Bold
			} : throw new FormatException($"Invalid font weight '{value}'.")
		};
	}

	private static Corners ParseCorners(string value)
	{
		float[] parts = ParseValues(value);

		return parts.Length switch
		{
			1 => new Corners(parts[0]),
			2 => new Corners(parts[0], parts[1]),
			4 => new Corners(parts[0], parts[1], parts[2], parts[3]),
			_ => throw new FormatException("Radius takes 1, 2 or 4 values.")
		};
	}

	private static Thickness ParseThickness(string value) => ParseThickness(ParseValues(value));

	private static Thickness ParseThickness(float[] parts)
	{
		return parts.Length switch
		{
			1 => new Thickness(parts[0], parts[0], parts[0], parts[0]),
			2 => new Thickness(parts[0], parts[1], parts[0], parts[1]),
			4 => new Thickness(parts[0], parts[1], parts[2], parts[3]),
			_ => throw new FormatException("Padding takes 1, 2 or 4 values.")
		};
	}

	private static float[] ParseValues(string value) => value.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Select(ParseFloat).ToArray();
}
