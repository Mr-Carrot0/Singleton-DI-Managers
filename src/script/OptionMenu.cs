using Godot;
using System;

public partial class OptionMenu : Level
{
    void Back()
    {
        levelManager.LoadLevel(0);
    }
    void ClearHigh()
    {
        Globals.Game.ResetHighScore();
    }
}
