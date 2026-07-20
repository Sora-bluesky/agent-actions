using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace AgentActions.Shell.ComInterop;

// vtable 順・全メソッド宣言必須(GeneratedComInterface は宣言順 = vtable 順)。
// 未使用メソッドも順序維持のために省略せず宣言する。

[GeneratedComInterface(StringMarshalling = StringMarshalling.Utf16)]
[Guid("43826d1e-e718-42ee-bc55-a1e261c37bfe")]
internal partial interface IShellItem
{
    [PreserveSig] int BindToHandler(nint pbc, in Guid bhid, in Guid riid, out nint ppv);
    [PreserveSig] int GetParent(out nint ppsi);
    [PreserveSig] int GetDisplayName(uint sigdnName, out string? ppszName);
    [PreserveSig] int GetAttributes(uint sfgaoMask, out uint psfgaoAttribs);
    [PreserveSig] int Compare(nint psi, uint hint, out int piOrder);
}

[GeneratedComInterface(StringMarshalling = StringMarshalling.Utf16)]
[Guid("b63ea76d-1f85-456f-a19c-48159efa858b")]
internal partial interface IShellItemArray
{
    [PreserveSig] int BindToHandler(nint pbc, in Guid bhid, in Guid riid, out nint ppvOut);
    [PreserveSig] int GetPropertyStore(uint flags, in Guid riid, out nint ppv);
    [PreserveSig] int GetPropertyDescriptionList(nint keyType, in Guid riid, out nint ppv);
    [PreserveSig] int GetAttributes(int attribFlags, uint sfgaoMask, out uint psfgaoAttribs);
    [PreserveSig] int GetCount(out uint pdwNumItems);
    [PreserveSig] int GetItemAt(uint dwIndex, out IShellItem? ppsi);
    [PreserveSig] int EnumItems(out nint ppenumShellItems);
}
