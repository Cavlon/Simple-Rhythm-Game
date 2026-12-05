using Godot;
using System;

public partial class Note : Node2D
{
	Sprite2D headSprite;
	Sprite2D bodySprite;
	Sprite2D tailSprite;

	public bool longNote;
	public bool held;

	Vector2 notePos;
	int resetPosY;
	int receptorPosY;
	float bodyHeight;
	
	Color deadColour = new(0.4f, 0.4f, 0.4f, 0.75f);

	int scrollSpeed;
	GameplaySettings _gameSettings;

	// Called when the node enters the scene tree for the first time.
	public void Initialise(int _resetPosY, int _receptorPosY)
	{
		scrollSpeed = DataManager.GameplaySettings.scrollSpeed;
		resetPosY = _resetPosY;
		receptorPosY = _receptorPosY;

		headSprite = GetNode<Sprite2D>("HeadSprite");
		bodySprite = GetNode<Sprite2D>("BodySprite");
		tailSprite = GetNode<Sprite2D>("TailSprite");

		bodyHeight = bodySprite.Texture.GetHeight();
		
		Disable();
	}

    public override void _Process(double delta)
    {

		if (held) {
			if (notePos.Y == receptorPosY) {
				tailSprite.GlobalPosition = new Vector2(GlobalPosition.X, tailSprite.GlobalPosition.Y + scrollSpeed * (float)delta);

				bodySprite.Position = new Vector2(0, tailSprite.Position.Y * 0.5f);
				bodySprite.Scale = new Vector2(bodySprite.Scale.X, tailSprite.Position.Y / bodyHeight);	
			} else {
				notePos.Y += scrollSpeed * (float)delta;
				if (notePos.Y > receptorPosY) {
					float diff = notePos.Y - receptorPosY;
					notePos.Y = receptorPosY;

					tailSprite.GlobalPosition = new Vector2(GlobalPosition.X, tailSprite.GlobalPosition.Y + diff);

					bodySprite.Position = new Vector2(0, tailSprite.Position.Y * 0.5f);
					bodySprite.Scale = new Vector2(bodySprite.Scale.X, tailSprite.Position.Y / bodyHeight);
				}
			}

		} else {
			notePos.Y += scrollSpeed * (float)delta;
		}

		if (notePos.Y + tailSprite.GlobalPosition.Y >= resetPosY) {
			Disable();
			return;
		}
		
		Position = notePos;
    }

	public void Spawn(int spawnPosX, float startPosY, float endPosY, Texture2D noteTexture) {
		Visible = true;
		Modulate = Colors.White;

		notePos.X = spawnPosX;
		notePos.Y = startPosY;
		Position = notePos;

		headSprite.Texture = noteTexture;
		held = false;

		if (endPosY == 0) {
			longNote = false;
			bodySprite.Visible = false;
			tailSprite.Visible = false;

			bodySprite.Position = Vector2.Zero;
			tailSprite.Position = Vector2.Zero;
		} else {
			longNote = true;
			bodySprite.Visible = true;
			tailSprite.Visible = true;

			tailSprite.GlobalPosition = new Vector2(GlobalPosition.X, GlobalPosition.Y-endPosY);

			bodySprite.Position = new Vector2(0, tailSprite.Position.Y * 0.5f);
			bodySprite.Scale = new Vector2(bodySprite.Scale.X, tailSprite.Position.Y / bodyHeight);
		}
		SetProcess(true);
	}

	public void Disable() {
		Visible = false;
		SetProcess(false);
	}

	public void Kill() {
		Modulate = deadColour;
	}
}
