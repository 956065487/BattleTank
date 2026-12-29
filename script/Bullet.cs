using Godot;
using System;

public partial class Bullet : Area2D
{
    #region 成员变量
    // 类型设为子弹 
    public Game.ObjType ObjType { set; get; } = Game.ObjType.Bullet;
    // 子弹威力Normal,Fast,Super 普通，快速，超级
    public Game.BulletPower Power { set; get; } = Game.BulletPower.Normal;
    // 子弹的方向
    public Game.Dir Dir { set; get; } = Game.Dir.Up;
    // 子弹的速度
    [Export]
    public float Speed { set; get; } = 160f; 

    // 子弹的所有者：玩家/敌人
    public Game.ObjType OwnerType { set; get; } = Game.ObjType.Player;
    
    //速度向量
    private Vector2 _vec  = Vector2.Zero;
    
    public AnimatedSprite2D BulletSprite2D { set; get; }
    
    public CollisionShape2D BulletShape2D { set; get; }
    
    public AudioStreamPlayer2D BulletSound { set; get; }
    
    #endregion
    public override void _Ready()
    {
        InitMemberVar();
        // 根据方向设置子弹的朝向和速度向量
        if (Dir == Game.Dir.Up)
        {
            BulletSprite2D.FlipV = true;
            _vec = new Vector2(0, -Speed);  //向上移动
        } else if (Dir == Game.Dir.Down)
        {
            _vec = new Vector2(0, Speed);
        } else if (Dir == Game.Dir.Left)
        {
            _vec = new Vector2(-Speed, 0);
            //旋转方向
            BulletSprite2D.RotationDegrees = 90;
            BulletShape2D.RotationDegrees = 90;
            
        } else if (Dir == Game.Dir.Right)
        {
            _vec = new Vector2(Speed, 0);
            BulletSprite2D.RotationDegrees = -90;
            BulletShape2D.RotationDegrees = -90;
        }
    }

    /**
     * 物理过程处理
     */
    public override void _PhysicsProcess(double delta)
    {
        //TODO 子弹物理
    }

    public void AddExplode(bool playerSound = false)
    {
        //TODO 爆炸效果添加
    }

    /**
     * 碰撞检测处理
     */
    public void OnAreaEntered(Area2D area)
    {
        //TODO 碰撞检测处理
    }

    /**
     * 用于初始化成员变量，获取Node节点
     */
    public void InitMemberVar()
    {
        BulletSprite2D = GetNode<AnimatedSprite2D>("BulletSprite2D");
        BulletShape2D = GetNode<CollisionShape2D>("Shape");
        BulletSound = GetNode<AudioStreamPlayer2D>("SoundPlayer");
    }

    /**
     * 设置子弹威力
     */
    private void SetPower(Game.BulletPower power)
    {
        if (power == Game.BulletPower.Normal)
        {
            Speed = 180f;
        }
        else if (power == Game.BulletPower.Fast)
        {
            Speed = 380f;
        } else if (power == Game.BulletPower.Super)
        {
            Speed = 380f;
        }
        Power = power;
    }
    
    
}