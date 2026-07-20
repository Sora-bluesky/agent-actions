using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace AgentActions.Shell.ComInterop;

[GeneratedComInterface(StringMarshalling = StringMarshalling.Utf16)]
[Guid("a08ce4d0-fa25-44ab-b57c-c7b1c323e0b9")]
internal partial interface IExplorerCommand
{
    [PreserveSig] int GetTitle(IShellItemArray? psiItemArray, out string? ppszName);
    [PreserveSig] int GetIcon(IShellItemArray? psiItemArray, out string? ppszIcon);
    [PreserveSig] int GetToolTip(IShellItemArray? psiItemArray, out string? ppszInfotip);
    [PreserveSig] int GetCanonicalName(out Guid pguidCommandName);
    [PreserveSig] int GetState(IShellItemArray? psiItemArray, [MarshalAs(UnmanagedType.Bool)] bool fOkToBeSlow, out uint pCmdState);
    [PreserveSig] int Invoke(IShellItemArray? psiItemArray, nint pbc);
    [PreserveSig] int GetFlags(out uint pFlags);
    [PreserveSig] int EnumSubCommands(out nint ppEnum);
}
