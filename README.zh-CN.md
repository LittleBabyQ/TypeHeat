# TypeHeat

中文 | [English](README.md)

TypeHeat 是一个隐私优先的 Windows 键盘按键热力图应用。它在本地运行，只统计按键频率，并用键盘热力图展示你的打字习惯。

它适合想了解键盘使用习惯、但不希望记录输入内容的用户。

## 功能特性

- 键盘热力图可视化
- 总按键次数与今日按键次数统计
- 24 小时打字活跃度分布
- 多种键盘布局，包括 104 ANSI、87 TKL、75%、65%、60%
- 系统托盘后台运行
- 可选开机自启
- 暂停 / 恢复记录
- 仅本地存储数据
- 多语言界面：英文、简体中文、繁体中文
- 支持 Microsoft Store / MSIX 打包

## 隐私设计

TypeHeat 的设计目标是避免收集敏感输入内容。

TypeHeat 会记录：

- 虚拟按键码
- 按键次数
- 聚合后的每日统计和小时统计

TypeHeat 不会记录：

- 输入文本
- 按键顺序
- 密码
- 剪贴板内容
- 窗口标题
- 网站地址
- 云端账号数据
- 原始打字日志

所有数据都保存在用户本机。

## 技术栈

- C#
- .NET 8
- WinUI 3
- Windows App SDK
- MSIX 打包

## 构建方式

环境要求：

- Windows 10/11
- Visual Studio 2022
- .NET 8 SDK
- Windows App SDK 工作负载

构建 x64 Debug：

```powershell
msbuild TypeHeat.csproj /p:Configuration=Debug /p:Platform=x64 /t:Build /restore
```

构建 x64 Release MSIX：

```powershell
msbuild TypeHeat.csproj `
  /p:Configuration=Release `
  /p:Platform=x64 `
  /p:GenerateAppxPackageOnBuild=true `
  /p:AppxBundle=Never `
  /t:Rebuild `
  /restore
```

## 仓库说明

以下生成文件已刻意排除在 Git 之外：

- `bin/`
- `obj/`
- `AppPackages/`
- `*.msix`
- `*.appx`
- `*.pfx`
- `*.cer`

不要上传 `.pfx` 等私钥证书文件。

## 许可证

本项目采用自定义“源码可见、仅限非商业用途”许可证。

你可以为了个人学习和研究目的查看、阅读和学习本项目源码。但未经版权持有人明确书面授权，不得销售、重新打包、重新分发、上架发布、改名发布，或将本项目及其衍生作品用于商业目的。

详情见 [LICENSE](LICENSE)。
