namespace BankSystem.Services.Generators
{
    public sealed class SimpleGenerator : IUniqueNumberGenerator
    {
        private int lastNumber = 1234567890;

        public static SimpleGenerator Instance { get; } = new SimpleGenerator();

        private SimpleGenerator()
        {
        }

        public string Generate()
        {
            int newNumber = Interlocked.Increment(ref this.lastNumber);
#pragma warning disable CA1305 // Specify IFormatProvider
            return newNumber.ToString();
#pragma warning restore CA1305 // Specify IFormatProvider
        }
    }
}
