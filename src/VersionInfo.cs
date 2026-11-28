using System.Reflection;
using System.Runtime.InteropServices;

#if INSTALLER
[assembly: AssemblyTitle("AURKYN 安装程序")]
[assembly: AssemblyDescription("AURKYN v1.4.1 安装程序")]
#elif UNINSTALLER
[assembly: AssemblyTitle("AURKYN 卸载程序")]
[assembly: AssemblyDescription("AURKYN v1.4.1 卸载程序")]
#else
[assembly: AssemblyTitle("AURKYN")]
[assembly: AssemblyDescription("游戏分辨率自动切换工具")]
#endif

[assembly: AssemblyProduct("AURKYN")]
[assembly: AssemblyCompany("冷渡-Van1sh")]
[assembly: AssemblyCopyright("Copyright (c) 2026 冷渡-Van1sh")]
[assembly: AssemblyVersion("1.4.1.0")]
[assembly: AssemblyFileVersion("1.4.1.0")]
[assembly: AssemblyInformationalVersion("1.4.1")]
[assembly: ComVisible(false)]
