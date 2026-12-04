// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using System.Globalization;
using System.Text;
using Beryl.GUI.Layouts;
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
				rules.Add(new StyleRule(selector, declarations));

			pos = close + 1;
		}

		return rules;
	}

	private static StyleDeclarations ParseDeclarations(string text, int start, int end)
	{
		var d = new StyleDeclarations();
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

	private static void Apply(StyleDeclarations d, string prop, string value, string text, int pos)
	{
		try
		{
			switch (prop)
			{
				case "background-color":
					d.BackgroundColor = ParseColor(value);
					break;
				case "radius":
					d.Radius = ParseFloat(value);
					break;
				case "padding":
					d.Padding = ParseThickness(value);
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

	private static float ParseFloat(string value)
	{
		if (value.EndsWith("px", StringComparison.OrdinalIgnoreCase))
			value = value[..^2];

		if (!float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out float f))
			throw new FormatException($"Invalid number '{value}'.");

		return f;
	}

	private static Color ParseColor(string value)
	{
		if (!value.StartsWith('#'))
			throw new FormatException($"Invalid color '{value}'. Expected #RGB, #RGBA, #RRGGBB or #RRGGBBAA.");

		string hex = value[1..];

		if (hex.Length is 3 or 4)
			hex = string.Concat(hex.Select(c => new string(c, 2)));

		if (hex.Length is not (6 or 8) || !hex.All(Uri.IsHexDigit))
			throw new FormatException($"Invalid color '{value}'. Expected #RGB, #RGBA, #RRGGBB or #RRGGBBAA.");

		byte r = byte.Parse(hex[0..2], NumberStyles.HexNumber);
		byte g = byte.Parse(hex[2..4], NumberStyles.HexNumber);
		byte b = byte.Parse(hex[4..6], NumberStyles.HexNumber);
		byte a = hex.Length == 8 ? byte.Parse(hex[6..8], NumberStyles.HexNumber) : (byte)255;

		return new Color(r / 255f, g / 255f, b / 255f, a / 255f);
	}

	private static Thickness ParseThickness(string value)
	{
		float[] parts = value.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Select(ParseFloat).ToArray();

		return parts.Length switch
		{
			1 => new Thickness(parts[0], parts[0], parts[0], parts[0]),
			2 => new Thickness(parts[0], parts[1], parts[0], parts[1]),
			4 => new Thickness(parts[0], parts[1], parts[2], parts[3]),
			_ => throw new FormatException("Padding takes 1, 2 or 4 values.")
		};
	}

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
