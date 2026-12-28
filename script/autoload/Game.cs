using Godot;
using System;
using System.Collections.Generic;
using System.IO;

public partial class Game : Node
{
    #region enum

    //方块类型 0-砖块 1-石头 2-水 3-草丛 4-冰块
    public enum BrickType
    {
        Wall = 0,
        Stone,
        Water,
        Bush,
        Ice
    }

    //对象类型  玩家，敌人，砖块，基地，子弹，奖励
    public enum ObjType
    {
        Player = 1001,
        Enemy,
        Brick,
        Base,
        Bullet,
        Bonus
    }

    //子弹威力
    public enum BulletPower{
        Normal,Fast,Super
    }
    
    //方向
    public enum Dir{
        Up,Down,Left,Right
    }
    
    #endregion

    public override void _Ready()
    {
        Instance = this;
    }

    public static Game Instance { get; private set; }
    // TODO 单例中储存的游戏地图列表    private List<string> mapList=[]; //地图名字
}