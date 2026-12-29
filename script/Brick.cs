using Godot;
using System;

/**
 * 砖块的相关逻辑
 * 方块类型 0-砖块 1-石头 2-水 3-草丛 4-冰块
 */
public partial class Brick : Area2D
{
    private Game.BrickType _brickType;  //砖块类型
    private Game.ObjType _objType;  //对象类型
    private AnimatedSprite2D _ani;  //动画节点
    
    /**
     * 1=显示，0=不显示
     * 上左，上右；下左，下右
     */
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
    public void ChangeType(Game.BrickType value)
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
        if (area is Bullet bullet && bullet.ObjType == Game.ObjType.Bullet) //如果进入的是子弹类型
        {
            if (bullet.Dir == null)
            {
                return;
            }
            var dir = bullet.Dir; // 获取子弹方向
            

            
            if (_brickType == Game.BrickType.Wall) //墙壁类型
            {
                if (bullet.Power == Game.BulletPower.Super)
                {   // 如果是超级子弹，释放砖块
                    QueueFree();
                }

                if (dir == Game.Dir.Up)             //如果子弹向上射击到砖块
                {
                    if (BlockMask[2] == 0 && BlockMask[3] == 0 )    //下半部分已被破坏
                    {
                        // 上左和上右破坏
                        BlockMask[0] = 0;
                        BlockMask[1] = 0;
                    }
                    else
                    {   
                        //下左和下右破坏
                        BlockMask[2] = 0;
                        BlockMask[3] = 0;
                    }

                } else if (dir == Game.Dir.Down)    //如果子弹向下射击到砖块
                {
                    if (BlockMask[0] == 0 && BlockMask[1] == 0 )    //上半部分已被破坏
                    {
                        // 下左和下右破坏
                        BlockMask[2] = 0;
                        BlockMask[3] = 0;
                    }
                    else
                    {   
                        //上左和上右破坏
                        BlockMask[0] = 0;
                        BlockMask[1] = 0;
                    }
                } else if (dir == Game.Dir.Right)    //如果子弹向右射击到砖块
                {
                    if (BlockMask[0] == 0 && BlockMask[2] == 0 )    //左半部分已被破坏
                    {
                        // 右半破坏
                        BlockMask[1] = 0;
                        BlockMask[3] = 0;
                    }
                    else
                    {   
                        //左半破坏
                        BlockMask[0] = 0;
                        BlockMask[2] = 0;
                    }
                } else if (dir == Game.Dir.Left)   //如果子弹向左射击到砖块
                {
                    if (BlockMask[1] == 0 && BlockMask[3] == 0 )    //右半部分已被破坏
                    {
                        //左半破坏
                        BlockMask[0] = 0;
                        BlockMask[2] = 0;
                    }
                    else
                    {   
 
                        // 右半破坏
                        BlockMask[1] = 0;
                        BlockMask[3] = 0;
                    }
                }

                // 检查砖块是否完全破坏
                int all = 0;
                foreach (int i in BlockMask)
                {
                    all = all + i;
                }

                if (all == 0)   //所有部分都被摧毁
                {
                    QueueFree();
                    return;
                }
                
                //更新着色器参数，显示剩余
                if (_ani.Material is ShaderMaterial shaderMaterial)
                {
                    shaderMaterial.SetShaderParameter("block", BlockMask);
                }
                else
                {
                    GD.PushError("砖块破坏后，更新着色器参数失败！");
                }
                
            } else if (_brickType == Game.BrickType.Stone) //石头类型
            {
                
                if (bullet.Power == Game.BulletPower.Super)
                {   // 如果是超级子弹，释放石头
                    QueueFree();
                }
            }
        }
        
    }
}
