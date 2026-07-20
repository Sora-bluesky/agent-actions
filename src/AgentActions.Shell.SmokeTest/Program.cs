// AgentActions.Shell.dll を explorer 抜きで検証する SmokeTest。
// LoadLibrary → DllGetClassObject → IClassFactory.CreateInstance → IExplorerCommand.GetTitle/GetState
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using AgentActions.Shell;
using AgentActions.Shell.ComInterop;

var dllPath = args.Length > 0
    ? args[0]
    : Path.GetFullPath(Path.Combine(AppContext.BaseDirectory,
        @"..\..\..\..\AgentActions.Shell\bin\Release\net8.0-windows\win-x64\publish\AgentActions.Shell.dll"));

Console.WriteLine($"dll: {dllPath}");
var lib = NativeLibrary.Load(dllPath);
var proc = NativeLibrary.GetExport(lib, "DllGetClassObject");

unsafe
{
    var getClassObject = (delegate* unmanaged<Guid*, Guid*, nint*, int>)proc;

    foreach (var (name, clsid) in new[] { ("ReviewFile", Clsids.ReviewFile), ("GoalFolder", Clsids.GoalFolder) })
    {
        var iidFactory = new Guid("00000001-0000-0000-C000-000000000046");
        nint factoryPtr = 0;
        var c = clsid;
        var hr = getClassObject(&c, &iidFactory, &factoryPtr);
        if (hr != 0) { Console.WriteLine($"FAIL {name}: DllGetClassObject hr=0x{hr:X8}"); return 1; }

        var wrappers = new StrategyBasedComWrappers();
        var factory = (IClassFactory)wrappers.GetOrCreateObjectForComInstance(factoryPtr, CreateObjectFlags.None);

        var iidCommand = new Guid("a08ce4d0-fa25-44ab-b57c-c7b1c323e0b9");
        hr = factory.CreateInstance(0, in iidCommand, out var cmdPtr);
        if (hr != 0) { Console.WriteLine($"FAIL {name}: CreateInstance hr=0x{hr:X8}"); return 1; }

        var cmd = (IExplorerCommand)wrappers.GetOrCreateObjectForComInstance(cmdPtr, CreateObjectFlags.None);
        hr = cmd.GetTitle(null, out var title);
        var hrState = cmd.GetState(null, true, out var state);
        Console.WriteLine($"OK {name}: title=\"{title}\" (hr=0x{hr:X8}), state={state} (hr=0x{hrState:X8})");

        Marshal.Release(cmdPtr);
        Marshal.Release(factoryPtr);
    }
}

Console.WriteLine("SMOKE TEST PASSED");
return 0;
