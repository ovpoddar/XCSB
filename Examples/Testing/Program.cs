using System.Text;
using Xcsb;
using Xcsb.Extension.XInput;
using Xcsb.Extension.XInput.Models;

Console.WriteLine("Hello World!");
using var con = Xcsb.Connection.XcsbClient.Connect();
var main = con.Initialized();
var input = con.Extension.XInput();
var items = con.Extension.ListExtensions();
var y =
    "Generic Event Extension SHAPE MIT-SHM XInputExtension XTEST BIG-REQUESTS SYNC XKEYBOARD XC-MISC SECURITY XFIXES RENDER RANDR XINERAMA Composite DAMAGE MIT-SCREEN-SAVER DOUBLE-BUFFER RECORD DPMS Present DRI3 X-Resource XVideo GLX XFree86-VidModeExtension XFree86-DGA DRI2";
var x = string.Join(" ", (string[])items.Reply.Names);
Console.WriteLine(x == y);
foreach (var extensation in items.Reply.Names)
    Console.WriteLine($"    {Encoding.UTF8.GetString(extensation)}");

items.Dispose();

// using var a = input.ChangeDeviceControl(DeviceControl.Enable, 0, []);
// Console.WriteLine(a.Reply.Status);
// a.Dispose();

// var b = main.ListFontsWithInfo("*"u8, 2);
// Console.WriteLine(b.Reply.Map.Length);