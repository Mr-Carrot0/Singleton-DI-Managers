using Godot;
using System;

public partial class GameManager : Node
{
    readonly StringName ScorePath = new("user://highscore.float");
    void AddChild(Node node) { }
    public float HighScore
    {
        get
        {
            return highScore;
        }
    }
    float highScore;
    public void SetHighScore(float score)
    {

        if (score < highScore)
        {
            highScore = score;

        }
    }
    public void ResetHighScore()
    {
        highScore = Mathf.Inf;
    }
    public override void _Ready()
    {
        Globals.Game = this;

        FileAccess file = FileAccess.Open(ScorePath, FileAccess.ModeFlags.Read);
        if (file != null)
        {
            highScore = Mathf.Min(Mathf.Inf, file.GetFloat());
            file.Close();
        }
        else
        {
            highScore = Mathf.Inf;
        }
    }

    public void Exit()
    {
        // save highscore
        FileAccess file = FileAccess.Open(ScorePath, FileAccess.ModeFlags.Write);
        file.StoreFloat(highScore);
        file.Close();
        GetTree().Quit();
    }
    // save in case of alt+f4
    public override void _ExitTree()
    {
        Exit();
    }

}