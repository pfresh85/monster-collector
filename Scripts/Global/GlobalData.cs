using Godot;
using Godot.Collections;
using System;

public partial class GlobalData : Node
{
    public enum Monster
    {
        SPARCHU,
        ATROX,
        JACANA,
        CINDRILL,
        CLEAF,
        DRAEM,
        FINIETTE,
        FINSTA,
        FRIOLERA,
        GULFIN,
        IVIERON,
        LARVEA,
        PLUMA,
        PLUMETTE,
        POUCH,
        VULKEO
    }

    public enum Element
    {
        FIRE,
        WATER,
        PLANT
    }

    public enum Attack
    {
        CLAW,
        FIRE,
        ICE,
        WATER,
        HEAL,
        EXPLOSION
    }

    public enum MenuState
    {
        MAIN,
        ATTACK,
        DEFEND,
        SWAP,
        CATCH,
        SELECT
    }

    public enum CharacterStyle
    {
        CHARACTER,
        BLOND,
        PLAYER,
        GREEN,
        FIRE,
        GRASS,
        ICE,
        PURPLE,
        STRAW,
        BOY,
        GIRL
    }

    public enum Location
    {
        OVERWORLD,
        BATTLE,
        HOSPITAL,
        HOUSE
    }

    public enum Biome
    {
        GRASS,
        DESERT,
        ICE
    }

    public const int ANIMATION_SPEED = 6;

    private static Godot.Collections.Dictionary<Vector2I, int> _characterViewDirections = new Godot.Collections.Dictionary<Vector2I, int>
    {
        { Vector2I.Down, 0 },
        { Vector2I.Left, 1 },
        { Vector2I.Right, 2 },
        { Vector2I.Up, 3 },
        { Vector2I.Zero, 0 },
        { new Vector2I(1, 1), 2 },
        { new Vector2I(1, -1), 2 },
        { new Vector2I(-1, 1), 1 },
        { new Vector2I(-1, -1), 1 }
    };

    private static Godot.Collections.Dictionary<CharacterStyle, string> _characterTextureData = new Godot.Collections.Dictionary<CharacterStyle, string>
    {
        { CharacterStyle.CHARACTER, "res://Graphics/Characters/character.png" },
        { CharacterStyle.BLOND, "res://Graphics/Characters/blond.png" },
        { CharacterStyle.PLAYER, "res://Graphics/Characters/player.png" },
        { CharacterStyle.GREEN, "res://Graphics/Characters/green.png" },
        { CharacterStyle.FIRE, "res://Graphics/Characters/fire_boss.png" },
        { CharacterStyle.GRASS, "res://Graphics/Characters/grass_boss.png" },
        { CharacterStyle.ICE, "res://Graphics/Characters/ice_boss.png" },
        { CharacterStyle.PURPLE, "res://Graphics/Characters/purple.png" },
        { CharacterStyle.STRAW, "res://Graphics/Characters/straw.png" },
        { CharacterStyle.BOY, "res://Graphics/Characters/young_boy.png" },
        { CharacterStyle.GIRL, "res://Graphics/Characters/young_girl.png" }
    };

    public static Dictionary<Vector2I, int> CHARACTER_VIEW_DIRECTIONS => _characterViewDirections;
    public static Dictionary<CharacterStyle, string> CHARACTER_TEXTURE_DATA => _characterTextureData;
}
