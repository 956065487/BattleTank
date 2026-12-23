using Godot;
using System;
using System.Collections;

public partial class StartGame : Node2D
{
    #region 基础数据成员变量

    //坦克选择位置列表（Y坐标）
    private readonly float[] _posY = [188, 213, 241, 270, 300, 327, 356];

    //当前选择索引
    private int _currentIndex = 0;

    //当前选中的模式
    private Mode _selectedMode = Mode.P1;

    /**
    * 菜单模式枚举
    */
    enum Mode
    {
        P1, //单人模式
        P2, //双人模式
        OnlineHost, //联机模式 - 创建房间
        OnlineJoin, //联机模式 - 加入房间
        Configmap, //地图编辑器
        Setting, //设置
        Mapview //地图查看
    }

    #endregion

    #region 场景树中的成员变量

    private AnimationPlayer _playerAni; // 播放坦克进入动画
    private AnimatedSprite2D _tankAni; 

    #endregion

    public override void _Ready()
    {
        // 设置背景色为黑色
        RenderingServer.SetDefaultClearColor(new Color(0, 0, 0, 1));
        InitMemberVar();
        _playerAni.Play("move");

        //NetworkManager，联机相关 暂未实现：返回主菜单时清理联机状态 + 连接联机信号
        NetWorkClearAndConnect();
    }


    public override void _Process(double delta)
    {
    }

    public override void _Input(InputEvent @event)
    {
        // 向上选择
        if (Input.IsActionJustPressed("p1_up") || Input.IsActionJustReleased("p2_up"))
        {
            if (_currentIndex > 0)
            {
                _currentIndex -= 1;
                SetMode(_currentIndex);
            }
        }
        //向下选择
        else if (Input.IsActionJustPressed("p1_down") || Input.IsActionJustReleased("p2_down"))
        {
            if (_currentIndex < _posY.Length - 1)
            {
                _currentIndex += 1;
                SetMode(_currentIndex);
            }
        }

        // 确认选择
        if (Input.IsActionJustPressed("select"))
        {
            if (_playerAni.IsPlaying())
            {
                _playerAni.Play("RESET"); //重置坦克进入动画
                return;
            }

            StartGameInSelectedMod();
        }
    }


    #region 自定义方法

    // 设置当前模式为
    /**
     * 尚未实现
     */
    private void SetMode(int currentIndex)
    {
        Vector2 temPos = _tankAni.Position;
        temPos.Y = _posY[currentIndex]!;
        _tankAni.Position = temPos;
        if (currentIndex == 0)
        {
            _selectedMode = Mode.P1;    //单人模式
        } else if (currentIndex == 1)
        {
            _selectedMode = Mode.P2;    //双人模式
        } else if (currentIndex == 2)
        {
            _selectedMode = Mode.OnlineHost;    //创建房间主机
        } else if (currentIndex == 3)
        {
            _selectedMode = Mode.OnlineJoin;    //加入房间主机
        } else if (currentIndex == 4)
        {
            _selectedMode = Mode.Configmap;     //创建自定义地图
        } else if (currentIndex == 5)
        {
            _selectedMode = Mode.Setting;       //设置
        } else if (currentIndex == 6)
        {
            _selectedMode = Mode.Mapview;       //地图预览
        }
    }

    /**
     * 以选择的模式开始游戏
     */
    private void StartGameInSelectedMod()
    {
        //TODO:按选择的模式进入对应游戏模式
        if (_selectedMode == Mode.P1 || _selectedMode == Mode.P2)
        {
            // 单人模式或者双人模式
            throw new NotImplementedException();
        }
        throw new NotImplementedException();
    }

    // 初始化成员变量
    private void InitMemberVar()
    {
        _playerAni = GetNode<AnimationPlayer>("PlayerAni");
        _tankAni = GetNode<AnimatedSprite2D>("main/tankAni");
    }


    // 联机相关 暂未实现：返回主菜单时清理联机状态 + 连接联机信号
    private void NetWorkClearAndConnect()
    {
        GD.Print("NetWorkClearAndConnect 未实现");
    }

    #endregion
}