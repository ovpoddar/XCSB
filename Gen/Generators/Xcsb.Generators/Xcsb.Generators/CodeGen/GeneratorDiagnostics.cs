using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Xcsb.Generators.CodeGen;

//todo: for async make sure the return type can accept byte[] as constructor
internal static class GeneratorDiagnostics
{
    public static readonly DiagnosticDescriptor DeclarationInvalidReturnType = new(
        id: "XCSBGEN001",
        title: "Unsupported return type for source-generated declaration",
        messageFormat: "Method '{0}' on interface '{1}' returns '{2}', which is not supported by '[{3}]'; " +
                        "ordinary methods must return a non-void, non-Task, non-ValueTask value",
        category: "Xcsb.Generators.Usage",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor ImplementationInvalidReturnType = new(
        id: "XCSBGEN002",
        title: "Unsupported return type on interface referenced by implementation attribute",
        messageFormat: "Method '{0}' on interface '{1}' returns '{2}', which is not supported by " +
                        "'[{3}(typeof({1}))]' on class '{4}'; ordinary methods must return a non-void, non-Task, non-ValueTask value",
        category: "Xcsb.Generators.Usage",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);


    public static readonly DiagnosticDescriptor InvalidUsage = new(
        id: "XCSBGEN003",
        title: "Invalid [BinaryItem]",
        messageFormat: "{0}",
        category: "Xcsb.Generators.Usage",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    internal static IMethodSymbol? FindFirstOffendingMethod(INamedTypeSymbol typeSymbol)
    {
        foreach (var method in typeSymbol.GetMembers().OfType<IMethodSymbol>())
        {
            if (method.MethodKind != MethodKind.Ordinary) continue;
            if (IsUnsupportedReturnType(method.ReturnType)) return method;
        }

        return null;
    }

    private static bool IsUnsupportedReturnType(ITypeSymbol returnType)
    {
        if (returnType.SpecialType == SpecialType.System_Void) return true;

        var ns = returnType.ContainingNamespace?.ToDisplayString();
        if (ns != "System.Threading.Tasks") return false;

        return returnType.Name is "Task" or "ValueTask";
    }

    internal static Diagnostic[] FindOffendingPart(INamedTypeSymbol type, StructDeclarationSyntax syntax)
    {
        if (syntax.Modifiers.All(m => m.Text != "partial"))
        {
            var loc = type.Locations.FirstOrDefault(x => x.IsInSource) ?? Location.None;
            return [Diagnostic.Create(GeneratorDiagnostics.InvalidUsage, loc, $"{type.Name}: must be partial.")];
        }

        if (type.ContainingType != null)
        {
            var loc = type.Locations.FirstOrDefault(x => x.IsInSource) ?? Location.None;
            return [Diagnostic.Create(GeneratorDiagnostics.InvalidUsage, loc, $"{type.Name}: nested types are not supported.")];
        }

        var soft = new List<Diagnostic>();
        var members = type.GetMembers();
        var props = new List<(IPropertySymbol Symbol, AttributeData? Field, bool IsPayload)>(members.Length);
        foreach (var m in members)
        {
            if (m is IFieldSymbol
                {
                    IsImplicitlyDeclared: false, IsStatic: false, IsConst: false, AssociatedSymbol: null
                } fld)
            {
                var loc = fld.Locations.FirstOrDefault(x => x.IsInSource) ?? Location.None;
                soft.Add(Diagnostic.Create(GeneratorDiagnostics.InvalidUsage, loc, $"{type.Name}: field '{fld.Name}' is not allowed; a [BinaryItem] struct may only declare [BinaryField]/[BinaryPayload] properties."));
                continue;
            }

            if (m is not IPropertySymbol { Locations.Length: > 0 } p) continue;

            AttributeData? fieldAttr = null;
            var isPayload = false;
            foreach (var a in p.GetAttributes())
            {
                if (IsBinaryAttribute(a, "BinaryFieldAttribute")) fieldAttr = a;
                else if (IsBinaryAttribute(a, "BinaryPayloadAttribute")) isPayload = true;
            }

            if (fieldAttr == null && !isPayload)
            {
                var loc = p.Locations.FirstOrDefault(x => x.IsInSource) ?? Location.None;
                soft.Add(Diagnostic.Create(GeneratorDiagnostics.InvalidUsage, loc, $"{type.Name}: property '{p.Name}' needs [BinaryField] or [BinaryPayload]."));
            }
            else
                props.Add((p, fieldAttr, isPayload));
        }

        props.Sort((a, b) => a.Symbol.Locations[0].SourceSpan.Start.CompareTo(b.Symbol.Locations[0].SourceSpan.Start));

        var raw = new List<(IPropertySymbol Symbol, int Size, int Explicit)>(props.Count);
        IPropertySymbol? payload = null; //item3
        var payloadElem = ""; // item2
        foreach (var (p, fieldAttr, isPayload) in props)
        {
            if (fieldAttr != null)
            {
                var size = SizeOf(p.Type);
                if (size == 0)
                {
                    var loc = p.Locations.FirstOrDefault(x => x.IsInSource) ?? Location.None;
                    return [Diagnostic.Create(GeneratorDiagnostics.InvalidUsage, loc, $"{type.Name}: '{p.Name}' must be a primitive numeric type.")];
                }

                var offset = -1;
                if (fieldAttr.ConstructorArguments.Length == 1 && fieldAttr.ConstructorArguments[0].Value is int eo)
                {
                    if (eo < 0)
                    {
                        var loc = p.Locations.FirstOrDefault(x => x.IsInSource) ?? Location.None;
                        return [Diagnostic.Create(GeneratorDiagnostics.InvalidUsage, loc, $"{type.Name}: '{p.Name}': offset must not be negative.")];
                    }

                    offset = eo;
                }

                raw.Add((p, size, offset));
            }
            else if (isPayload)
            {
                if (p.Type is not INamedTypeSymbol { Name: "ReadOnlySpan", TypeArguments.Length: 1 } rs ||
                    SizeOf(rs.TypeArguments[0]) == 0)
                {
                    var loc = p.Locations.FirstOrDefault(x => x.IsInSource) ?? Location.None;
                    return [Diagnostic.Create(GeneratorDiagnostics.InvalidUsage, loc, $"{type.Name}: '{p.Name}' must be ReadOnlySpan<primitive>.")];
                }

                if (payload != null)
                {
                    var loc = p.Locations.FirstOrDefault(x => x.IsInSource) ?? Location.None;
                    return [Diagnostic.Create(GeneratorDiagnostics.InvalidUsage, loc, $"{type.Name}: only one [BinaryPayload] is allowed.")];
                }

                payload = p;
                payloadElem = rs.TypeArguments[0].ToDisplayString();
            }
        }

        if (raw.Count == 0 && payload == null)
        {
            var loc = type.Locations.FirstOrDefault(x => x.IsInSource) ?? Location.None;
            return [Diagnostic.Create(GeneratorDiagnostics.InvalidUsage, loc, $"{type.Name}: no [BinaryField]/[BinaryPayload] members.")];
        }

        var isExplicit = raw.Exists(f => f.Explicit >= 0);
        var fields = new List<(string Name, string Type, int Size, int Offset, string Access)>(raw.Count); // item4
        var header = 0; //item1
        foreach (var (p, size, explicitOffset) in raw)
        {
            if (isExplicit && explicitOffset < 0)
            {
                var loc = p.Locations.FirstOrDefault(x => x.IsInSource) ?? Location.None;
                return [Diagnostic.Create(GeneratorDiagnostics.InvalidUsage, loc, $"{type.Name}: '{p.Name}' needs [BinaryField(offset)]: either all fields give an offset or none do.")];
            }

            var off = isExplicit ? explicitOffset : header;
            header = Math.Max(header, off + size);
            fields.Add((p.Name, p.Type.ToDisplayString(), size, off, Access(p.DeclaredAccessibility)));
        }

        return [.. soft];
    }

    private static bool IsBinaryAttribute(AttributeData a, string name) =>
        a.AttributeClass is { } c &&
        c.Name == name &&
        c.ContainingNamespace.ToDisplayString() == "Xcsb.Generators";

    private static string Access(Accessibility a) => a switch
    {
        Accessibility.Public => "public",
        Accessibility.Internal => "internal",
        Accessibility.Private => "private",
        Accessibility.Protected => "protected",
        Accessibility.ProtectedOrInternal => "protected internal",
        Accessibility.ProtectedAndInternal => "private protected",
        _ => "internal",
    };

    private static int SizeOf(ITypeSymbol t) => t.SpecialType switch
    {
        SpecialType.System_Byte or SpecialType.System_SByte => 1,
        SpecialType.System_Int16 or SpecialType.System_UInt16 => 2,
        SpecialType.System_Int32 or SpecialType.System_UInt32 or SpecialType.System_Single => 4,
        SpecialType.System_Int64 or SpecialType.System_UInt64 or SpecialType.System_Double => 8,
        _ => 0,
    };
}
