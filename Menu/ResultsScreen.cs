using Godot;
using System.Collections.Generic;

public class Results {
    public float Error;
    public int MaxCombo;
    public float Accuracy;
	public int[] Counts;
	public List<Vector2> NoteErrors;
}

public partial class ResultsScreen : CanvasLayer, IInitialisable
{
	Results results;

	[Export] Control statsContainer;
	[Export] RichTextLabel[] judgementCounts;
	[Export] RichTextLabel gradeLabel;

	[Export] ScatterPlot chart;

	RichTextLabel accuracyLabel;
	RichTextLabel comboLabel;
	RichTextLabel errorLabel;

	(string, Color)[] gradeStyles = [("S", Colors.White), ("A", new Color("e4b33e")), ("B", new Color("39CFB1")), ("C", new Color("43BACF")), ("F", new Color("FC6880"))];
	float[] gradeThresholds = [99f, 95f, 90f, 80f, 0f];

	public void Init(object _results) {
		results = (Results)_results;
	}

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		accuracyLabel = statsContainer.GetNode<RichTextLabel>("AccuracyLabel");
		comboLabel = statsContainer.GetNode<RichTextLabel>("ComboLabel");
		errorLabel = statsContainer.GetNode<RichTextLabel>("ErrorLabel");

		results = SaveComponent.Load<Results>("user://results.json");

		accuracyLabel.Text = $"Accuracy: {results.Accuracy:0.#}%";
		comboLabel.Text = $"Max Combo: {results.MaxCombo}x";
		errorLabel.Text = $"Avg. Error: {results.Error:0.#}ms";

		for (int i = 0; i < judgementCounts.Length; i++) {
			judgementCounts[i].Text = results.Counts[i].ToString();
		}

		for (int i = 0; i < gradeThresholds.Length; i++) {
			if (results.Accuracy > gradeThresholds[i]) {
				gradeLabel.Text = gradeStyles[i].Item1;
				gradeLabel.Modulate = gradeStyles[i].Item2;
				break;
			}
		}

		SetBackground();

		chart.SetData(
			results.NoteErrors,
			new Vector2(0, results.NoteErrors[^1].X + 1000),
			new Vector2(-DataManager.GameplaySettings.judgementWindows[^1], DataManager.GameplaySettings.judgementWindows[^1])
		);
	}

	void SetBackground() {
		TextureRect background = GetNode<TextureRect>("Background");
		background.Texture = DataManager.Instance.backgroundTexture;
	}

	public override void _UnhandledInput(InputEvent @event)
    {
		if (@event is InputEventMouseMotion || @event.IsEcho())
            return;

		if (@event.IsActionPressed("ui_cancel") || @event.IsActionPressed("ui_accept")) {
			SceneManager.ChangeScene(SceneManager.Scene.SongSelect, 1f);
		}
    }
}
