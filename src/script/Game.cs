using Godot;
using System;

public partial class Game : Level
{
    [Export] Label ScoreLabel;
    float ScoreTimer = 10f;

    public override void _Process(double delta)
    {
        if (ScoreTimer > 0)
        {
            ScoreTimer -= (float)delta;
            ScoreLabel.Text = $"{ScoreTimer}";
        }
        else
        {
            // game over, igore timer
            levelManager.LoadLevel(StandardScenes.MainMenu);
        }
    }

    public override void _Input(InputEvent @event)
    {
        if (@event is InputEventMouseButton btn && btn.ButtonIndex == MouseButton.Left)
        {
            Globals.Game.SetHighScore (ScoreTimer);
            levelManager.LoadLevel(StandardScenes.MainMenu);
        }
    }

    public override void _Ready()
    {
        ScoreLabel ??= (Label)GetChildren()[0];
    }




}
