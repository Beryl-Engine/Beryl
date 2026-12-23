// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.GUI.Widgets;

namespace Beryl.Editor.PropertyEditors;

[PropertyEditor]
internal sealed class FloatPropertyEditor : PropertyEditor<float>
{
	/// <inheritdoc/>
	public override Widget BuildPropertyEditor(float value, Action<float> setter)
	{
		LineEdit lineEdit = new(value.ToString());
		lineEdit.TextChanged += () =>
		{
			if (float.TryParse(lineEdit.Text, out float parsed))
				setter(parsed);
		};

		string lastValid = value.ToString();
		lineEdit.Submitted += () =>
		{
			if (float.TryParse(lineEdit.Text, out float parsed))
				lastValid = lineEdit.Text;
			else
				lineEdit.Text = lastValid;
		};

		return lineEdit;
	}
}
