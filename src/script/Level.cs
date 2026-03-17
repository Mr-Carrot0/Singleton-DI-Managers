using Godot;
using System;

public partial class Level : Control
{
    public LevelManager levelManager;
    public Level InjectLevelManager(LevelManager levelManager)
    {
        // Level lvl = new();
        this.levelManager = levelManager;
        return this;
    }

}

