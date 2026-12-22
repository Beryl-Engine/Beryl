// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using System.Text;
using System.Text.RegularExpressions;

namespace Beryl.GUI.Styles;

internal static partial class StyleSheetParser
{
	private const string DefineDirective = "#define";
	private static readonly Regex VariableReference = new(@"(?<![A-Za-z0-9_#])[A-Za-z_][A-Za-z0-9_]*(?![A-Za-z0-9_])", RegexOptions.Compiled);

	public static List<StyleRule> Parse(string source)
	{
		string text = StripComments(source);
		Dictionary<string, string> variables = ParseDefines(ref text);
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

			var declarations = ParseDeclarations(text, open + 1, close, variables);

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

	private static Dictionary<string, string> ParseDefines(ref string text)
	{
		var variables = new Dictionary<string, string>(StringComparer.Ordinal);
		string[] lines = text.Split('\n');
		int lineStart = 0;

		for (int lineIndex = 0; lineIndex < lines.Length; lineIndex++)
		{
			string line = lines[lineIndex];
			string trimmed = line.Trim();
			int leading = line.Length - line.TrimStart().Length;

			if (!trimmed.StartsWith(DefineDirective, StringComparison.Ordinal) || (trimmed.Length > DefineDirective.Length && !char.IsWhiteSpace(trimmed[DefineDirective.Length])))
			{
				lineStart += line.Length + 1;
				continue;
			}

			int cursor = DefineDirective.Length;
			while (cursor < trimmed.Length && char.IsWhiteSpace(trimmed[cursor]))
				cursor++;

			int nameStart = cursor;
			while (cursor < trimmed.Length && (char.IsLetterOrDigit(trimmed[cursor]) || trimmed[cursor] == '_'))
				cursor++;

			if (cursor == nameStart || (!char.IsLetter(trimmed[nameStart]) && trimmed[nameStart] != '_'))
				throw Error(text, lineStart + leading + nameStart, "Expected variable name after '#define'.");

			string name = trimmed[nameStart..cursor];

			while (cursor < trimmed.Length && char.IsWhiteSpace(trimmed[cursor]))
				cursor++;

			if (cursor >= trimmed.Length)
				throw Error(text, lineStart + leading + nameStart, $"Variable '{name}' is missing a value.");

			variables[name] = trimmed[cursor..].Trim();
			lines[lineIndex] = new string(' ', line.Length);
			lineStart += line.Length + 1;
		}

		text = string.Join('\n', lines);
		return variables;
	}

	private static Style ParseDeclarations(string text, int start, int end, Dictionary<string, string> variables)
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

				try
				{
					value = ExpandVariables(value, variables);
				}
				catch (FormatException e)
				{
					throw Error(text, pos, e.Message);
				}

				Apply(d, prop, value, text, pos);
			}

			pos = stop + 1;
		}

		return d;
	}

	private static string ExpandVariables(string value, Dictionary<string, string> variables)
	{
		if (variables.Count == 0)
			return value;

		return VariableReference.Replace(value, match => ExpandVariable(match.Value, variables, new HashSet<string>(StringComparer.Ordinal)));
	}

	private static string ExpandVariable(string name, Dictionary<string, string> variables, HashSet<string> stack)
	{
		if (!variables.TryGetValue(name, out string? replacement))
			return name;

		if (!stack.Add(name))
			throw new FormatException($"Circular style variable reference involving '{name}'.");

		try
		{
			return VariableReference.Replace(replacement, match => ExpandVariable(match.Value, variables, stack));
		}
		finally
		{
			stack.Remove(name);
		}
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
