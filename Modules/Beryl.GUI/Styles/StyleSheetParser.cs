// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using System.Globalization;
using System.Text;
using Beryl.Math;

namespace Beryl.GUI.Styles;

internal static class StyleSheetParser
{
	public static List<StyleRule> Parse(string source)
	{
		string text = StripComments(source);
		var rules = new List<StyleRule>();
		int pos = 0;

		while (true)
		{
			int open = text.IndexOf('{', pos);
			if (open < 0)
			{
				if (text.AsSpan(pos).Trim().Length > 0)
					throw Error(text, pos, "Expected '{' after selector.");

				break;
			}

			int close = text.IndexOf('}', open + 1);
			if (close < 0)
				throw Error(text, open, "Missing closing '}'.");

			string selectorText = text[pos..open].Trim();
			if (selectorText.Length == 0)
				throw Error(text, open, "Missing selector.");

			var declarations = ParseDeclarations(text, open + 1, close);

			foreach (string selector in selectorText.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
			{
				try
				{
					rules.Add(new StyleRule(StyleSelector.Parse(selector), declarations));
				}
				catch (FormatException e)
				{
					throw Error(text, pos, e.Message);
				}
			}

			pos = close + 1;
		}

		return rules;
	}

	private static Style ParseDeclarations(string text, int start, int end)
	{
		var d = new Style();
		int pos = start;

		while (pos < end)
		{
			int semi = text.IndexOf(';', pos, end - pos);
			int stop = semi < 0 ? end : semi;

			string decl = text[pos..stop].Trim();
			if (decl.Length > 0)
			{
				int colon = decl.IndexOf(':');
				if (colon < 0)
					throw Error(text, pos, $"Expected ':' in declaration '{decl}'.");

				string prop = decl[..colon].Trim().ToLowerInvariant();
				string value = decl[(colon + 1)..].Trim();
				Apply(d, prop, value, text, pos);
			}

			pos = stop + 1;
		}

		return d;
	}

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
					d.OutlineWidth = ParseFloat(value);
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

		foreach (string part in parts)
		{
			if (string.Equals(part, "solid", StringComparison.OrdinalIgnoreCase))
				continue;

			if (string.Equals(part, "none", StringComparison.OrdinalIgnoreCase))
			{
				d.OutlineWidth = 0;
				continue;
			}

			if (part.StartsWith('#'))
			{
				d.OutlineColor = ParseColor(part);
				continue;
			}

			d.OutlineWidth = ParseFloat(part);
		}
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

	private static Thickness ParseThickness(string value)
	{
		float[] parts = ParseValues(value);

		return parts.Length switch
		{
			1 => new Thickness(parts[0], parts[0], parts[0], parts[0]),
			2 => new Thickness(parts[0], parts[1], parts[0], parts[1]),
			4 => new Thickness(parts[0], parts[1], parts[2], parts[3]),
			_ => throw new FormatException("Padding takes 1, 2 or 4 values.")
		};
	}

	private static float[] ParseValues(string value) => value.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Select(ParseFloat).ToArray();

	private static string StripComments(string s)
	{
		var sb = new StringBuilder(s.Length);
		for (int i = 0; i < s.Length; i++)
		{
			if (s[i] == '/' && i + 1 < s.Length && s[i + 1] == '/')
			{
				while (i < s.Length && s[i] != '\n')
				{ sb.Append(' '); i++; }
				if (i < s.Length)
					sb.Append('\n');
			}
			else if (s[i] == '/' && i + 1 < s.Length && s[i + 1] == '*')
			{
				i += 2;
				while (i < s.Length && !(s[i] == '*' && i + 1 < s.Length && s[i + 1] == '/'))
				{
					sb.Append(s[i] == '\n' ? '\n' : ' ');
					i++;
				}
				i++;
				sb.Append("  ");
			}
			else
			{
				sb.Append(s[i]);
			}
		}

		return sb.ToString();
	}

	private static FormatException Error(string text, int index, string message)
	{
		int line = 1;
		for (int i = 0; i < index && i < text.Length; i++)
		{
			if (text[i] == '\n')
				line++;
		}

		return new FormatException($"Stylesheet parse error (line {line}): {message}");
	}
}
