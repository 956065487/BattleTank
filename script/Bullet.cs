using Godot;
using System;

public partial class Bullet : Area2D
{
    public Game.ObjType ObjType { set; get; } = Game.ObjType.Bullet;// 类型设为子弹 
    public Game.BulletPower Power { set; get; } = Game.BulletPower.Normal;// Normal,Fast,Super 普通，快速，超级
    
    public Game.Dir Dir { set; get; } = Game.Dir.Up;

    public override void _Ready()
    {
        InitMemberVar();
    }

    /**
     * 用于初始化成员变量，获取Node节点
     */
    public void InitMemberVar()
    {
        
    }
}