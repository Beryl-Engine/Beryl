// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using System.Reflection;

using Beryl.Assemblies;
using Beryl.Common;
using Beryl.Common.Resources;
using Beryl.Common.Resources.DefaultProvider;
using Beryl.Editor.PropertyEditors;
using Beryl.Editor.ResourceEditors;
using Beryl.GUI.Layouts;
using Beryl.GUI.Widgets;
using Beryl.Rendering.Resources;
using Beryl.Scenes.Entities;
using Beryl.Serialization.Attributes;

namespace Beryl.Editor.UI;

internal sealed class InspectorWindow : DockableWindow
{
	/// <inheritdoc/>
	public override string Title { get; } = "Inspector";

	/// <inheritdoc/>
	public override Texture Icon { get; } = Icons.Magnify;

	public InspectorWindow()
	{
		Widget inspectorRoot = new()
		{
			IsVisible = false,
			HorizontalSizePolicy = SizePolicy.Expanding,
			VerticalSizePolicy = SizePolicy.Expanding,
			Layout = new ListLayout(ListLayout.ListDirection.Vertical, 0) { HorizontalAlignment = ListLayout.AxisAlignment.Stretch }
		};

		Content.Children.Add(inspectorRoot);

		BerylEditor.SelectionChanged += (selection) =>
		{
			inspectorRoot.Children.Clear();

			Widget? inspector = selection switch
			{
				BerylEditor.EntitySelection entitySelection => BuildInspector(entitySelection.Entity),
				BerylEditor.AssetSelection assetSelection => BuildResourceEditor(assetSelection.File),
				_ => null
			};

			inspectorRoot.IsVisible = inspector != null;

			if (inspector != null)
				inspectorRoot.Children.Add(inspector);
		};
	}

	// This is all very poorly performing and is mostly placeholder

	public static Widget BuildInspector(Entity entity)
	{
		Checkbox enableCheck = new() { IsChecked = entity.Enabled };
		enableCheck.Checked += () => entity.Enabled = true;
		enableCheck.Unchecked += () => entity.Enabled = false;

		LineEdit nameEdit = new()
		{
			Text = entity.Name,
			HorizontalSizePolicy = SizePolicy.Expanding
		};

		nameEdit.TextChanged += () => entity.Name = nameEdit.Text;

		Widget title = new()
		{
			Layout = new ListLayout(ListLayout.ListDirection.Horizontal, 5f) { VerticalAlignment = ListLayout.AxisAlignment.Center },
			HorizontalSizePolicy = SizePolicy.Expanding,
			Children =
			{
				new TextureDisplay(Icons.Cube) { PreferredSize = new(28, 28) },
				nameEdit,
				enableCheck
			}
		};

		Label transformLabel = new("Transform");
		transformLabel.Style.FontWeight = GUI.Styles.FontWeight.Bold;

		Widget transformEditor = new()
		{
			Layout = new ListLayout(ListLayout.ListDirection.Vertical, 5f) { VerticalAlignment = ListLayout.AxisAlignment.Center },
			HorizontalSizePolicy = SizePolicy.Expanding,
			Children =
			{
				transformLabel
			}
		};

		transformEditor.Children.Add(BuildInspector(entity.Transform));


		Widget inspector = new()
		{
			Layout = new ListLayout(ListLayout.ListDirection.Vertical, 5f),
			HorizontalSizePolicy = SizePolicy.Expanding,
			Children =
			{
				title,
				transformEditor
			}
		};

		return inspector;
	}

	public static Widget BuildInspector(object obj) => BuildInspector(obj, new HashSet<object>(ReferenceEqualityComparer.Instance), false, null);

