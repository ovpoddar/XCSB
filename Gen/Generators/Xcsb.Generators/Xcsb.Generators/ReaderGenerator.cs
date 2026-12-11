using Microsoft.CodeAnalysis;

namespace Xcsb.Generators;

[Generator]
public sealed class ReaderGenerator : IIncrementalGenerator
{
    private const string ReadOnlyViewer =
        """
        public readonly struct ReadOnlyViewer<T> where T :
        #if NET9_0_OR_GREATER
            IBinaryItem<T>, allows ref struct
        #else
            struct, IBinaryItem<T>
        #endif
        {
            private readonly int _offset;
            private readonly int _requiredBytes;
            private readonly Func<T, int> _getInnerCount;
            private readonly byte[] _buffer;
            public int Length { get; }

            public ReadOnlyViewer(byte[] memory, int totalItems, int requiredBytes, Func<T, int> getInnerCount, int offset = 0)
            {
                _buffer = memory;
                Length = totalItems;
                _requiredBytes = requiredBytes;
                _getInnerCount = getInnerCount;
                _offset = offset;
            }

            private T Make(int pos, int size) =>
        #if NET9_0_OR_GREATER
                T.Create(new ReadOnlySpan<byte>(_buffer, pos, size));
        #else
                default(T).Create(_buffer, pos, size);
        #endif

            private int SizeAt(int pos) => _getInnerCount(Make(pos, _requiredBytes));

            public T this[int index]
            {
                get
                {
                    if ((uint)index >= (uint)Length) throw new IndexOutOfRangeException();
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

        """;

    private const string InterFace =
        """
        public interface IBinaryItem<T> where T :
        #if NET9_0_OR_GREATER
            IBinaryItem<T>, allows ref struct
        #else
             struct, IBinaryItem<T>
        #endif
        {
        #if NET9_0_OR_GREATER
            static abstract T Create(ReadOnlySpan<byte> bytes);
        #else
            T Create(byte[] memory, int offset, int size);
        #endif
        }
        """;

    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        context.RegisterPostInitializationOutput(c =>
        {
            c.AddSource("Xcsb.Generators.Viewer.g.cs", ReadOnlyViewer);
            c.AddSource("Xcsb.Generators.Viewer.g.cs", InterFace);
        });
    }
}