# MixedSpace Harmony SDK

MixedSpace Harmony SDK 2.0.4 通过华为 AR Engine 获取相机图像和设备位姿，为鸿蒙手机和平板提供视觉定位、地图绑定与空间对齐功能。

## 开发环境

- 团结引擎 1.8.0（2022.3.62t2），安装 OpenHarmony Build Support。
- OpenHarmony、IL2CPP、ARM64、OpenGLES3，使用 Built-in 渲染管线。
- Compatible SDK Version 至少为 API 14。设备需支持华为 AR Engine。

鸿蒙包标识为 `com.ningfeng.mixedspaceharmony`。鸿蒙桥接组件及原生库已随包提供，建议整包升级。Android 和 iOS 项目请使用 [MixedSpace SDK](https://github.com/MixedSpace/MixedSpaceSDK)。

Windows 编辑器支持授权验证、地图管理和点云预览。相机取帧和视觉定位请在目标设备上验证。

## 安装 2.0.4

请先备份项目和已修改的示例。已通过 OpenUPM 安装同名包的项目可在 Package Manager 中直接更新。切换包名或安装方式时，请先移除原有依赖，避免程序集名或资源 GUID 冲突。通用包与鸿蒙包请选择其一。

### Git URL

打开 **Window → Package Manager**，单击 **＋ → Add package from git URL…**，粘贴下方地址并单击 **Add**。

```text
https://github.com/MixedSpace/MixedSpaceSDK_Harmony.git#v2.0.4
```

### OpenUPM

打开 **Edit → Project Settings → Package Manager → Scoped Registries**，新增以下配置并保存。

| 字段 | 值 |
| --- | --- |
| Name | OpenUPM |
| URL | `https://package.openupm.com` |
| Scopes | `com.ningfeng.mixedspaceharmony` |

回到 **Package Manager**，单击 **＋ → Add package by name…**，输入包名 `com.ningfeng.mixedspaceharmony` 和版本号 `2.0.4`，单击 **Add**。

### 本地安装

如已下载并解压 SDK，请将完整目录保存在固定位置。在 **Package Manager** 中选择 **＋ → Add package from disk…**，打开根目录的 `package.json`。

## 首次运行

1. 在 **Samples** 中导入 **HarmonyAdapter**。升级已有项目时，先备份自行修改的场景，再导入新版示例。
2. 打开 **MixedSpaceSDK → Adapters → Harmony 设置与依赖检查**，补齐窗口提示的依赖和 TMP Essential Resources，点击 **配置鸿蒙设置**。
3. 点击 **打开示例场景**，选中 `MixedSpaceSDK`，填写 **Developer Token**，点击 **验证**。
4. 选中 `XR Space/Map Binding`，打开 **Open Map Workspace** 绑定地图。示例使用 `HarmonyRunPlan`，默认在设备端定位。
5. 将场景加入构建列表，配置应用标识和签名，在真机上安装并授予所需权限。进入地图覆盖区域检查定位与虚拟内容对齐效果。

详细操作见[《华为鸿蒙环境配置》](Documentation~/Harmony-Setup.md)。Windows 编辑器可检查场景引用和地图预览，相机会话和定位效果需要在鸿蒙真机验证。

## 运行配置

SDK 默认连接正式环境。示例未预置项目 Token、授权缓存或地图数据。离线启动前，请先联网验证 Token，确认授权缓存已导出至 `StreamingAssets`，并准备本地地图。

**Write Pose Logs + Images** 默认关闭。开启后，SDK 会在应用数据目录保存定位图像、位姿和相关诊断信息。排查结束后请关闭此项并重启 SDK。升级已有项目时，请同时检查项目中自行创建或复制的 Run Plan。

## 许可证

除第三方组件另有声明外，本项目采用 [Apache License 2.0](LICENSE)。第三方组件的许可与版权信息见 [Third Party Notices](Third%20Party%20Notices.md)。
