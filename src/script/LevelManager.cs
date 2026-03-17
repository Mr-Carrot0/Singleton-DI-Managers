using Godot;
using System;


public partial class LevelManager : Node
{
    [Export] GameManagerClass gameManager;

    [Export] PackedScene DefaultScene;
    Level CurrentLevel;

    [Export] PackedScene[] Levels;

    private LevelManager()
    {
        // GD.Print(DefaultScene);
        DefaultScene ??= GD.Load<PackedScene>("res://src/scene/menu.tscn");
        // GD.Print(DefaultScene);
        CurrentLevel = DefaultScene.Instantiate<Level>();
        // CurrentLevel.Set
    }
    public override void _Ready()
    {
        Globals.Defers.AddSibling(this, CurrentLevel.InjectLevelManager(this));
        // CurrentLevel.levelManager = this;
    }

    // public void LoadLevel(StringName path/* , params Variant[] @args */)
    // {
    //     Level Instance = GD.Load<PackedScene>(path)
    //         .Instantiate<Level>().InjectLevelManager(this);
    //     // Node3D Instance = Scene.Instantiate<Node3D>();
    //     AddSibling(Instance);
    //     CurrentLevel?.QueueFree();

    //     CurrentLevel = Instance;
    // }
    public void LoadLevel(StandardScenes scene)
    {
        Level Instance = GD.Load<PackedScene>(GetLevel(scene))
            .Instantiate<Level>().InjectLevelManager(this);
        // Node3D Instance = Scene.Instantiate<Node3D>();
        AddSibling(Instance);
        CurrentLevel.QueueFree();

        CurrentLevel = Instance;
    }

    // why did you explicitly want the lass type-safe option? To make us thing of array/pooling insead of Load?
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