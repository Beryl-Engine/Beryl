// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.Common.Resources;
using Beryl.Common.Resources.DefaultProvider;
using Beryl.Math;

namespace Beryl.GUI.Styles;

public record struct Rule(string Selector, StyleDeclarations Declarations);

public class StyleSheet : Resource
{
	/// <summary> Default engine <see cref="StyleSheet"/>. </summary>
	public static StyleSheet Default { get; internal set; } = null!;

	/// <summary> Every style <see cref="Rule"/> that makes up this <see cref="StyleSheet"/>. </summary>
	public List<Rule> Rules { get; set; } = new();
}

[ResourceLoader]
internal sealed class StyleSheetLoader : ResourceLoader<StyleSheet>
{
	/// <inheritdoc/>
	public override StyleSheet? LoadResource(byte[] data, string? name = null) => new()
	{
		Rules = new()
		{
			new Rule("Widget", new StyleDeclarations()
			{
				Background = Color.White
			})
		}
	};
}
