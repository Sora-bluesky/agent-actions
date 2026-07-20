using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace AgentActions.Shell.ComInterop;

// shell はコマンドに対して IObjectWithSite を QI することがある(Notepad++ 実装も保持)。
[GeneratedComInterface]
[Guid("FC4801A3-2BA9-11CF-A229-00AA003D7352")]
internal partial interface IObjectWithSite
{
    [PreserveSig] int SetSite(nint pUnkSite);
    [PreserveSig] int GetSite(in Guid riid, out nint ppvSite);
}
