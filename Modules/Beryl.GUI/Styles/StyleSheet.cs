// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.Common.Resources;
using Beryl.Common.Resources.DefaultProvider;
using Beryl.Common.Utility;
using System.Text;

namespace Beryl.GUI.Styles;

public record struct StyleRule(StyleSelector Selector, Style Declarations);

public class StyleSheet : Resource
{
	/// <summary> Default engine <see cref="StyleSheet"/>. </summary>
	public static StyleSheet Default { get; internal set; } = null!;

	/// <summary> Every <see cref="StyleRule"/> that makes up this <see cref="StyleSheet"/>. </summary>
	public List<StyleRule> Rules { get; set; } = new();
}

[ResourceLoader(".bss", Icon = "file_large.png")]
internal sealed class StyleSheetLoader : ResourceLoader<StyleSheet>
{
	/// <inheritdoc/>
	public override StyleSheet? LoadResource(byte[] data, string? name = null)
	{
		try
		{
			return new StyleSheet() { Rules = StyleSheetParser.Parse(Encoding.UTF8.GetString(data)) };
		}
		catch (FormatException ex)
		{
			BerylConsole.Exception(ex);
			return new();
		}
	}
}
