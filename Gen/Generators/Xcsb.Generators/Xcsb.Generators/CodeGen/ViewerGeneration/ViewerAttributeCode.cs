using System.Text;
using Microsoft.CodeAnalysis.Text;
using Xcsb.Generators.Helper;

namespace Xcsb.Generators.CodeGen.ViewerGeneration;

internal static class ViewerAttributeCode
{
    public const string Type = nameof(BinaryItemAttribute);
    public const string AttributeName = $"Xcsb.Generators.{Type}";
    public const string FileName = $"Xcsb.Generators.{Type}.g.cs";

    public static readonly SourceText Context =
        SourceText.From(SourceToString.GetSource(
            typeof(BinaryFieldAttribute), typeof(BinaryItemAttribute), typeof(BinaryPayloadAttribute)),
            Encoding.UTF8);
}