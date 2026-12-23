using Godot;
using System;
using System.Collections.Generic;
using System.IO;

public partial class Game : Node
{
    #region enum

    //方块类型 0-砖块 1-石头 2-水 3-草丛 4-冰块
    enum BrickType
    {
        Wall,Stone,Water,Bush,Ice
    }

    #endregion
    
    public override void _Ready()
    {
        Instance = this;
    }

    public static Game Instance { get; private set; }
    // TODO 单例中储存的游戏地图列表    private List<string> mapList=[]; //地图名字
}
