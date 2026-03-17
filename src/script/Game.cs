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
            // game over 
            // tell LevelManager to get us out 
            // switch scene to main menu
        }
    }

    public override void _Input(InputEvent @event)
    {
        if (@event is InputEventMouseButton btn && btn.ButtonIndex == MouseButton.Left)
        {
            // set highscore 
            Globals.GameManager.SetHighScore(ScoreTimer);
            // switch to main menu
            levelManager.LoadLevel(StandardScenes.MainMenu);
        }
    }

    public override void _Ready()
    {
        ScoreLabel ??= (Label)GetChildren()[0];
    }




}
