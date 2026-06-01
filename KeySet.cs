namespace DESImplementation
{
    public class KeySet
    {
        public byte[] K { get; set; } = new byte[8];
        public byte[] C { get; set; } = new byte[4];
        public byte[] D { get; set; } = new byte[4];
    }
}