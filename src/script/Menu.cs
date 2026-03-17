using Godot;
using System;

public partial class Menu : Level
{
    [Export] Label ScoreLabel;
    void Play()
    {
        levelManager.LoadLevel(StandardScenes.Game);
    }
    void Options()
    {
        levelManager.LoadLevel(StandardScenes.Options);
    }
    void Exit()
    {
        GD.PrintT(levelManager);
        Globals.GameManager.Exit();
    }
    // public override void _Ready()
    // {
    //     base._Ready();
    // }

}

