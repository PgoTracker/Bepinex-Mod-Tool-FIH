namespace System.Runtime.CompilerServices
{
    // Unity's generated interop DLL can shadow this compiler metadata attribute.
    [System.AttributeUsage(System.AttributeTargets.All)]
    internal sealed class NullableAttribute : System.Attribute
    {
        public readonly byte[] NullableFlags;

        public NullableAttribute(byte flag) => NullableFlags = new[] { flag };

        public NullableAttribute(byte[] flags) => NullableFlags = flags;
    }
}
