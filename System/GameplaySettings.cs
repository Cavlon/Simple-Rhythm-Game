using Godot;

[GlobalClass]
public partial class GameplaySettings : Resource
{
    [ExportGroup("Receptors")]
	[Export] public int receptorPosY = 270;
	[Export] public int hitOffset = 0;

    [ExportGroup("Notes")]
    [Export] public int scrollSpeed = 20;
    [Export] public int notePoolSize = 100;

    [ExportGroup("Judgements")]
    [Export] public float[] judgementWindows = [18f, 43f, 76f, 127f, 164f];
    [Export] public Color[] judgementColours = [Colors.White, new Color("e4b33e"), new Color("39CFB1"), new Color("43BACF"), new Color("FC6880")];
    [Export] public string[] judgementLabels = ["Marvelous", "Perfect", "Great", "Good", "Miss"];

    [ExportGroup("Process")]
    [Export] public int maxFps = 240;

    [ExportGroup("Misc.")]
    [Export] public int startTime = 2000;
    [Export] public int skipThresh = 1000;

    [ExportGroup("Debug")]
    [Export] public bool displayHitfield = false;
}
