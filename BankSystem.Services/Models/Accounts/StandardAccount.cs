using BankSystem.Services.Generators;

namespace BankSystem.Services.Models.Accounts
{
    public class StandardAccount : BankAccount
    {
        public const decimal StandardBalanceCostPerPoint = 100M;

        public StandardAccount(AccountOwner owner, string currencyCode, IUniqueNumberGenerator uniqueNumberGenerator)
            : base(owner, currencyCode, uniqueNumberGenerator)
        {
            this.InitializeBonusPoints();
        }

        public StandardAccount(AccountOwner owner, string currencyCode, Func<string> numberGenerator)
            : base(owner, currencyCode, numberGenerator)
        {
            this.InitializeBonusPoints();
        }

        public StandardAccount(AccountOwner owner, string currencyCode, IUniqueNumberGenerator uniqueNumberGenerator, decimal initialBalance)
            : base(owner, currencyCode, uniqueNumberGenerator, initialBalance)
        {
            this.InitializeBonusPoints();
        }

        public StandardAccount(AccountOwner owner, string currencyCode, Func<string> numberGenerator, decimal initialBalance)
            : base(owner, currencyCode, numberGenerator, initialBalance)
        {
            this.InitializeBonusPoints();
        }

        public override decimal Overdraft => 0;

        protected internal override int CalculateDepositRewardPoints(decimal amount)
        {
            return (int)Math.Max(Math.Floor(this.Balance / StandardBalanceCostPerPoint), 0);
        }

        protected internal override int CalculateWithdrawRewardPoints(decimal amount)
        {
            return (int)Math.Max(Math.Floor(this.Balance / StandardBalanceCostPerPoint), 0);
        }

        private void InitializeBonusPoints()
        {
            if (this.Balance > 0)
            {
                this.BonusPoints += this.CalculateDepositRewardPoints(this.Balance);
            }
        }
    }
}
