using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using AgentActions.Shell.ComInterop;
using static AgentActions.Shell.ComInterop.Hresults;

namespace AgentActions.Shell;

[GeneratedComClass]
internal sealed partial class ClassFactory(Func<object> create) : IClassFactory
{
    public int CreateInstance(nint pUnkOuter, in Guid riid, out nint ppvObject)
    {
        ppvObject = 0;
        try
        {
            if (pUnkOuter != 0) return CLASS_E_NOAGGREGATION;
            var unk = Exports.Wrappers.GetOrCreateComInterfaceForObject(create(), CreateComInterfaceFlags.None);
            var hr = Marshal.QueryInterface(unk, in riid, out ppvObject);
            Marshal.Release(unk);
            return hr;
        }
        catch
        {
            return E_FAIL;
        }
    }

    public int LockServer(bool fLock) => S_OK;
}
