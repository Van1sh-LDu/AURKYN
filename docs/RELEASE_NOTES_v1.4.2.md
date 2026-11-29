Windows 10/11 游戏分辨率自动切换工具，现以 **AURKYN** 发布：面向原生 4K/2K 及以上屏幕，支持全屏无边框下用 1K 拉满帧率，也照顾习惯 4:3 的 FPS 玩家；退出游戏默认恢复屏幕最高分辨率。

## 许可变更

从 **v1.4.2** 起，AURKYN 改为 **MIT License** 开源：

- 可自由使用、复制、修改、合并、发布、分发、再许可和/或销售
- 只需保留版权声明与 MIT 许可声明
- 安装包内 `LICENSE.txt`、安装器底部署名、README、官网与 GitHub 许可证识别同步更新
- 修改版请注明来源，不要冒充官方版本；AURKYN 名称与图标不附带商标授权

## 下载

- [安装版](https://github.com/Van1sh-LDu/AURKYN/releases/download/v1.4.2/AURKYN_v1.4.2_setup.exe) — 默认装到 `%LOCALAPPDATA%\Programs\AURKYN`，不需要管理员权限
- [便携版](https://github.com/Van1sh-LDu/AURKYN/releases/download/v1.4.2/AURKYN_v1.4.2_portable.exe) — 免安装
- [SHA256SUMS.txt](https://github.com/Van1sh-LDu/AURKYN/releases/download/v1.4.2/SHA256SUMS.txt) — 发布包校验值

## 校验

```text
8b440b405400169a162811aad1e8e3ba32020411e8afee40b25034b8b1ba18df *AURKYN_v1.4.2_setup.exe
dd866973d73af41cb8623b2845b3ead05d818dad3e87200717c156b6d39a580e *AURKYN_v1.4.2_portable.exe
```

## 本次更新

- 许可证由专有许可改为 **MIT License**
- 安装器底部署名改为 `MIT License · 开源`
- 安装目录内 `LICENSE.txt`、`README.txt` 同步 MIT 表述
- 官网“开源仓库”区块、README、CONTRIBUTING、COPYRIGHT、THIRD_PARTY_NOTICES 同步更新
- GitHub 仓库许可证识别应显示为 MIT
- 功能与 v1.4.1 一致，版本号更新为 v1.4.2

## 系统要求

- Windows 10/11 x64
- .NET Framework 4.x（系统自带，不需要额外安装）
- 普通用户权限即可安装和运行

## 说明

安装包未做代码签名，首次运行可能触发 Windows SmartScreen；可以先核对 `SHA256SUMS.txt`，或按 MIT 许可自行构建。

本项目为非官方工具，与游戏开发商、发行商无关联；不修改游戏文件，只调用 Windows 显示设置接口。

MIT License 只授予代码和项目原创资源的版权许可，不授予 AURKYN 名称、图标或品牌标识的商标权；正式商用前仍建议做一次官方商标检索。
