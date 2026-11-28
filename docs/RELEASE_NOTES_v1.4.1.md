Windows 10/11 游戏分辨率自动切换工具，现以 **AURKYN** 发布：面向原生 4K/2K 及以上屏幕，支持全屏无边框下用 1K 拉满帧率，也照顾习惯 4:3 的 FPS 玩家；退出游戏默认恢复屏幕最高分辨率。

## 下载

- [安装版](https://github.com/Van1sh-LDu/AURKYN/releases/download/v1.4.1/AURKYN_v1.4.1_setup.exe) — 默认装到 `%LOCALAPPDATA%\Programs\AURKYN`，不需要管理员权限
- [便携版](https://github.com/Van1sh-LDu/AURKYN/releases/download/v1.4.1/AURKYN_v1.4.1_portable.exe) — 免安装
- [SHA256SUMS.txt](https://github.com/Van1sh-LDu/AURKYN/releases/download/v1.4.1/SHA256SUMS.txt) — 发布包校验值

## 校验

```text
1688ef0805278efb71b654c221756c5155883c6520cbbbf744a812ae769153be *AURKYN_v1.4.1_setup.exe
7eddc49680a28aca4c3433078071543d79ae8501da6bccf87f0ffb74a72af70d *AURKYN_v1.4.1_portable.exe
```

## 本次更新

- 产品、窗口标题、程序文件、安装包、卸载项和开机启动项统一更名为 AURKYN
- 安装目录改为 `%LOCALAPPDATA%\Programs\AURKYN`，数据目录改为 `%LOCALAPPDATA%\AURKYN`
- 首次启动自动迁移旧版本配置；安装与卸载会清理旧进程、旧快捷方式、旧开机启动项和旧卸载项
- 移除内嵌 MiSans 字体，改用 Windows 自带字体；不再随包分发第三方字体
- 官网、README、截图、下载链接与版本号同步更新为 AURKYN / v1.4.1

## 系统要求

- Windows 10/11 x64
- .NET Framework 4.x（系统自带，不需要额外安装）
- 普通用户权限即可安装和运行

## 说明

安装包未做代码签名，首次运行可能触发 Windows SmartScreen；可以先核对 `SHA256SUMS.txt`，或用源码自行构建。

本项目为非官方工具，与游戏开发商、发行商无关联；不修改游戏文件，只调用 Windows 显示设置接口。

AURKYN 名称已完成公开网络、GitHub、App Store、npm 与域名注册情况检索，未发现第 9/42 类同名注册记录；检索结果不构成法律意见，正式商用前仍建议做一次官方商标检索并提交注册申请。
