using Godot;
using System;

public partial class Bullet : Area2D
{
    public Game.ObjType ObjType { set; get; }  // 类型设为子弹  在Init中

    public override void _Ready()
    {
        InitMemberVar();
    }

    public void InitMemberVar()
    {
        ObjType = Game.ObjType.Bullet;
    }
}