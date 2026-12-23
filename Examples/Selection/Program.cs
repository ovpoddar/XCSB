using Xcsb;
using Xcsb.Connection;
using Xcsb.Models;

using var connection = XcsbClient.Connect();
var x = connection.Initialized();
var root = connection.HandshakeSuccessResponseBody.Screens[0].Root;
 x.SetSelectionOwnerChecked(root, ATOM.Primary, 0);
using var owner = x.GetSelectionOwner(ATOM.Primary);
Console.WriteLine($"{owner.Reply.Owner} == {root} ");

using var resultListInstalledColormaps = x.ListInstalledColormaps(connection.NewId());
Console.WriteLine(string.Join(", ", resultListInstalledColormaps.Reply.Colormap.ToArray()));
