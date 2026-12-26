// This file is part of the Beryl Game Engine.
// Licensed under the MIT license. (https://github.com/Beryl-Engine/Beryl/blob/main/LICENSE)

using Beryl.Editor.Rendering;
using Beryl.GUI.Layouts;
using Beryl.GUI.Widgets;
using Beryl.Math;
using Beryl.Rendering.Entities;
using Beryl.Rendering.Resources;
using Beryl.RHI.Resources;

namespace Beryl.Editor.UI;

internal sealed class SceneWindow : DockableWindow
{
	/// <inheritdoc/>
	public override string Title { get; } = "Scene";

	/// <inheritdoc/>
	public override Texture Icon { get; } = Icons.Landscape;

	private readonly FlyController flyController;
	private readonly TextureDisplay sceneView;
	private readonly EditorGrid grid = new();

	private int width = 1;
	private int height = 1;
	private bool isPlaying;

	public SceneWindow()
	{
		flyController = new()
		{
			Name = "Scene Window Camera"
		};

		BerylEditor.PlayStateChanged += OnPlayStateChanged;
		OnPlayStateChanged(BerylEditor.PlayState);

		Texture view = new(width, height, TextureFormat.RGBA8);
		flyController.Camera.Target = view;

		sceneView = new TextureDisplay()
		{
			Texture = view,
			HorizontalSizePolicy = SizePolicy.Expanding,
			VerticalSizePolicy = SizePolicy.Expanding
		};

		Content.Layout = new ListLayout(ListLayout.ListDirection.Vertical, 5f)
		{
			HorizontalAlignment = ListLayout.AxisAlignment.Stretch
		};

		Widget toolbar = new()
		{
			Name = "toolbar",
			PreferredSize = new(0, 34),
			HorizontalSizePolicy = SizePolicy.Expanding,
			VerticalSizePolicy = SizePolicy.Fixed,
			Layout = new ListLayout(ListLayout.ListDirection.Horizontal, 4f)
			{
				VerticalAlignment = ListLayout.AxisAlignment.Center
			}
		};

		Button playButton = new("Play");
		playButton.Pressed += () => BerylEditor.PlayState = PlayState.Playing;

		Button pauseButton = new("Pause");
		pauseButton.Pressed += () => BerylEditor.PlayState = PlayState.Paused;

		Button stopButton = new("Stop");
		stopButton.Pressed += () => BerylEditor.PlayState = PlayState.Stopped;

		toolbar.Children.Add(playButton);
		toolbar.Children.Add(pauseButton);
		toolbar.Children.Add(stopButton);

		Content.Children.Add(toolbar);
		Content.Children.Add(sceneView);
	}

	/// <inheritdoc/>
	public override void Update()
	{
		base.Update();

		if (!isPlaying)
		{
			grid.Queue();

			if (BerylEditor.CurrentSelection is BerylEditor.EntitySelection selection)
				Gizmos.DrawHandles(selection.Entity.Transform.Position, 1.25f);
		}

		Vector2 size = sceneView.Bounds.Size;
		int newWidth = (int)size.X;
		int newHeight = (int)size.Y;

		if (newWidth <= 0 || newHeight <= 0 || (newWidth == width && newHeight == height))
			return;

		width = newWidth;
		height = newHeight;

		Texture view = new(newWidth, newHeight, TextureFormat.RGBA8);
		flyController.Camera.Target = view;
		sceneView.Texture = view;
	}

	private void OnPlayStateChanged(PlayState playState)
	{
		isPlaying = playState == PlayState.Playing;
		flyController.Enabled = !isPlaying;
	}
}
