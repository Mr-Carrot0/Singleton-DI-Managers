using Godot;
using System;

public partial class Menu : Level
{
    [Export] Label ScoreLabel;
    void OnPlay()
    {
        GD.PrintT(levelManager, Globals.Game);
        levelManager.LoadLevel(StandardScenes.Game);
    }
    void OnOptionsClick()
    {
        levelManager.LoadLevel(StandardScenes.Options);
    }
    void OnExit()
    {
       Globals.Game.Exit();
    }
    public override void _Ready()
    {
        ScoreLabel.Text += $"{Globals.Game.HighScore}";
    }

}

