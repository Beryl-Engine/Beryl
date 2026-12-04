// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.Math;

namespace Beryl.GUI.Styles;

public record struct Rule(string Selector, StyleDeclarations Declarations);

public record StyleSheet
{
	/// <summary> Default engine <see cref="StyleSheet"/>. </summary>
	public static StyleSheet Default { get; } = new StyleSheet()
	{
		Rules = new()
		{
			new Rule("Widget", new StyleDeclarations()
			{
				Background = Color.White
			})
		}
	};

	/// <summary> Every style <see cref="Rule"/> that makes up this <see cref="StyleSheet"/>. </summary>
	public List<Rule> Rules { get; set; } = new();
}
