using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Xcsb;
using Xcsb.Connection;
using Xcsb.Masks;
using Xcsb.Models;
using Xcsb.Models.TypeInfo;

var asyncResult = new Dictionary<string, byte[]>();
var nonAsyncResult = new Dictionary<string, byte[]>();


var con = XcsbClient.Connect();
var x = con.Initialized();

if (con.HandshakeSuccessResponseBody is null)
{
    Console.WriteLine("Connection failed: " + con.FailReason);
    return;
}

var screen = con.HandshakeSuccessResponseBody.Screens[0];
var window = con.NewId();
x.CreateWindowUnchecked(0,
    window,
    screen.Root,
    100, 100, 500, 500,
    2, ClassType.InputOutput,
    screen.RootVisualId,
    ValueMask.BackgroundPixel | ValueMask.EventMask,
    [screen.WhitePixel, (uint)(EventMask.ExposureMask | EventMask.KeyPressMask)]
);
x.MapWindow(window);

while (true)
{
    using var ev = x.GetEvent();
    if (ev.Reply.ReplyType == EventType.Expose)
    {
        using var c = x.GetImage(ImageFormat.XYPixmap, window, 0, 0, 400, 200, uint.MaxValue);
        nonAsyncResult.Add("GetImage", c.Raw.ToArray());
        break;
    }
}

