using BankSystem.Services.Helpers;
using System.Globalization;


namespace BankSystem.Services.Generators
{
    public sealed class SimpleGenerator : IUniqueNumberGenerator
    {
        private int _lastNumber = 1234567890;

        private SimpleGenerator() { }

        public static SimpleGenerator Instance { get; } = new SimpleGenerator();

        public string Generate()
        {
            int currentNumber = Interlocked.Increment(ref this._lastNumber);
            return currentNumber.ToString(CultureInfo.InvariantCulture).GenerateHash();
        }
    }
}
