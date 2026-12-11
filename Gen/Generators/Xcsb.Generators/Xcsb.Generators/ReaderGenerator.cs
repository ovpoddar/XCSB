using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using Xcsb.Generators.Helper;

namespace Xcsb.Generators;

[Generator]
public sealed class ReaderGenerator : IIncrementalGenerator
{
    private const string ReadOnlyViewer =
        """
        namespace Xcsb.Generators
        {
            public readonly struct ReadOnlyViewer<T> where T :
        #if NET9_0_OR_GREATER
            IBinaryItem<T>, allows ref struct
        #else
            struct, IBinaryItem<T>
        #endif
            {
                private readonly int _offset;
                private readonly int _requiredBytes;
                private readonly global::System.Func<T, int> _getInnerCount;
                private readonly byte[] _buffer;
                public int Length { get; }

                public ReadOnlyViewer(byte[] memory, int offset, int totalItems, int requiredBytes, global::System.Func<T, int> getInnerCount)
                {
                    _buffer = memory;
                    Length = totalItems;
                    _requiredBytes = requiredBytes;
                    _getInnerCount = getInnerCount;
                    _offset = offset;
                }

                private T Make(int pos, int size) =>
        #if NET9_0_OR_GREATER
                T.Create(new global::System.ReadOnlySpan<byte>(_buffer, pos, size));
        #else
                default(T).Create(_buffer, pos, size);
        #endif

                private int SizeAt(int pos) => _getInnerCount(Make(pos, _requiredBytes));

                public T this[int index]
                {
                    get
                    {
                        if ((uint)index >= (uint)Length) throw new global::System.IndexOutOfRangeException();
                        var pos = _offset;
                        for (var i = 0; i < index; i++) pos += SizeAt(pos);
                        return Make(pos, SizeAt(pos));
                    }
                }

                public Enumerator GetEnumerator() => new Enumerator(this);

                public ref struct Enumerator
                {
                    private readonly ReadOnlyViewer<T> _r;
                    private int _index, _pos;
                    private T _current;

                    internal Enumerator(ReadOnlyViewer<T> r)
                    {
                        _r = r;
                        _index = -1;
                        _pos = r._offset;
                        _current = default!;
                    }

                    public T Current => _current;

                    public bool MoveNext()
                    {
                        if (_index + 1 >= _r.Length) return false;
                        var s = _r.SizeAt(_pos);
                        _current = _r.Make(_pos, s);
                        _pos += s;
                        _index++;
                        return true;
                    }
                }
            }
        }

        """;

    private const string InterFace =
        """
        namespace Xcsb.Generators
        {
            public interface IBinaryItem<T> where T :
        #if NET9_0_OR_GREATER
            IBinaryItem<T>, allows ref struct
        #else
             struct, IBinaryItem<T>
        #endif
            {
        #if NET9_0_OR_GREATER
            static abstract T Create(global::System.ReadOnlySpan<byte> bytes);
        #else
            T Create(byte[] memory, int offset, int size);
        #endif
            }
        }
        """;


    private static readonly DiagnosticDescriptor Invalid = new DiagnosticDescriptor(
        "BIN001", "Invalid [BinaryItem]", "{0}", "Xcsb.Generators", DiagnosticSeverity.Error, true);

    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        context.RegisterPostInitializationOutput(c =>
        {
            c.AddSource("Xcsb.Generators.Viewer.g.cs", ReadOnlyViewer);
            c.AddSource("Xcsb.Generators.Viewer.Interface.g.cs", InterFace);
            c.AddSource("Xcsb.Generators.Viewer.Attribute.g.cs",
                SourceText.From(
                    SourceToString.GetSource(typeof(BinaryFieldAttribute), typeof(BinaryItemAttribute),
                        typeof(BinaryPayloadAttribute)),
                    Encoding.UTF8)
            );
        });


        var results = context.SyntaxProvider.ForAttributeWithMetadataName(
            "Xcsb.Generators.BinaryItemAttribute",
            static (node, _) => node is StructDeclarationSyntax,
            static (ctx, _) => Build(ctx));

