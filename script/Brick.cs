using Godot;
using System;

public partial class Brick : Area2D
{
    //TODO 砖块的实现 砖块实现完成后，去做地图编辑器\
    private Game.BrickType _brickType;  //砖块类型
    private Game.ObjType _objType;  //对象类型
    private AnimatedSprite2D _ani;  //动画节点
    
    // 1=显示，0=不显示。上左，上右；下左，下右
    public int[] BlockMask = [1, 1, 1, 1];
    
    public void InitMemberVar()
    {
        _brickType = Game.BrickType.Wall;
        _objType = Game.ObjType.Brick;
        _ani = (AnimatedSprite2D)GetNode("Ani");
    }


    public override void _Ready()
    {
        InitMemberVar();
        SetType(_brickType);
    }

    /**
     * 设置砖块类型,更新动画
     */
    private void SetType(Game.BrickType value)
    {
        if (value == Game.BrickType.Wall)
        {   //墙壁
            _ani.Play("0");
        } else if (value == Game.BrickType.Stone)
        {   //石头
            _ani.Play("1");
        } else if (value == Game.BrickType.Water)
        {   //水流
            _ani.Play("2");
        } else if (value == Game.BrickType.Bush)
        {   //草丛
            _ani.Play("3");
            // 草丛在坦克上层
            ZIndex = 2;
        } else if (value == Game.BrickType.Ice)
        {   //冰
            _ani.Play("4");
        } 
    }

    /**
     * 改变砖块类型
     */
    private void ChangeType(Game.BrickType value)
    {
        // 更新砖块类型
        this._brickType = value;
        //重置砖块分割状态
        BlockMask = [1, 1, 1, 1];
        if (_ani.Material is ShaderMaterial shaderMaterial)
        {
            shaderMaterial.SetShaderParameter("block", BlockMask);
        }
        else
        {
            GD.PushError("AnimatedSprite2D 没有设置 ShaderMaterial");
        }
        SetType(value);
    }

    /**
     * 信号
     * 碰撞砖块检测处理（子弹击中砖块）
     */
    public void OnAreaEntered(Area2D area)
    {
        if (area is Bullet bullet && bullet.ObjType == Game.ObjType.Bullet)
        {
            //如果进入的是子弹类型
            
        }
        
    }
}
