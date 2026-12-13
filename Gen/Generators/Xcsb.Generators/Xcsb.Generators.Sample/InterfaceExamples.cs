using System;
using System.Numerics;
using System.Threading;
using System.Threading.Tasks;
using Xcsb.Generators;
namespace Xcsb.Generators.Sample;

public struct Cookie
{
    public int Id { get; set; }
    public bool IsChecked { get; set; }
}


[Declaration(DeclarationKind.Checked | DeclarationKind.Unchecked)]
interface IItem1
{
    Cookie GetCookie();
}

[Declaration(DeclarationKind.Async)]
interface IItem2
{
    int GetInt();
    Dispo<Foo> GetFoo();
}

[Implementation(ImplementationKind.Checked | ImplementationKind.Unchecked | ImplementationKind.Base, typeof(IItem1))]
[Implementation(ImplementationKind.Async | ImplementationKind.Return, typeof(IItem2))]
partial class Item1 : IItem1
{
    private Requiremnt _socketAccessor;
    
    private Cookie GetCookieBase() => default;
    
    private int GetIntOverride() => default;
    
    private Dispo<Foo> GetFooOverride() => default;
    
    private ValueTask<int> GetIntOverrideAsync() => default;

    private ValueTask<Dispo<Foo>> GetFooOverrideAsync() => default;
}

class Requiremnt
{
    public void SkipErrorForSequence(int i, bool b)
    {
    }
}

struct Foo : ICloneable, IAsyncResult
{
    public object? AsyncState { get; }
    public WaitHandle AsyncWaitHandle { get; }
    public bool CompletedSynchronously { get; }
    public bool IsCompleted { get; }
    public object Clone()
    {
        throw new NotImplementedException();
    }
}

internal struct Dispo<T>
{
    
}


[BinaryItem]
public readonly
#if NET9_0_OR_GREATER
    ref
#endif
    partial struct DeviceTimeCoord
{
    [BinaryField(0)] public partial uint Time { get; }
    [BinaryPayload] public partial ReadOnlySpan<int> Axes { get; }
}