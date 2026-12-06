using Godot;
using System;

public partial class HitfieldVisualiser : Node2D
{

	GameplaySettings _gameSettings;
    StyleSettings _styleSettings;

    Color[] bandColours = [
        new Color(1.0f, 1.0f, 1.0f, 0.45f),
        new Color(1.0f, 1.0f, 0.0f, 0.35f),
        new Color(0.0f, 1.0f, 0.0f, 0.25f),
        new Color(0.0f, 0.0f, 1.0f, 0.15f),
        new Color(1.0f, 0.0f, 0.0f, 0.05f)
    ];

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_gameSettings = DataManager.GameplaySettings;
        _styleSettings = DataManager.StyleSettings;
		Position = new Vector2(0, -_gameSettings.hitOffset);
	}

	public override void _Draw()
    {
        if (!_gameSettings.displayHitfield) return;

        float scale = _gameSettings.scrollSpeed / 1000f;

        for (int i = -_gameSettings.judgementWindows.Length-1; i >= 0; i--) {
            float size = _gameSettings.judgementWindows[i] * scale;
            DrawRect(
                new Rect2(-_styleSettings.playfieldWidth/2, -size, _styleSettings.playfieldWidth, size * 2),
                bandColours[i]
            );
        }

        // 4. Draw the core receptor line right across the middle
        DrawLine(
            new Vector2(-_styleSettings.playfieldWidth/2, 0), 
            new Vector2(_styleSettings.playfieldWidth/2, 0), 
            Colors.Red, 
            2.0f
        );
    }
}