{
    using var c = x.AllocColor(screen.DefaultColormap, 65535, 0, 0);
    nonAsyncResult.Add("AllocColor", c.Raw.ToArray());
}
{
    using var c = x.QueryPointer(screen.Root);
    nonAsyncResult.Add("QueryPointer", c.Raw.ToArray());
}
if (!Debugger.IsAttached)
{
    {
        using var c = x.GrabPointer(false, screen.Root, 64, GrabMode.Asynchronous,
            GrabMode.Asynchronous, 0, 0, 0);
        nonAsyncResult.Add("GrabPointer", c.Raw.ToArray());
    }

    {
        using var c = x.GrabKeyboard(
            false,
            window,
            0,
            GrabMode.Asynchronous,
            GrabMode.Asynchronous
        );
        nonAsyncResult.Add("GrabKeyboard", c.Raw.ToArray());
    }
}
{
    using var c = x.InternAtom(false, "COLOR_A");
    nonAsyncResult.Add("InternAtom", c.Raw.ToArray());
    using var d = x.GetProperty(false, window, c.Reply.Atom, ATOM.String, 0, 32);
    nonAsyncResult.Add("GetProperty", d.Raw.ToArray());
}
{
    using var c = x.GetWindowAttributes(window);
    nonAsyncResult.Add("GetWindowAttributes", c.Raw.ToArray());
}
{
    using var c = x.GetGeometry(window);
    nonAsyncResult.Add("GetGeometry", c.Raw.ToArray());
}
{
    using var c = x.QueryTree(window);
    nonAsyncResult.Add("QueryTree", c.Raw.ToArray());
}
{
    using var c = x.ListProperties(screen.Root);
    nonAsyncResult.Add("ListProperties", c.Raw.ToArray());
    using var d = x.GetAtomName(c.Reply.Atoms[0]);
    nonAsyncResult.Add("GetAtomName", d.Raw.ToArray());
}
{
    using var c = x.GetSelectionOwner(ATOM.Primary);
    nonAsyncResult.Add("GetSelectionOwner", c.Raw.ToArray());
}
{
    using var c = x.GetMotionEvents(window, 0, 0);
    nonAsyncResult.Add("GetMotionEvents", c.Raw.ToArray());
}
{
    using var c = x.GetInputFocus();
    nonAsyncResult.Add("GetInputFocus", c.Raw.ToArray());
}
{
    using var c = x.QueryKeymap();
    nonAsyncResult.Add("QueryKeymap", c.Raw.ToArray());
}
var font = con.NewId();
{
    x.OpenFontUnchecked("fixed", font);
    using var c = x.QueryFont(font);
    nonAsyncResult.Add("QueryFont", c.Raw.ToArray());
}
{
    using var c = x.QueryTextExtents(font, "Hello, XCB!");
    nonAsyncResult.Add("QueryTextExtents", c.Raw.ToArray());
}
{
    using var c = x.ListFonts("*"u8, 5);
    nonAsyncResult.Add("ListFonts", c.Raw.ToArray());
}
// {
//     using var c = x.ListFontsWithInfo("*"u8, 5);
//     nonAsyncResult.Add("ListFontsWithInfo", c.Raws.ToArray()));
// }
{
    using var c = x.GetFontPath();
    nonAsyncResult.Add("GetFontPath", c.Raw.ToArray());
}
{
    using var c = x.ListInstalledColormaps(window);
    nonAsyncResult.Add("ListInstalledColormaps", c.Raw.ToArray());
}
{
    using var c = x.AllocNamedColor(screen.DefaultColormap, "Red"u8);
    nonAsyncResult.Add("AllocNamedColor", c.Raw.ToArray());
}
{
    var window1 = con.NewId();
    x.CreateWindowUnchecked(0,
        window1,
        screen.Root,
        100, 100, 500, 500,
        2, ClassType.InputOutput,
        screen.RootVisualId,
        ValueMask.BackgroundPixel | ValueMask.EventMask,
        [screen.WhitePixel, (uint)(EventMask.ExposureMask | EventMask.KeyPressMask)]
    );
    using var c = x.TranslateCoordinates(window, window1, 0, 0);
    nonAsyncResult.Add("TranslateCoordinates", c.Raw.ToArray());
}
{
    using var c = x.QueryColors(screen.DefaultColormap, [0x0000, 0x00FF, 0xFF00, 0xFFFF]);
    nonAsyncResult.Add("QueryColors", c.Raw.ToArray());
}
{
    using var c = x.LookupColor(screen.DefaultColormap, "Light Yellow"u8);
    nonAsyncResult.Add("LookupColor", c.Raw.ToArray());
}
{
    using var c = x.QueryBestSize(QueryShapeOf.LargestCursor, window, 32, 32);
    nonAsyncResult.Add("QueryBestSize", c.Raw.ToArray());
}
{
    using var c = x.GetModifierMapping();
    nonAsyncResult.Add("GetModifierMapping", c.Raw.ToArray());
}
{
    using var c = x.GetKeyboardMapping(
        con.HandshakeSuccessResponseBody.MinKeyCode,
        (byte)(con.HandshakeSuccessResponseBody.MaxKeyCode - con.HandshakeSuccessResponseBody.MinKeyCode + 1));
    nonAsyncResult.Add("GetKeyboardMapping", c.Raw.ToArray());
}
{
    using var c = x.GetKeyboardControl();
    nonAsyncResult.Add("GetKeyboardControl", c.Raw.ToArray());
}
{
    using var c = x.GetPointerMapping();
    nonAsyncResult.Add("GetPointerMapping", c.Raw.ToArray());
    using var d = x.SetPointerMapping(c.Reply.Map);
    nonAsyncResult.Add("SetPointerMapping", d.Raw.ToArray());
}
{
    using var c = x.GetPointerControl();
    nonAsyncResult.Add("GetPointerControl", c.Raw.ToArray());
}
{
    using var c = x.GetScreenSaver();
    nonAsyncResult.Add("GetScreenSaver", c.Raw.ToArray());
}
{
    using var c = x.ListHosts();
    nonAsyncResult.Add("ListHosts", c.Raw.ToArray());
}
con.Dispose();

await Task.Delay(5000);
con = XcsbClient.Connect();

x = con.Initialized();

if (con.HandshakeSuccessResponseBody is null)
{
    Console.WriteLine("Connection failed: " + con.FailReason);
    return;
}

