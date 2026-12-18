// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.Common;
using Beryl.GUI.Layouts;
using Beryl.Input;
using Beryl.Input.Devices;
using Beryl.Math;

namespace Beryl.GUI.Widgets;

public class LineEdit : Widget
{
	/// <summary> The text currently entered in this <see cref="LineEdit"/>. </summary>
	public string Text
	{
		get => field;
		set
		{
			field = value;
			CaretIndex = Mathematics.Clamp(caretIndex, 0, field.Length);
			TextChanged?.Invoke();
		}
	} = string.Empty;

	/// <summary> Text displayed when <see cref="Text"/> is empty. </summary>
	public string Placeholder { get; set; } = string.Empty;

	/// <summary> The position of the text caret within <see cref="Text"/>. </summary>
	public int CaretIndex
	{
		get => caretIndex;
		set => caretIndex = Mathematics.Clamp(value, 0, Text.Length);
	}

	/// <summary> Whether this <see cref="LineEdit"/> currently has keyboard focus. </summary>
	public bool IsFocused
	{
		get => isFocused;
		set
		{
			if (isFocused == value)
				return;

			isFocused = value;

			Keyboard? keyboard = input?.PrimaryKeyboard;

			if (isFocused)
			{
				if (keyboard != null)
					keyboard.CharacterTyped += OnCharacterTyped;

				CaretIndex = Text.Length;
				Focused?.Invoke();
			}
			else
			{
				if (keyboard != null)
					keyboard.CharacterTyped -= OnCharacterTyped;

				Unfocused?.Invoke();
			}
		}
	}

	/// <summary> Called when <see cref="Text"/> changes. </summary>
	public event Action? TextChanged;

	/// <summary> Called when the user presses enter while focused. </summary>
	public event Action? Submitted;

	/// <summary> Called when this <see cref="LineEdit"/> gains focus. </summary>
	public event Action? Focused;

	/// <summary> Called when this <see cref="LineEdit"/> loses focus. </summary>
	public event Action? Unfocused;

	private readonly InputModule? input = ModuleManager.GetModule<InputModule>();

	private int caretIndex;
	private bool isFocused;
	private bool wasPrimaryDown;

	public LineEdit() { }
	public LineEdit(string text) => Text = text;

	/// <inheritdoc/>
	protected override SizeRequest MeasureContent(Vector2 availableSize)
	{
		string content = string.IsNullOrEmpty(Text) ? Placeholder : Text;
		float width = Mathematics.Max(MeasureTextWidth(content), 40);
		float height = Font.Default.LineHeight > 0 ? Font.Default.LineHeight : Font.Default.Size;

		return SizeRequest.FromContent(new(width, height));
	}

	/// <inheritdoc/>
	public override void Update()
	{
		base.Update();

		bool isPrimaryDown = CursorProvider.IsPrimaryDown;
		if (isPrimaryDown && !wasPrimaryDown)
		{
			if (Bounds.Contains(CursorProvider.Position.X, CursorProvider.Position.Y))
			{
				IsFocused = true;
				CaretIndex = GetCaretIndexAt(CursorProvider.Position.X);
			}
			else
			{
				IsFocused = false;
			}
		}

		wasPrimaryDown = isPrimaryDown;

		if (!IsFocused)
			return;

		Keyboard? keyboard = input?.PrimaryKeyboard;
		if (keyboard == null)
			return;

		if (keyboard.IsKeyPressed(Keyboard.Key.Backspace))
			Backspace();

		if (keyboard.IsKeyPressed(Keyboard.Key.Delete))
			Delete();

		if (keyboard.IsKeyPressed(Keyboard.Key.Left))
			CaretIndex--;

		if (keyboard.IsKeyPressed(Keyboard.Key.Right))
			CaretIndex++;

		if (keyboard.IsKeyPressed(Keyboard.Key.Home))
			CaretIndex = 0;

		if (keyboard.IsKeyPressed(Keyboard.Key.End))
			CaretIndex = Text.Length;

		if (keyboard.IsKeyPressed(Keyboard.Key.Enter))
		{
			Submitted?.Invoke();
			IsFocused = false;
		}

		if (keyboard.IsKeyPressed(Keyboard.Key.Escape))
			IsFocused = false;
	}

	/// <inheritdoc/>
	public override void Draw(PaintEngine pEngine)
	{
		base.Draw(pEngine);

		Rect content = Style.Padding.Deflate(Bounds);
		if (content.Size.X <= 0 || content.Size.Y <= 0)
			return;

		Font font = Font.Default;
		string display = string.IsNullOrEmpty(Text) ? Placeholder : Text;
		Color color = string.IsNullOrEmpty(Text) ? Style.Color * 0.5f : Style.Color;
		float scroll = IsFocused ? GetScrollOffset(content) : 0;

		if (!string.IsNullOrEmpty(display))
		{
			Rect layout = font.MeasureLayoutBounds(display);
			float x = content.Position.X - scroll;
			float y = content.Position.Y + (content.Size.Y - layout.Size.Y) * 0.5f - layout.Position.Y;

			pEngine.DrawText(display, new Vector2(x, y), color, font, font.Size, Style.FontWeight);
		}

		if (!IsFocused)
			return;

		float caretX = content.Position.X + MeasureTextWidth(Text[..CaretIndex]) - scroll;
		caretX = Mathematics.Clamp(caretX, content.Position.X, content.Position.X + content.Size.X - 1);

		pEngine.DrawRect(new Rect(caretX, content.Position.Y + 2, 1, Mathematics.Max(0, content.Size.Y - 4)), Style.Color);
		pEngine.DrawRectOutline(Bounds, Color.FromHex("#2297f3"), 1);
	}

	private void Insert(char character)
	{
		Text = Text.Insert(CaretIndex, character.ToString());
		CaretIndex++;
	}

	private void OnCharacterTyped(char character)
	{
		if (!IsFocused || char.IsControl(character))
			return;

		Insert(character);
	}

	private void Backspace()
	{
		if (CaretIndex <= 0)
			return;

		int index = CaretIndex - 1;
		Text = Text.Remove(index, 1);
		CaretIndex = index;
	}

	private void Delete()
	{
		if (CaretIndex >= Text.Length)
			return;

		Text = Text.Remove(CaretIndex, 1);
	}

	private int GetCaretIndexAt(float x)
	{
		Rect content = Style.Padding.Deflate(Bounds);
		float localX = x - content.Position.X + GetScrollOffset(content);
		int index = 0;
		float closest = float.MaxValue;

		for (int i = 0; i <= Text.Length; i++)
		{
			float distance = Mathematics.Abs(MeasureTextWidth(Text[..i]) - localX);
			if (distance >= closest)
				continue;

			closest = distance;
			index = i;
		}

		return index;
	}

	private float GetScrollOffset(Rect content) => Mathematics.Max(0, MeasureTextWidth(Text[..CaretIndex]) - content.Size.X);

	private static float MeasureTextWidth(string text)
	{
		float width = 0;

		foreach (char character in text)
		{
			if (Font.Default.Glyphs.TryGetValue(character, out FontGlyph glyph))
				width += glyph.Advance;
		}

		return width;
	}
}
