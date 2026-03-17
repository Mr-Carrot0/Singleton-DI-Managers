using Godot;
using System;

public sealed class Globals
{
    private static GameManagerClass _gameManager;
    public static GameManagerClass GameManager
    {
        get
        {
            return _gameManager;
        }
        set
        {
            // only first assignment overrwrites instance
            _gameManager ??= value;
        }
    }
    public static class Defers
    {
        public readonly struct STR
        {
            public static StringName AddChild { get; } = new("add_child");
            public static StringName AddSibling { get; } = new("add_sibling");
        }

        public static void AddSibling(Node node, Node sibling, bool forceReadableName = false)
        {
            node.CallDeferred(STR.AddSibling, sibling, forceReadableName);
        }
        public static void AddChild(Node node, Node child, bool forceReadableName = false)
        {
            node.CallDeferred(STR.AddChild, child, forceReadableName);
        }
    }


    public readonly struct Paths
    {
        public static StringName Game =/**/new("res://src/scene/game.tscn");
        public static StringName Menu =/**/new("res://src/scene/menu.tscn");
        public static StringName Options = new("res://src/scene/options.tscn");
        public static StringName Main =/**/new("res://src/scene/main.tscn");
    }
}