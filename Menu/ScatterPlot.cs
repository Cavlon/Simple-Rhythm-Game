using Godot;
using System.Collections.Generic;

public partial class ScatterPlot : Control
{
    [Export] Color backgroundColour;
    [Export] Vector2 xPadding;
    [Export] Vector2 yPadding;
    [Export] float pointRadius = 1f;

	List<Vector2> points = [];
    Vector2 min;
	Vector2 max;
    Vector2 span;

    GameplaySettings _gameSettings;

    public override void _Ready()
    {
        _gameSettings = DataManager.GameplaySettings;
    }

    public void SetData(List<Vector2> dataPoints, Vector2? xRange = null, Vector2? yRange = null) {
        points = dataPoints;

		min = max = Vector2.Zero;

        if (xRange == null || yRange == null) {
            min = max = points[0];

            for (int i = 1; i < points.Count; i++)
            {
                Vector2 point = points[i];
                if (xRange == null) {
                    if (point.X < min.X) min.X = point.X;
                    else if (point.X > max.X) max.X = point.X;
                }

                if (yRange == null) {
                    if (point.Y < min.Y) min.Y = point.Y;
                    else if (point.Y > max.Y) max.Y = point.Y;
                }
            }
        }

        if (xRange is Vector2 x) { min.X = x.X; max.X = x.Y; }
        if (yRange is Vector2 y) { min.Y = y.X; max.Y = y.Y; }

        span = max - min;

        QueueRedraw();
    }

    public override void _Draw()
    {
        DrawRect(new Rect2(xPadding.X, yPadding.X, Size.X - xPadding.X - xPadding.Y, Size.Y - yPadding.X - yPadding.Y), backgroundColour);

        for (int i = _gameSettings.judgementWindows.Length-1; i > 0; i--) {
            float lower = _gameSettings.judgementWindows[i-1];
            float higher = _gameSettings.judgementWindows[i];
            Color colour = new(_gameSettings.judgementColours[i], 0.3f);
            DrawBand(new Vector2(lower, higher), colour, (false, true));
            DrawBand(new Vector2(-higher, -lower), colour, (true, false));
        }
        
        DrawBand(new Vector2(-_gameSettings.judgementWindows[0], _gameSettings.judgementWindows[0]), new Color(Colors.White, 0.3f), (true, true));

        float midY = DataToPixel(Vector2.Zero).Y;
        DrawLine(new Vector2(xPadding.X, midY), new Vector2(Size.X - xPadding.Y, midY), new Color(Colors.White, 0.4f), 2);

        foreach (Vector2 point in points) {
            Color pointColour = Colors.White;

            float abs = Mathf.Abs(point.Y);
            for (int i = 0; i < _gameSettings.judgementWindows.Length; i++) {
                if (abs <= _gameSettings.judgementWindows[i]) {
                    pointColour = _gameSettings.judgementColours[i];
                    break;
                }
            }

            DrawCircle(DataToPixel(point), pointRadius, pointColour);
        }

        Font font = GetThemeDefaultFont();
        int fontSize = 12;
        Color labelColor = new(Colors.White, 0.6f);

        float[] labelValues = [-_gameSettings.judgementWindows[4], -_gameSettings.judgementWindows[1], 0, _gameSettings.judgementWindows[1], _gameSettings.judgementWindows[4]];
        foreach (float val in labelValues) {
            DrawYLabel(val, font, fontSize, labelColor);
        }
    }

    void DrawBand(Vector2 yRange, Color color, (bool, bool) borders = default) {
        Vector2 pixelYRange = new(DataToPixel(Vector2.Down * yRange.X).Y, DataToPixel(Vector2.Down * yRange.Y).Y);
        DrawRect(new Rect2(xPadding.X, pixelYRange.Y, Size.X - xPadding.X - xPadding.Y, pixelYRange.X - pixelYRange.Y), color);

        if (borders.Item1) DrawLine(new Vector2(xPadding.X, pixelYRange.X-1), new Vector2(Size.X-xPadding.Y, pixelYRange.X-1), color, 2);
        if (borders.Item2) DrawLine(new Vector2(xPadding.X, pixelYRange.Y+1), new Vector2(Size.X-xPadding.Y, pixelYRange.Y+1), color, 2);
    }

    void DrawYLabel(float yValue, Font font, int fontSize, Color textColour) {
        float yPixel = DataToPixel(new Vector2(0, yValue)).Y;
        string text = Mathf.RoundToInt(yValue).ToString();

        float padding = xPadding.X - 7;
        Vector2 pos = new(0f, yPixel + (font.GetAscent(fontSize) - font.GetDescent(fontSize)) * 0.5f);

        DrawString(
            font,
            pos,
            text,
            HorizontalAlignment.Right,
            width: padding,
            fontSize: fontSize,
            modulate: textColour
        );
    }

    Vector2 DataToPixel(Vector2 point, bool invert = false) {
        Vector2 normalised = (point - min) / span;
        if (!invert) normalised.Y = 1 - normalised.Y;
        return normalised * new Vector2(Size.X - xPadding.X - xPadding.Y, Size.Y - yPadding.X - yPadding.Y) + new Vector2(xPadding.X, yPadding.X);
    }
}
