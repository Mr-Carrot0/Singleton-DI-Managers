using Godot;
using System;

public partial class GameManagerClass : Node
{
    readonly StringName ScorePath = new("user://highscore.float");
    float HighScore;
    public void SetHighScore(float score)
    {
        if (score < HighScore)
        {
            HighScore = score;

            FileAccess file = FileAccess.Open(ScorePath, FileAccess.ModeFlags.Write);
            file.StoreFloat(HighScore);
            file.Close();
        }
    }
    public void ResetScore()
    {
        FileAccess file = FileAccess.Open(ScorePath, FileAccess.ModeFlags.Write);
        // file.StoreFloat(HighScore);
        file.Close();

    }
    public override void _Ready()
    {
        Globals.GameManager = this;

        FileAccess file = FileAccess.Open(ScorePath, FileAccess.ModeFlags.Read);
        if (file != null)
        {
            HighScore = Mathf.Min(Mathf.Inf, file.GetFloat());
            file.Close();
        }
        // else
        // {
        //     SetHighscore(Mathf.Inf);
        // }
    }

    public void Exit()
    {
        GetTree().Quit();
    }

}