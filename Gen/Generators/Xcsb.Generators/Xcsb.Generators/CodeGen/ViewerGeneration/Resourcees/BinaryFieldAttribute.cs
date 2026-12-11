namespace Xcsb.Generators
{
    [global::System.AttributeUsage(global::System.AttributeTargets.Property)]
    internal sealed class BinaryFieldAttribute : global::System.Attribute
    {
        private BinaryFieldAttribute()
        {
            Offset = -1;
        }

        public BinaryFieldAttribute(int offset)
        {
            Offset = offset;
        }

        public int Offset;
    }
}