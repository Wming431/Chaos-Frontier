public enum NPCState
{
    Idle,Chase,Battle,Skill,Struck,Death
}

public enum PlayerState
{
    Idle, Dodge, Battle, Skill, Struck, Death, Aim
}

public enum SceneType
{
    Menu,
}

public enum StructureType
{
    MapSystem, BuildingSystem, BattleSystem
}

public enum PersistentType
{
    ReadWrite,DoNotPersist
}

public enum DataType
{
    ObjectPlacer,Squad
}