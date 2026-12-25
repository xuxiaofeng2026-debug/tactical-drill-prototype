# Tactical Drill Prototype

Unity 6 / URP 移动端军事战术演练原型。当前版本为单人 + 人机对抗沙盘，不包含真实国家军队、真实武器型号或血腥表现。

## 版本目标

- Unity 6
- URP 移动端管线
- Android APK 原型
- 1km × 1km 沙盘原型
- 第三人称越肩视角
- 基础射击、换弹、人机 AI、训练靶标、HUD、小地图占位
- 移动端高/中/低画质三档

## 目录说明

```text
Assets/
├── Scenes/                 # 主场景占位，首次打开 Unity 后生成场景与地形
├── Scripts/
│   ├── Core/               # 输入、配置、事件
│   ├── Player/             # 玩家控制、相机、射击
│   ├── AI/                 # 人机巡逻、索敌、交火
│   ├── World/              # 地形分块、掩体、对象池
│   ├── UI/                 # HUD、触控、小地图
│   └── Editor/             # 工程初始化与 Android 打包菜单
ProjectSettings/
.github/workflows/          # 云端构建模板，需按仓库环境补密钥
```

## 在 Unity 中打开

1. 安装 Unity 6，勾选 Android Build Support、SDK、JDK、NDK。
2. 将本目录作为 Unity 工程打开。
3. 打开 `Assets/Scenes/Main.unity`；若场景尚未生成，使用菜单：
   `Tactical Drill > Initialize Prototype Scene`
4. 按 `Play` 进入训练场。

## 真机操作

- 左侧摇杆：移动
- 右侧按钮：瞄准、射击、换弹
- Esc / 返回键：暂停

## 打包 Android APK

编辑器菜单：

`Tactical Drill > Build Android APK`

脚本会读取 `ProjectSettings/ProjectSettings.asset` 中的包名并输出到：

```text
Build/Android/TacticalDrill.apk
```

导出 Android Gradle 源码工程：

`Tactical Drill > Export Android Gradle Project`

## 移动端优化要点

- 使用 URP 高/中/低三档质量配置。
- 静态掩体和房屋使用烘焙光照与静态合批。
- 重复植被、岩石、靶标使用 GPU Instancing / 对象池。
- 地形按区块流式加载，远景使用 LOD。
- 贴图开启压缩，关闭不必要 Read/Write。
- 避免运行时频繁 GC 分配，射线检测使用非分配 API。

## 重要边界

本仓库是可继续开发的原型工程，不是可直接上架的成品游戏。完整高画质大地图联机版本还需要：正式美术资产、动画状态机、音效、物理碰撞、网络同步、反作弊、性能 profiling、签名发布和合规审核。