screen = con.HandshakeSuccessResponseBody.Screens[0];
window = con.NewId();
x.CreateWindowUnchecked(0,
    window,
    screen.Root,
    100, 100, 500, 500,
    2, ClassType.InputOutput,
    screen.RootVisualId,
    ValueMask.BackgroundPixel | ValueMask.EventMask,
    [screen.WhitePixel, (uint)(EventMask.ExposureMask | EventMask.KeyPressMask)]
);
x.MapWindow(window);

while (true)
{
    using var ev = x.GetEvent();
    if (ev.Reply.ReplyType == EventType.Expose)
    {
        using var c = await x.GetImageAsync(ImageFormat.XYPixmap, window, 0, 0, 400, 200, uint.MaxValue);
        asyncResult.Add("GetImage", c.Raw.ToArray());
        break;
    }
}

{
    using var c = await x.AllocColorAsync(screen.DefaultColormap, 65535, 0, 0);
    asyncResult.Add("AllocColor", c.Raw.ToArray());
}
{
    using var c = await x.QueryPointerAsync(screen.Root);
    asyncResult.Add("QueryPointer", c.Raw.ToArray());
}
if (!Debugger.IsAttached)
{
    {
        using var c = await x.GrabPointerAsync(false, screen.Root, 64, GrabMode.Asynchronous,
            GrabMode.Asynchronous, 0, 0, 0);
        asyncResult.Add("GrabPointer", c.Raw.ToArray());
    }

    {
        using var c = await x.GrabKeyboardAsync(
            false,
            window,
            0,
            GrabMode.Asynchronous,
            GrabMode.Asynchronous
        );
        asyncResult.Add("GrabKeyboard", c.Raw.ToArray());
    }
}
{
    using var c = await x.InternAtomAsync(false, "COLOR_A");
    asyncResult.Add("InternAtom", c.Raw.ToArray());
    using var d = x.GetProperty(false, window, c.Reply.Atom, ATOM.String, 0, 32);
    asyncResult.Add("GetProperty", d.Raw.ToArray());
}
{
    using var c = await x.GetWindowAttributesAsync(window);
    asyncResult.Add("GetWindowAttributes", c.Raw.ToArray());
}
{
    using var c = await x.GetGeometryAsync(window);
    asyncResult.Add("GetGeometry", c.Raw.ToArray());
}
{
    using var c = await x.QueryTreeAsync(window);
    asyncResult.Add("QueryTree", c.Raw.ToArray());
}
{
    using var c = await x.ListPropertiesAsync(screen.Root);
    asyncResult.Add("ListProperties", c.Raw.ToArray());
    using var d = x.GetAtomName(c.Reply.Atoms[0]);
    asyncResult.Add("GetAtomName", d.Raw.ToArray());
}
{
    using var c = await x.GetSelectionOwnerAsync(ATOM.Primary);
    asyncResult.Add("GetSelectionOwner", c.Raw.ToArray());
}
{
    using var c = await x.GetMotionEventsAsync(window, 0, 0);
    asyncResult.Add("GetMotionEvents", c.Raw.ToArray());
}
{
    using var c = await x.GetInputFocusAsync();
    asyncResult.Add("GetInputFocus", c.Raw.ToArray());
}
{
    using var c = await x.QueryKeymapAsync();
    asyncResult.Add("QueryKeymap", c.Raw.ToArray());
}
font = con.NewId();
{
    x.OpenFontUnchecked("fixed", font);
    using var c = await x.QueryFontAsync(font);
    asyncResult.Add("QueryFont", c.Raw.ToArray());
}
{
    using var c = await x.QueryTextExtentsAsync(font, "Hello, XCB!".AsMemory());
    asyncResult.Add("QueryTextExtents", c.Raw.ToArray());
}
{
    using var c = await x.ListFontsAsync("*"u8.ToArray(), 5);
    asyncResult.Add("ListFonts", c.Raw.ToArray());
}
// {
//     using var c = await x.ListFontsWithInfoAsync("*"u8.ToArray(), 5);
//     asyncResult.Add("ListFontsWithInfo", c.Raws.ToArray()));
// }
{
    using var c = await x.GetFontPathAsync();
    asyncResult.Add("GetFontPath", c.Raw.ToArray());
}
{
    using var c = await x.ListInstalledColormapsAsync(window);
    asyncResult.Add("ListInstalledColormaps", c.Raw.ToArray());
}
{
    using var c = await x.AllocNamedColorAsync(screen.DefaultColormap, "Red"u8.ToArray());
    asyncResult.Add("AllocNamedColor", c.Raw.ToArray());
}
{
    var window1 = con.NewId();
    x.CreateWindowUnchecked(0,
        window1,
        screen.Root,
        100, 100, 500, 500,
        2, ClassType.InputOutput,
        screen.RootVisualId,
        ValueMask.BackgroundPixel | ValueMask.EventMask,
        [screen.WhitePixel, (uint)(EventMask.ExposureMask | EventMask.KeyPressMask)]
    );
    using var c = await x.TranslateCoordinatesAsync(window, window1, 0, 0);
    asyncResult.Add("TranslateCoordinates", c.Raw.ToArray());
}
{
    var data = new uint[] { 0x0000, 0x00FF, 0xFF00, 0xFFFF };
    using var c = await x.QueryColorsAsync(screen.DefaultColormap, data);
    asyncResult.Add("QueryColors", c.Raw.ToArray());
}
{
    using var c = await x.LookupColorAsync(screen.DefaultColormap, "Light Yellow"u8.ToArray());
    asyncResult.Add("LookupColor", c.Raw.ToArray());
}
{
    using var c = await x.QueryBestSizeAsync(QueryShapeOf.LargestCursor, window, 32, 32);
    asyncResult.Add("QueryBestSize", c.Raw.ToArray());
}
{
    using var c = await x.GetModifierMappingAsync();
    asyncResult.Add("GetModifierMapping", c.Raw.ToArray());
}
{
    using var c = await x.GetKeyboardMappingAsync(
        con.HandshakeSuccessResponseBody.MinKeyCode,
        (byte)(con.HandshakeSuccessResponseBody.MaxKeyCode - con.HandshakeSuccessResponseBody.MinKeyCode + 1));
    asyncResult.Add("GetKeyboardMapping", c.Raw.ToArray());
}
{
    using var c = await x.GetKeyboardControlAsync();
    asyncResult.Add("GetKeyboardControl", c.Raw.ToArray());
}
{
    using var c = x.GetPointerMapping();
    asyncResult.Add("GetPointerMapping", c.Raw.ToArray());
    using var d = await x.SetPointerMappingAsync(c.Reply.Map.ToArray());
    asyncResult.Add("SetPointerMapping", d.Raw.ToArray());
}
{
    using var c = await x.GetPointerControlAsync();
    asyncResult.Add("GetPointerControl", c.Raw.ToArray());
}
{
    using var c = await x.GetScreenSaverAsync();
    asyncResult.Add("GetScreenSaver", c.Raw.ToArray());
}
{
    using var c = await x.ListHostsAsync();
    asyncResult.Add("ListHosts", c.Raw.ToArray());
}
con.Dispose();

foreach (var (key, asyncValue) in asyncResult)
{
    var nonAsyncValue = nonAsyncResult[key];
    Console.Write(key);
    Console.Write(" ");
    var check = nonAsyncResult.ContainsKey(key);
    if (check)
    {
        var result = nonAsyncValue.AsSpan().SequenceEqual(asyncValue.AsSpan()) && nonAsyncValue.Length == asyncValue.Length;
        Console.ForegroundColor = result ? ConsoleColor.Green : ConsoleColor.Red;
        Console.WriteLine(result);
        if (!result)
        {
            Console.ForegroundColor = ConsoleColor.Gray;
            System.Console.WriteLine(string.Join(" ", nonAsyncValue));
            System.Console.WriteLine(string.Join(" ", asyncValue));
        }

        Console.ResetColor();
    }
    else
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("Missing");
        Console.ResetColor();
    }
}

return;