        context.RegisterSourceOutput(results, static (spc, r) =>
        {
            foreach (var d in r.Errors)
                spc.ReportDiagnostic(Diagnostic.Create(Invalid,
                    d.At == null ? Location.None : Location.Create(d.At.Path, d.At.Span, d.At.Lines), d.Message));
            if (r.Source.Length > 0)
                spc.AddSource(r.HintName, r.Source);
        });
    }

    private sealed class ErrLoc : IEquatable<ErrLoc>
    {
        public ErrLoc(
            string path,
            TextSpan span,
            LinePositionSpan lines)
        {
            Path = path;
            Span = span;
            Lines = lines;
        }

        public string Path { get; }
        public TextSpan Span { get; }
        public LinePositionSpan Lines { get; }

        public bool Equals(ErrLoc? o) =>
            o != null && Path == o.Path && Span.Equals(o.Span) && Lines.Equals(o.Lines);

        public override bool Equals(object? obj) => Equals(obj as ErrLoc);

        public override int GetHashCode() => (Path, Span, Lines).GetHashCode();
    }

    private sealed class Diag : IEquatable<Diag>
    {
        public Diag(string message, ErrLoc? at)
        {
            Message = message;
            At = at;
        }

        public string Message { get; }
        public ErrLoc? At { get; }

        public bool Equals(Diag? o) =>
            o != null && Message == o.Message && Equals(At, o.At);

        public override bool Equals(object? obj) => Equals(obj as Diag);

        public override int GetHashCode() => (Message, At).GetHashCode();
    }


    private sealed class Member
    {
        public Member(string name, string type, int size, int offset, string access)
        {
            Name = name;
            Type = type;
            Size = size;
            Offset = offset;
            Access = access;
        }

        public string Name { get; }
        public string Type { get; }
        public int Size { get; }
        public int Offset { get; }
        public string Access { get; }
    }

    private sealed class Result : IEquatable<Result>
    {
        public Result(string hintName, string source, Diag[] errors)
        {
            HintName = hintName;
            Source = source;
            Errors = errors;
        }

        public string HintName { get; }
        public string Source { get; }
        public Diag[] Errors { get; }

        public bool Equals(Result? o) =>
            o != null && HintName == o.HintName && Source == o.Source && Errors.SequenceEqual(o.Errors);

        public override bool Equals(object? obj) => Equals(obj as Result);

        public override int GetHashCode() => (HintName, Source, Errors.Length).GetHashCode();
    }


    private static Result Build(GeneratorAttributeSyntaxContext ctx)
    {
        var type = (INamedTypeSymbol)ctx.TargetSymbol;
        var syntax = (StructDeclarationSyntax)ctx.TargetNode;

        Diag MakeDiag(string msg, ISymbol? at)
        {
            var l = (at ?? type).Locations.FirstOrDefault(x => x.IsInSource);
            return new Diag($"{type.Name}: {msg}",
                l == null ? null : new ErrLoc(l.SourceTree!.FilePath, l.SourceSpan, l.GetLineSpan().Span));
        }

        Result Fatal(string msg, ISymbol? at = null) => new Result("", "", new[] { MakeDiag(msg, at) });


        var soft = new List<Diag>();

        if (!syntax.Modifiers.Any(m => m.Text == "partial")) return Fatal("must be partial.");
        if (type.ContainingType != null) return Fatal("nested types are not supported.");


        var members = type.GetMembers();
        var props = new List<(IPropertySymbol Symbol, AttributeData? Field, bool IsPayload)>(members.Length);
        foreach (var m in members)
        {
            if (m is IFieldSymbol
                {
                    IsImplicitlyDeclared: false, IsStatic: false, IsConst: false, AssociatedSymbol: null
                } fld)
            {
                soft.Add(MakeDiag(
                    $"field '{fld.Name}' is not allowed; a [BinaryItem] struct may only declare [BinaryField]/[BinaryPayload] properties.",
                    fld));
                continue;
            }

            if (m is not IPropertySymbol { Locations.Length: > 0 } p) continue;

            AttributeData? fieldAttr = null;
            bool isPayload = false;
            foreach (var a in p.GetAttributes())
            {
                if (IsBinaryAttribute(a, "Xcsb.Generators.BinaryFieldAttribute")) fieldAttr = a;
                else if (IsBinaryAttribute(a, "Xcsb.Generators.BinaryPayloadAttribute")) isPayload = true;
            }

            if (fieldAttr == null && !isPayload)
                soft.Add(MakeDiag($"property '{p.Name}' needs [BinaryField] or [BinaryPayload].", p));
            else
                props.Add((p, fieldAttr, isPayload));
        }

        props.Sort((a, b) => a.Symbol.Locations[0].SourceSpan.Start.CompareTo(b.Symbol.Locations[0].SourceSpan.Start));


        var raw = new List<(IPropertySymbol Symbol, int Size, int Explicit)>(props.Count);
        IPropertySymbol? payload = null;
        string payloadElem = "";
        foreach (var (p, fieldAttr, isPayload) in props)
        {
            if (fieldAttr != null)
            {
                int size = SizeOf(p.Type);
                if (size == 0) return Fatal($"'{p.Name}' must be a primitive numeric type.", p);
                int offset = -1;
                if (fieldAttr.ConstructorArguments.Length == 1 && fieldAttr.ConstructorArguments[0].Value is int eo)
                {
                    if (eo < 0) return Fatal($"'{p.Name}': offset must not be negative.", p);
                    offset = eo;
                }

                raw.Add((p, size, offset));
            }
            else if (isPayload)
            {
                if (p.Type is not INamedTypeSymbol { Name: "ReadOnlySpan", TypeArguments.Length: 1 } rs ||
                    SizeOf(rs.TypeArguments[0]) == 0)
                    return Fatal($"'{p.Name}' must be ReadOnlySpan<primitive>.", p);
                if (payload != null) return Fatal("only one [BinaryPayload] is allowed.", p);
                payload = p;
                payloadElem = rs.TypeArguments[0].ToDisplayString();
            }
        }

        if (raw.Count == 0 && payload == null) return Fatal("no [BinaryField]/[BinaryPayload] members.");


        bool isExplicit = raw.Exists(f => f.Explicit >= 0);
        var fields = new List<Member>(raw.Count);
        int header = 0;
        foreach (var (p, size, explicitOffset) in raw)
        {
            if (isExplicit && explicitOffset < 0)
                return Fatal($"'{p.Name}' needs [BinaryField(offset)]: either all fields give an offset or none do.",
                    p);
            int off = isExplicit ? explicitOffset : header;
            header = Math.Max(header, off + size);
            fields.Add(new Member(p.Name, p.Type.ToDisplayString(), size, off, Access(p.DeclaredAccessibility)));
        }

        return new Result($"{type.Name}.BinaryItem.g.cs", Emit(type, fields, payload, payloadElem, header),
            soft.ToArray());
    }

    private static string Emit(INamedTypeSymbol type, List<Member> fields, IPropertySymbol? payload, string payloadElem,
        int header)
    {
        var name = type.Name;
        var ns = type.ContainingNamespace.IsGlobalNamespace ? null : type.ContainingNamespace.ToDisplayString();
        bool modern = type.IsRefLikeType;


        var taken = new HashSet<string>(type.MemberNames);

        string Unique(string n)
        {
            while (!taken.Add(n)) n = "_" + n;
            return n;
        }

        string bytes = Unique("_b"), mem = Unique("_m"), start = Unique("_o"), size = Unique("_s");

        string SpanOf(int off, string len) => modern
            ? $"{bytes}.Slice({off})"
            : $"new ReadOnlySpan<byte>({mem}, {start} + {off}, {len})";

        var sb = new StringBuilder(512);
        sb.AppendLine("// <auto-generated/>");
        sb.AppendLine("using System;");
        sb.AppendLine("using System.Runtime.InteropServices;");
        if (ns != null) sb.AppendLine($"namespace {ns} {{");

        sb.AppendLine(
            $"{Access(type.DeclaredAccessibility)} partial struct {name} : Xcsb.Generators.IBinaryItem<{name}>");
        sb.AppendLine("{");
        if (modern)
        {
            sb.AppendLine($"    private readonly ReadOnlySpan<byte> {bytes};");
            sb.AppendLine($"    public {name}(ReadOnlySpan<byte> bytes) {{ this.{bytes} = bytes; }}");
            sb.AppendLine($"    public static {name} Create(ReadOnlySpan<byte> bytes) => new {name}(bytes);");
        }
        else
        {
            sb.AppendLine($"    private readonly byte[] {mem};");
            sb.AppendLine($"    private readonly int {start}, {size};");
            sb.AppendLine(
                $"    public {name}(byte[] memory, int offset, int size) {{ this.{mem} = memory; this.{start} = offset; this.{size} = size; }}");
            sb.AppendLine(
                $"    public {name} Create(byte[] memory, int offset, int size) => new {name}(memory, offset, size);");
        }

        foreach (var f in fields)
            sb.AppendLine(
                $"    {f.Access} partial {f.Type} {f.Name} {{ get => MemoryMarshal.Read<{f.Type}>({SpanOf(f.Offset, f.Size.ToString())}); }}");
        if (payload != null)
            sb.AppendLine(
                $"    {Access(payload.DeclaredAccessibility)} partial ReadOnlySpan<{payloadElem}> {payload.Name} {{ get => MemoryMarshal.Cast<byte, {payloadElem}>({SpanOf(header, $"{size} - {header}")}); }}");
        sb.AppendLine("}");

        if (ns != null) sb.AppendLine("}");
        return sb.ToString();
    }


    private static bool IsBinaryAttribute(AttributeData a, string name) =>
        a.AttributeClass is { } c && c.Name == name && c.ContainingNamespace is
            { Name: "Xcsb.Generators", ContainingNamespace.IsGlobalNamespace: true };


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