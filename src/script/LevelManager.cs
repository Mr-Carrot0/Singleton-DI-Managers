using Godot;
using System;


public partial class LevelManager : Node
{
    [Export] GameManager gameManager;

    [Export] PackedScene DefaultScene;
    Level CurrentLevel;

    // [Export] PackedScene[] ExtraLevels;
    [Export] Godot.Collections.Array<PackedScene> ExtraLevels;
    Godot.Collections.Array<PackedScene> Levels;

    private LevelManager()
    {
        // GD.Print(DefaultScene);
        DefaultScene ??= GD.Load<PackedScene>("res://src/scene/menu.tscn");
        // GD.Print(DefaultScene);
        CurrentLevel = DefaultScene.Instantiate<Level>();
        // CurrentLevel.Set
    }
    public override void _EnterTree()
    {
        Levels = [
            GD.Load<PackedScene>(Globals.Paths.Menu),
            GD.Load<PackedScene>(Globals.Paths.Options),
            GD.Load<PackedScene>(Globals.Paths.Game),
            ];
    }
    public override void _Ready()
    {
        if (ExtraLevels != null)
        {
            Levels += ExtraLevels;
            ExtraLevels = null;
        }

        Globals.Defers.AddSibling(this, CurrentLevel.InjectLevelManager(this));
        // CurrentLevel.levelManager = this;
    }

    public void LoadLevel(StandardScenes scene)
    {
        Level Instance = Levels[(int)scene]
            .Instantiate<Level>().InjectLevelManager(this);
        // Node3D Instance = Scene.Instantiate<Node3D>();
        AddSibling(Instance);
        CurrentLevel.QueueFree();

        CurrentLevel = Instance;
    }

    // why did you explicitly want the lass type-safe option? 
    // To make us thing of array/pooling instead of GD.Load?
    public void LoadLevel(int levelIndex)
    {
        if (levelIndex < 0) return;

        Level Instance = Levels[levelIndex].Instantiate<Level>().InjectLevelManager(this);
        // Node3D Instance = Scene.Instantiate<Node3D>();
        AddSibling(Instance);
        CurrentLevel.QueueFree();

        CurrentLevel = Instance;
    }


    static StringName GetLevel(StandardScenes scene)
    {
        return scene switch
        {
            StandardScenes.MainMenu => Globals.Paths.Menu,
            StandardScenes.Game => Globals.Paths.Game,
            StandardScenes.Options => Globals.Paths.Options,
            _ => Globals.Paths.Menu
            // main.tscn is intentioally exluded to avoid recursion
        };
    }
}

public enum StandardScenes
{
    MainMenu,
    Options,
    Game,
}