	private static Widget BuildInspector(object obj, HashSet<object> visited, bool inline, Action? commit)
	{
		bool trackVisited = !obj.GetType().IsValueType;
		if (trackVisited && !visited.Add(obj))
		{
			return new Widget
			{
				Layout = new ListLayout(ListLayout.ListDirection.Horizontal, 5f),
				HorizontalSizePolicy = SizePolicy.Expanding
			};
		}

		try
		{
			List<(Widget Widget, bool IsNested)> propertyWidgets = new();

			foreach (PropertyInfo property in obj.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance))
			{
				if (!property.CanRead || property.GetIndexParameters().Length > 0)
					continue;

				if (property.GetCustomAttribute<DontSerializeAttribute>() != null)
					continue;

				if (!property.CanWrite && property.GetCustomAttribute<AlwaysSerializeAttribute>() == null)
					continue;

				object? value = property.GetValue(obj);
				if (value == null)
					continue;

				Action<object?> setValue = newValue =>
				{
					if (!property.CanWrite)
						return;

					property.SetValue(obj, newValue);
					commit?.Invoke();
				};

				Widget? propertyValue = BuildPropertyEditor(property, value, setValue);
				bool isNested = false;

				if (propertyValue == null)
				{
					if (!IsNestedObject(property.PropertyType))
						continue;

					propertyValue = BuildInspector(value, visited, value.GetType().IsValueType, () =>
					{
						if (!property.CanWrite)
							return;

						property.SetValue(obj, value);
						commit?.Invoke();
					});
					if (propertyValue.Children.Count == 0)
						continue;

					isNested = true;
				}

				propertyWidgets.Add((BuildPropertyRow(property.Name, propertyValue), isNested));
			}

			Widget inspector = new()
			{
				Layout = new ListLayout(inline && propertyWidgets.All(w => !w.IsNested) ? ListLayout.ListDirection.Horizontal : ListLayout.ListDirection.Vertical, 5f) { VerticalAlignment = ListLayout.AxisAlignment.Center },
				HorizontalSizePolicy = SizePolicy.Expanding
			};

			foreach (var propertyWidget in propertyWidgets)
				inspector.Children.Add(propertyWidget.Widget);

			return inspector;
		}
		finally
		{
			if (trackVisited)
				visited.Remove(obj);
		}
	}

	private static Widget BuildPropertyRow(string name, Widget valueWidget)
	{
		valueWidget.HorizontalSizePolicy = SizePolicy.Maximum;

		Label nameLabel = new(name)
		{
			HorizontalSizePolicy = SizePolicy.Expanding
		};

		return new Widget
		{
			Layout = new ListLayout(ListLayout.ListDirection.Horizontal, 5f) { VerticalAlignment = ListLayout.AxisAlignment.Center },
			HorizontalSizePolicy = SizePolicy.Expanding,
			Children =
			{
				nameLabel,
				valueWidget
			}
		};
	}

	private static bool IsNestedObject(Type type) => !type.IsPrimitive && !type.IsEnum && type != typeof(string) && type != typeof(decimal);

	private static Widget? BuildPropertyEditor(PropertyInfo property, object value, Action<object?> setValue)
	{
		Type? propertyEditorType = GetPropertyEditorType(property.PropertyType);
		if (propertyEditorType == null)
			return null;

		object? propertyEditor = Activator.CreateInstance(propertyEditorType);
		if (propertyEditor == null)
			return null;

		MethodInfo? buildMethod = propertyEditorType.GetMethod(nameof(PropertyEditor<object>.BuildPropertyEditor));
		if (buildMethod == null)
			return null;

		Delegate typedSetter = CreateTypedSetter(property.PropertyType, setValue);
		return buildMethod.Invoke(propertyEditor, new object?[] { value, typedSetter }) as Widget;
	}

	private static Delegate CreateTypedSetter(Type type, Action<object?> setValue)
	{
		MethodInfo method = typeof(InspectorWindow).GetMethod(nameof(CreateTypedSetterCore), BindingFlags.Static | BindingFlags.NonPublic)!.MakeGenericMethod(type);
		return (Delegate)method.Invoke(null, new object?[] { setValue })!;
	}

	private static Action<T> CreateTypedSetterCore<T>(Action<object?> setValue) => value => setValue(value);

	private static Type? GetPropertyEditorType(Type propertyType)
	{
		for (Type? type = propertyType; type != null && type != typeof(object); type = type.BaseType)
		{
			foreach (var assembly in Reflection.GameAssemblies)
			{
				foreach (Type candidate in assembly.Types)
				{
					if (!candidate.IsClass || candidate.IsAbstract || candidate.IsGenericTypeDefinition || candidate.GetCustomAttribute<PropertyEditorAttribute>() == null)
						continue;

					for (Type? baseType = candidate.BaseType; baseType != null; baseType = baseType.BaseType)
					{
						if (baseType.IsGenericType && baseType.GetGenericTypeDefinition() == typeof(PropertyEditor<>) && baseType.GetGenericArguments()[0] == type)
							return candidate;
					}
				}
			}
		}

		return null;
	}

	private static Widget? BuildResourceEditor(Beryl.Common.Resources.FileInfo file)
	{
		Type? resourceType = GetResourceType(file);
		if (resourceType == null)
			return null;

		MethodInfo? getResource = typeof(IResourceProvider).GetMethod(nameof(IResourceProvider.GetResource));
		if (getResource == null)
			return null;

		object? resource = getResource.MakeGenericMethod(resourceType).Invoke(Application.ResourceProvider, [file.Path + file.Name]);
		if (resource == null)
			return null;

		Type? editorType = GetResourceEditorType(resourceType);
		if (editorType == null)
			return null;

		object? editor = Activator.CreateInstance(editorType);
		if (editor == null)
			return null;

		MethodInfo? buildMethod = editorType.GetMethod(nameof(ResourceEditor<Resource>.BuildResourceEditor));
		return buildMethod?.Invoke(editor, [resource]) as Widget;
	}

	private static Type? GetResourceType(Beryl.Common.Resources.FileInfo file)
	{
		string extension = Path.GetExtension(file.Name);

		foreach (var assembly in Reflection.GameAssemblies)
		{
			foreach (Type loaderType in assembly.Types)
			{
				if (!loaderType.IsClass || loaderType.IsAbstract || loaderType.GetCustomAttribute<ResourceLoaderAttribute>(inherit: false) is not { } attribute)
					continue;

				if (!attribute.Extensions.Any(e => string.Equals(e, extension, StringComparison.OrdinalIgnoreCase)))
					continue;

				for (Type? baseType = loaderType; baseType != null; baseType = baseType.BaseType)
				{
					if (baseType.IsGenericType && baseType.GetGenericTypeDefinition() == typeof(ResourceLoader<>))
						return baseType.GetGenericArguments()[0];
				}
			}
		}

		return null;
	}

	private static Type? GetResourceEditorType(Type resourceType)
	{
		for (Type? type = resourceType; type != null && type != typeof(object); type = type.BaseType)
		{
			foreach (var assembly in Reflection.GameAssemblies)
			{
				foreach (Type candidate in assembly.Types)
				{
					if (!candidate.IsClass || candidate.IsAbstract || candidate.IsGenericTypeDefinition || candidate.GetCustomAttribute<ResourceEditorAttribute>() == null)
						continue;

					for (Type? baseType = candidate.BaseType; baseType != null; baseType = baseType.BaseType)
					{
						if (baseType.IsGenericType && baseType.GetGenericTypeDefinition() == typeof(ResourceEditor<>) && baseType.GetGenericArguments()[0] == type)
							return candidate;
					}
				}
			}
		}

		return null;
	}
}
