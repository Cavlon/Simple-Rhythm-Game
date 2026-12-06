using Godot;
using System;
using System.Collections.Generic;

public partial class NoteManager : Node2D
{

	[Export] PackedScene noteScene;
	[Export] Node2D noteHolder;
	[Export] Texture2D[] noteTextures;
	[Export] Texture2D[] holdNoteTextures;

	GameplaySettings _gameSettings;
	StyleSettings _styleSettings;

	int scrollSpeed;

	int[] spawnPositions = new int[4];
	int endPosY;

	Queue<(int, QuaNote)>[] activeNotes = new Queue<(int, QuaNote)>[4];

	Note[] notePool;
	int poolInd = 0;
	int poolCount;

	[Signal]
    public delegate void NoteJudgedEventHandler(int judgement, int errorTime);

	public void Initialise(int screenHeight)
	{
		_gameSettings = DataManager.GameplaySettings;
		_styleSettings = DataManager.StyleSettings;

		scrollSpeed = _gameSettings.scrollSpeed;

		endPosY = (int)Position.Y + screenHeight*2;

		int paddedWidth = _styleSettings.playfieldWidth - _styleSettings.playfieldPadding * 2;

		int spacing = paddedWidth/5;
		int pos = -_styleSettings.playfieldWidth/2 + _styleSettings.playfieldPadding + spacing;
		for (int i = 0; i < 4; i++) {
			activeNotes[i] = [];
			spawnPositions[i] = pos;
			pos += spacing;
		}

		poolCount = _gameSettings.notePoolSize;
		notePool = new Note[poolCount];

		for (int i = 0; i < poolCount; i++) {
			Note note = noteScene.Instantiate<Note>();
			noteHolder.AddChild(note);
			note.Initialise(endPosY, screenHeight/2 - _gameSettings.receptorPosY);
			note.Scale = Vector2.One * _styleSettings.receptorScale;
			notePool[i] = note;
		}
	}

	public override void _Process(double delta)
	{
		for (int i = 0; i < 4; i++)
        {
            while (activeNotes[i].Count > 0)
            {
                (int, QuaNote) activeNote = activeNotes[i].Peek();
				Note note = notePool[activeNote.Item1];
				int error = MusicManager.Instance.songTime - activeNote.Item2.StartTime;

				if (!note.longNote) {
					if (error < _gameSettings.judgementWindows[^2]) 
                    	break;
				} else {
					if (!note.held) {
						if (error < _gameSettings.judgementWindows[^2]) 
                    		break;
					} else {
						error = MusicManager.Instance.songTime - activeNote.Item2.EndTime;
						if (error < _gameSettings.judgementWindows[^2]) 
                    		break;
					}
				}

				EmitSignal(SignalName.NoteJudged, _gameSettings.judgementWindows.Length-1, _gameSettings.judgementWindows[^1]);
                activeNotes[i].Dequeue();
                note.Kill();
                poolCount++;
            }
        }
	}

	public void SpawnNote(int lane, QuaNote noteData) {
		if (poolCount == 0) {
			GD.PrintErr("Note Pool Empty");
			return;
		}

		activeNotes[lane].Enqueue((poolInd, noteData));

		float endPosY = 0f;
		Texture2D noteTexture = noteTextures[lane];

		if (noteData.EndTime != 0) {
			endPosY = (noteData.EndTime - noteData.StartTime) * scrollSpeed / 1000f;
			noteTexture = holdNoteTextures[lane];
		}

		notePool[poolInd].Spawn(spawnPositions[lane], Position.Y, endPosY, noteTexture);

		poolInd = (poolInd + 1) % _gameSettings.notePoolSize;
		poolCount--;
	}

	public void DestroyNote(int lane) {
		if (activeNotes[lane].Count == 0) return;

		int poolIndex = activeNotes[lane].Dequeue().Item1;
		Note note = notePool[poolIndex];

		note.Disable();
		poolCount++;
	}

	public void LaneInputDown(int lane) {
		if (activeNotes[lane].Count == 0) return;

		(int, QuaNote) activeNote = activeNotes[lane].Peek();
		Note note = notePool[activeNote.Item1];

		int error = MusicManager.Instance.songTime - activeNote.Item2.StartTime;
		int dist = Math.Abs(error);

		if (!note.longNote) {
			for (int i = 0; i < _gameSettings.judgementWindows.Length; i++) {
				if (dist < _gameSettings.judgementWindows[i]) {
					EmitSignal(SignalName.NoteJudged, i, error);

					activeNotes[lane].Dequeue();
					note.Disable();
					poolCount++;
					return;
				}
			}
		} else {
			for (int i = 0; i < _gameSettings.judgementWindows.Length-1; i++) {
				if (dist < _gameSettings.judgementWindows[i]) {
					EmitSignal(SignalName.NoteJudged, i, error);
					note.held = true;
					return;
				}
			}

			if (dist < _gameSettings.judgementWindows[^1]) {
				EmitSignal(SignalName.NoteJudged, _gameSettings.judgementWindows.Length-1, error);

				activeNotes[lane].Dequeue();
				note.Kill();
				poolCount++;
			}
		}
	}

	public void LaneInputUp(int lane) {
		if (activeNotes[lane].Count == 0) return;

		(int, QuaNote) activeNote = activeNotes[lane].Peek();
		Note note = notePool[activeNote.Item1];

		if (!note.longNote || !note.held) return;

		int error = MusicManager.Instance.songTime - activeNote.Item2.EndTime;
		int dist = Math.Abs(error);

		for (int i = 0; i < _gameSettings.judgementWindows.Length; i++) {
			if (dist < _gameSettings.judgementWindows[i]) {
				EmitSignal(SignalName.NoteJudged, i, error);

				activeNotes[lane].Dequeue();
				note.Disable();
				poolCount++;
				return;
			}
		}

		EmitSignal(SignalName.NoteJudged, _gameSettings.judgementWindows.Length-1, -_gameSettings.judgementWindows[^1]);

		activeNotes[lane].Dequeue();
		note.Kill();
		poolCount++;
	}
}
