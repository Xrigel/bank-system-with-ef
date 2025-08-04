using BankSystem.Services.Helpers;
using System.Globalization;


namespace BankSystem.Services.Generators
{
    public class BasedOnTickUniqueNumberGenerator : IUniqueNumberGenerator
    {
        private readonly DateTime _startingPoint;

        public BasedOnTickUniqueNumberGenerator(DateTime startingPoint)
        {
            this._startingPoint = startingPoint;
        }

        public string Generate()
        {
            long elapsedTicks = DateTime.Now.Ticks - this._startingPoint.Ticks;
            return elapsedTicks.ToString(CultureInfo.InvariantCulture).GenerateHash();
        }
    }
}
